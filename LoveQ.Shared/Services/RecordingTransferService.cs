using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using LoveQ.Shared.Data;
using LoveQ.Shared.Models;

namespace LoveQ.Shared.Services;

/// <summary>
/// Background service that copies IP-camera recordings from their SD cards to
/// the local machine one at a time, minimising impact on the host PC.
///
/// Transfer order:
///   1. IsPriorityTransfer = true  (singer has requested their recordings)
///   2. Oldest CreatedAt first     (fair FIFO for everyone else)
///
/// Retry policy:
///   - On failure, TransferFailureCount is incremented.
///   - TransferRetryAfter is set to NOW + (2 ^ failures) minutes, capped at 60 min.
///   - After 5 failures the row is left as Failed and skipped automatically.
/// </summary>
public class RecordingTransferService
{
    private const int MaxFailures        = 5;
    private const int PollIntervalMs     = 10_000;   // check every 10 s when idle
    private const int ThrottleDelayMs    = 2_000;    // pause between transfers

    private readonly IDbContextFactory<LoveQDbContext> _dbFactory;
    private readonly RecordingPlaceholderService       _placeholders;
    private readonly ILogger<RecordingTransferService> _logger;

    private CancellationTokenSource? _cts;
    private Task?                    _loopTask;

    public bool IsRunning => _loopTask is { IsCompleted: false };

    public RecordingTransferService(
        IDbContextFactory<LoveQDbContext> dbFactory,
        RecordingPlaceholderService       placeholders,
        ILogger<RecordingTransferService> logger)
    {
        _dbFactory    = dbFactory;
        _placeholders = placeholders;
        _logger       = logger;
    }

    // ── Lifecycle ─────────────────────────────────────────────────────────────

    public void Start()
    {
        if (IsRunning) return;
        _cts      = new CancellationTokenSource();
        _loopTask = Task.Run(() => RunLoopAsync(_cts.Token));
        _logger.LogInformation("RecordingTransferService started.");
    }

    public async Task StopAsync()
    {
        _cts?.Cancel();
        if (_loopTask is not null)
            await _loopTask.ConfigureAwait(false);
        _logger.LogInformation("RecordingTransferService stopped.");
    }

    // ── Priority control ──────────────────────────────────────────────────────

    /// <summary>
    /// Marks all pending recordings for a given singer/artist as priority,
    /// so they move to the front of the transfer queue.
    /// Call this when the singer asks for their recordings at the end of the night.
    /// </summary>
    public async Task PrioritiseSingerAsync(int artistId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var pending = await db.PerformanceRecordings
            .Where(r => r.Performance.StarID == artistId
                     && r.TransferStatus == RecordingTransferStatus.Pending
                     && !r.IsPriorityTransfer)
            .ToListAsync();

        foreach (var r in pending)
            r.IsPriorityTransfer = true;

        await db.SaveChangesAsync();
        _logger.LogInformation("Prioritised {Count} recordings for artistId={ArtistId}.", pending.Count, artistId);
    }

    // ── Main loop ─────────────────────────────────────────────────────────────

    private async Task RunLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var next = await GetNextPendingAsync(ct);
                if (next is null)
                {
                    await Task.Delay(PollIntervalMs, ct);
                    continue;
                }

                await TransferOneAsync(next, ct);
                await Task.Delay(ThrottleDelayMs, ct);   // breathe between transfers
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in transfer loop.");
                await Task.Delay(PollIntervalMs, ct);
            }
        }
    }

    // ── Queue query ───────────────────────────────────────────────────────────

    private async Task<PerformanceRecording?> GetNextPendingAsync(CancellationToken ct)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        return await db.PerformanceRecordings
            .Where(r => r.TransferStatus == RecordingTransferStatus.Pending
                     && r.TransferFailureCount < MaxFailures
                     && (r.TransferRetryAfter == null || r.TransferRetryAfter <= DateTime.UtcNow))
            .OrderByDescending(r => r.IsPriorityTransfer)   // priority first
            .ThenBy(r => r.CreatedAt)                        // then oldest first
            .Include(r => r.Performance)
            .FirstOrDefaultAsync(ct);
    }

    // ── Single transfer ───────────────────────────────────────────────────────

    private async Task TransferOneAsync(PerformanceRecording recording, CancellationToken ct)
    {
        _logger.LogInformation(
            "Transferring recording {Id} from {CameraName} ({CameraIp}) file={RemoteFile}",
            recording.Id, recording.CameraName, recording.CameraIp, recording.RemoteFileName);

        await using var db = await _dbFactory.CreateDbContextAsync();
        var row = await db.PerformanceRecordings.FindAsync([recording.Id], ct);
        if (row is null) return;

        row.TransferStatus = RecordingTransferStatus.Transferring;
        await db.SaveChangesAsync(ct);

        try
        {
            var localPath = await CopyFromCameraAsync(recording, ct);

            row.FilePath        = localPath;
            row.FileName        = Path.GetFileName(localPath);
            row.TransferStatus  = RecordingTransferStatus.Completed;

            // Remove the placeholder .txt
            if (row.PlaceholderFilePath is not null)
                _placeholders.DeletePlaceholder(row.PlaceholderFilePath);

            row.PlaceholderFilePath = null;

            _logger.LogInformation("Transfer complete for recording {Id} → {LocalPath}", row.Id, localPath);
        }
        catch (Exception ex)
        {
            row.TransferFailureCount++;
            row.TransferLastError   = ex.Message;
            row.TransferStatus      = row.TransferFailureCount >= MaxFailures
                                        ? RecordingTransferStatus.Failed
                                        : RecordingTransferStatus.Pending;

            // Exponential back-off: 2, 4, 8, 16, 60 minutes max
            var backoffMinutes      = Math.Min(Math.Pow(2, row.TransferFailureCount), 60);
            row.TransferRetryAfter  = DateTime.UtcNow.AddMinutes(backoffMinutes);

            _logger.LogWarning(
                "Transfer failed for recording {Id} (attempt {Count}): {Error}. Retry after {Retry}.",
                row.Id, row.TransferFailureCount, ex.Message, row.TransferRetryAfter);
        }

        await db.SaveChangesAsync(ct);
    }

    // ── Camera copy (override / replace with real RTSP/HTTP/FTP logic) ────────

    /// <summary>
    /// Copies the file from the camera to the local recordings folder.
    /// Currently uses HTTP; swap out for FTP or RTSP retrieval as needed.
    /// Returns the full local path of the copied file.
    /// </summary>
    protected virtual async Task<string> CopyFromCameraAsync(
        PerformanceRecording recording, CancellationToken ct)
    {
        // Tapo C210 exposes recordings via HTTP at:
        // http://{ip}/cgi-bin/api.cgi?cmd=playback&file={remoteFileName}
        // (requires auth token — swap in your Tapo token/session logic here)

        var remoteUrl  = $"http://{recording.CameraIp}/recordings/{recording.RemoteFileName}";
        var localDir   = Path.GetDirectoryName(recording.PlaceholderFilePath)
                         ?? Path.GetTempPath();
        var localPath  = Path.Combine(localDir, recording.RemoteFileName ?? $"recording_{recording.Id}.mp4");

        using var http     = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromMinutes(10) };
        using var response = await http.GetAsync(remoteUrl, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();

        await using var stream    = await response.Content.ReadAsStreamAsync(ct);
        await using var fileStream = File.Create(localPath);
        await stream.CopyToAsync(fileStream, ct);

        return localPath;
    }
}
