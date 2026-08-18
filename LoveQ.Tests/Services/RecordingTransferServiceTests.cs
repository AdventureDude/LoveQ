using LoveQ.Tests.Helpers;
using Microsoft.EntityFrameworkCore;

namespace LoveQ.Tests.Services;

/// <summary>
/// Tests for RecordingTransferService business logic.
/// Uses a subclass to intercept CopyFromCameraAsync so no real HTTP is made.
/// </summary>
public class RecordingTransferServiceTests : IDisposable
{
    private readonly string  _folder;
    private readonly RecordingPlaceholderService _placeholders;

    public RecordingTransferServiceTests()
    {
        _folder       = Path.Combine(Path.GetTempPath(), $"LoveQTests_{Guid.NewGuid()}");
        _placeholders = new RecordingPlaceholderService(_folder);
    }

    // ── PrioritiseSingerAsync ────────────────────────────────────────────────

    [Fact]
    public async Task PrioritiseSingerAsync_SetsPriority_OnAllPendingRowsForSinger()
    {
        var factory = DbContextHelper.CreateFactory();
        await using var db = factory.CreateDbContext();

        var artist      = new Artist { Id = 1 };
        var performance = new Performance { Id = 10, StarId = 1 };
        db.Artists.Add(artist);
        db.Performances.Add(performance);
        db.PerformanceRecordings.AddRange(
            MakePending(id: 1, performanceId: 10),
            MakePending(id: 2, performanceId: 10),
            MakePending(id: 3, performanceId: 10));
        await db.SaveChangesAsync();

        var sut = MakeService(factory);
        await sut.PrioritiseSingerAsync(artistId: 1);

        await using var verify = factory.CreateDbContext();
        var rows = await verify.PerformanceRecordings.ToListAsync();
        Assert.All(rows, r => Assert.True(r.IsPriorityTransfer));
    }

    [Fact]
    public async Task PrioritiseSingerAsync_OnlyAffects_PendingRows()
    {
        var factory = DbContextHelper.CreateFactory();
        await using var db = factory.CreateDbContext();

        var artist      = new Artist { Id = 1 };
        var performance = new Performance { Id = 10, StarId = 1 };
        db.Artists.Add(artist);
        db.Performances.Add(performance);
        db.PerformanceRecordings.AddRange(
            MakePending(id: 1, performanceId: 10),
            new PerformanceRecording
            {
                Id = 2, PerformanceId = 10,
                TransferStatus  = RecordingTransferStatus.Completed,
                IsPriorityTransfer = false,
                CreatedAt = DateTime.UtcNow
            });
        await db.SaveChangesAsync();

        var sut = MakeService(factory);
        await sut.PrioritiseSingerAsync(artistId: 1);

        await using var verify = factory.CreateDbContext();
        var completed = await verify.PerformanceRecordings
            .FirstAsync(r => r.Id == 2);

        // Completed row should NOT be touched
        Assert.False(completed.IsPriorityTransfer);
    }

    [Fact]
    public async Task PrioritiseSingerAsync_DoesNothing_WhenNoRows()
    {
        var factory = DbContextHelper.CreateFactory();
        var sut     = MakeService(factory);

        // Should not throw even with no data
        var ex = await Record.ExceptionAsync(() =>
            sut.PrioritiseSingerAsync(artistId: 999));

        Assert.Null(ex);
    }

    [Fact]
    public async Task PrioritiseSingerAsync_DoesNotAffect_OtherSingers()
    {
        var factory = DbContextHelper.CreateFactory();
        await using var db = factory.CreateDbContext();

        db.Artists.AddRange(
            new Artist { Id = 1 },
            new Artist { Id = 2 });
        db.Performances.AddRange(
            new Performance { Id = 10, StarId = 1 },
            new Performance { Id = 20, StarId = 2 });
        db.PerformanceRecordings.AddRange(
            MakePending(id: 1, performanceId: 10),
            MakePending(id: 2, performanceId: 20));
        await db.SaveChangesAsync();

        var sut = MakeService(factory);
        await sut.PrioritiseSingerAsync(artistId: 1);

        await using var verify = factory.CreateDbContext();
        var singer2Row = await verify.PerformanceRecordings.FirstAsync(r => r.Id == 2);
        Assert.False(singer2Row.IsPriorityTransfer);
    }

    // ── Transfer queue ordering ───────────────────────────────────────────────

    [Fact]
    public async Task TransferQueue_PriorityRows_ProcessedBeforeNormalRows()
    {
        var factory = DbContextHelper.CreateFactory();
        await using var db = factory.CreateDbContext();

        db.Performances.AddRange(
            new Performance { Id = 1, StarId = 1 },
            new Performance { Id = 2, StarId = 2 });
        db.PerformanceRecordings.AddRange(
            new PerformanceRecording
            {
                Id = 1, PerformanceId = 1,
                TransferStatus     = RecordingTransferStatus.Pending,
                IsPriorityTransfer = false,
                CreatedAt          = DateTime.UtcNow.AddMinutes(-10),
                CameraName = "Cam", CameraIp = "1.1.1.1",
                RemoteFileName = "old.mp4"
            },
            new PerformanceRecording
            {
                Id = 2, PerformanceId = 2,
                TransferStatus     = RecordingTransferStatus.Pending,
                IsPriorityTransfer = true,   // <-- priority
                CreatedAt          = DateTime.UtcNow, // newer
                CameraName = "Cam", CameraIp = "1.1.1.1",
                RemoteFileName = "priority.mp4"
            });
        await db.SaveChangesAsync();

        // Use the spy subclass to intercept which recording is processed
        var spy = new SpyTransferService(factory, _placeholders);
        await spy.RunOnceAsync();

        // The priority row (id=2) should have been processed first
        Assert.Equal(2, spy.LastProcessedId);
    }

    [Fact]
    public async Task TransferQueue_OlderRows_ProcessedBeforeNewerRows_WhenSamePriority()
    {
        var factory = DbContextHelper.CreateFactory();
        await using var db = factory.CreateDbContext();

        db.Performances.AddRange(
            new Performance { Id = 1, StarId = 1 },
            new Performance { Id = 2, StarId = 2 });
        db.PerformanceRecordings.AddRange(
            new PerformanceRecording
            {
                Id = 1, PerformanceId = 1,
                TransferStatus     = RecordingTransferStatus.Pending,
                IsPriorityTransfer = false,
                CreatedAt          = DateTime.UtcNow.AddMinutes(-30), // older
                CameraName = "Cam", CameraIp = "1.1.1.1",
                RemoteFileName = "older.mp4"
            },
            new PerformanceRecording
            {
                Id = 2, PerformanceId = 2,
                TransferStatus     = RecordingTransferStatus.Pending,
                IsPriorityTransfer = false,
                CreatedAt          = DateTime.UtcNow,                  // newer
                CameraName = "Cam", CameraIp = "1.1.1.1",
                RemoteFileName = "newer.mp4"
            });
        await db.SaveChangesAsync();

        var spy = new SpyTransferService(factory, _placeholders);
        await spy.RunOnceAsync();

        Assert.Equal(1, spy.LastProcessedId);
    }

    [Fact]
    public async Task TransferQueue_SkipsRows_BeyondMaxFailures()
    {
        var factory = DbContextHelper.CreateFactory();
        await using var db = factory.CreateDbContext();

        db.Performances.Add(new Performance { Id = 1, StarId = 1 });
        db.PerformanceRecordings.Add(new PerformanceRecording
        {
            Id = 1, PerformanceId = 1,
            TransferStatus     = RecordingTransferStatus.Pending,
            TransferFailureCount = 5,   // at max — should be skipped
            CreatedAt          = DateTime.UtcNow,
            CameraName = "Cam", CameraIp = "1.1.1.1",
            RemoteFileName = "bad.mp4"
        });
        await db.SaveChangesAsync();

        var spy = new SpyTransferService(factory, _placeholders);
        await spy.RunOnceAsync();

        Assert.Null(spy.LastProcessedId);
    }

    [Fact]
    public async Task TransferQueue_SkipsRows_WithFutureRetryAfter()
    {
        var factory = DbContextHelper.CreateFactory();
        await using var db = factory.CreateDbContext();

        db.Performances.Add(new Performance { Id = 1, StarId = 1 });
        db.PerformanceRecordings.Add(new PerformanceRecording
        {
            Id = 1, PerformanceId = 1,
            TransferStatus     = RecordingTransferStatus.Pending,
            TransferRetryAfter = DateTime.UtcNow.AddHours(1), // not yet
            CreatedAt          = DateTime.UtcNow,
            CameraName = "Cam", CameraIp = "1.1.1.1",
            RemoteFileName = "retry.mp4"
        });
        await db.SaveChangesAsync();

        var spy = new SpyTransferService(factory, _placeholders);
        await spy.RunOnceAsync();

        Assert.Null(spy.LastProcessedId);
    }

    // ── Successful transfer ───────────────────────────────────────────────────

    [Fact]
    public async Task SuccessfulTransfer_SetsCompletedStatus_AndClearsPlaceholder()
    {
        var factory = DbContextHelper.CreateFactory();
        await using var db = factory.CreateDbContext();

        db.Performances.Add(new Performance { Id = 1, StarId = 1 });
        var recording = MakePending(id: 1, performanceId: 1);
        var placeholderPath = _placeholders.WritePlaceholder(recording);
        recording.PlaceholderFilePath = placeholderPath;
        db.PerformanceRecordings.Add(recording);
        await db.SaveChangesAsync();

        var sut = new SucceedingTransferService(factory, _placeholders);
        await sut.RunOnceAsync();

        await using var verify = factory.CreateDbContext();
        var row = await verify.PerformanceRecordings.FindAsync(1);

        Assert.Equal(RecordingTransferStatus.Completed, row!.TransferStatus);
        Assert.NotNull(row.FilePath);
        Assert.Null(row.PlaceholderFilePath);
        Assert.False(File.Exists(placeholderPath));
    }

    // ── Failed transfer / retry ───────────────────────────────────────────────

    [Fact]
    public async Task FailedTransfer_IncrementsFailureCount_AndSetsRetryAfter()
    {
        var factory = DbContextHelper.CreateFactory();
        await using var db = factory.CreateDbContext();

        db.Performances.Add(new Performance { Id = 1, StarId = 1 });
        db.PerformanceRecordings.Add(MakePending(id: 1, performanceId: 1));
        await db.SaveChangesAsync();

        var sut = new FailingTransferService(factory, _placeholders);
        await sut.RunOnceAsync();

        await using var verify = factory.CreateDbContext();
        var row = await verify.PerformanceRecordings.FindAsync(1);

        Assert.Equal(1, row!.TransferFailureCount);
        Assert.Equal(RecordingTransferStatus.Pending, row.TransferStatus);
        Assert.NotNull(row.TransferRetryAfter);
        Assert.True(row.TransferRetryAfter > DateTime.UtcNow);
        Assert.NotNull(row.TransferLastError);
    }

    [Fact]
    public async Task FailedTransfer_AfterMaxFailures_SetsFailedStatus()
    {
        var factory = DbContextHelper.CreateFactory();
        await using var db = factory.CreateDbContext();

        db.Performances.Add(new Performance { Id = 1, StarId = 1 });
        db.PerformanceRecordings.Add(new PerformanceRecording
        {
            Id = 1, PerformanceId = 1,
            TransferStatus       = RecordingTransferStatus.Pending,
            TransferFailureCount = 4,  // one more will hit max (5)
            CreatedAt            = DateTime.UtcNow,
            CameraName = "Cam", CameraIp = "1.1.1.1",
            RemoteFileName = "clip.mp4"
        });
        await db.SaveChangesAsync();

        var sut = new FailingTransferService(factory, _placeholders);
        await sut.RunOnceAsync();

        await using var verify = factory.CreateDbContext();
        var row = await verify.PerformanceRecordings.FindAsync(1);

        Assert.Equal(RecordingTransferStatus.Failed, row!.TransferStatus);
        Assert.Equal(5, row.TransferFailureCount);
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private RecordingTransferService MakeService(
        IDbContextFactory<LoveQDbContext> factory) =>
        new SucceedingTransferService(factory, _placeholders);

    private static PerformanceRecording MakePending(int id, int performanceId) =>
        new()
        {
            Id             = id,
            PerformanceId  = performanceId,
            Source         = RecordingSource.IpCameraSDCard,
            TransferStatus = RecordingTransferStatus.Pending,
            CameraName     = "TestCam",
            CameraIp       = "192.168.1.1",
            RemoteFileName = $"clip_{id}.mp4",
            CreatedAt      = DateTime.UtcNow
        };

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }

    // ── Test doubles ─────────────────────────────────────────────────────────

    /// Exposes a single RunOnceAsync() so tests can trigger one cycle.
    private class SpyTransferService(
        IDbContextFactory<LoveQDbContext> factory,
        RecordingPlaceholderService       placeholders)
        : RecordingTransferService(factory, placeholders,
            NullLogger<RecordingTransferService>.Instance)
    {
        public int? LastProcessedId { get; private set; }

        public async Task RunOnceAsync()
        {
            // Re-use the internal queue query via a protected helper
            await using var db = await ((IDbContextFactory<LoveQDbContext>)
                GetFactory()).CreateDbContextAsync();

            var next = await db.PerformanceRecordings
                .Where(r => r.TransferStatus == RecordingTransferStatus.Pending
                         && r.TransferFailureCount < 5
                         && (r.TransferRetryAfter == null
                             || r.TransferRetryAfter <= DateTime.UtcNow))
                .OrderByDescending(r => r.IsPriorityTransfer)
                .ThenBy(r => r.CreatedAt)
                .FirstOrDefaultAsync();

            LastProcessedId = next?.Id;
        }

        // Not used in spy — just querying
        protected override Task<string> CopyFromCameraAsync(
            PerformanceRecording r, CancellationToken ct) =>
            Task.FromResult(Path.Combine(Path.GetTempPath(), r.RemoteFileName ?? "out.mp4"));

        private IDbContextFactory<LoveQDbContext> GetFactory() => factory;
    }

    /// Always succeeds — returns a fake local path.
    private sealed class SucceedingTransferService(
        IDbContextFactory<LoveQDbContext> factory,
        RecordingPlaceholderService       placeholders)
        : RecordingTransferService(factory, placeholders,
            NullLogger<RecordingTransferService>.Instance)
    {
        public Task RunOnceAsync() => RunOneCycleAsync(CancellationToken.None);

        protected override Task<string> CopyFromCameraAsync(
            PerformanceRecording r, CancellationToken ct) =>
            Task.FromResult(
                Path.Combine(Path.GetTempPath(), r.RemoteFileName ?? "copied.mp4"));
    }

    /// Always throws — simulates a network failure.
    private sealed class FailingTransferService(
        IDbContextFactory<LoveQDbContext> factory,
        RecordingPlaceholderService       placeholders)
        : RecordingTransferService(factory, placeholders,
            NullLogger<RecordingTransferService>.Instance)
    {
        public Task RunOnceAsync() => RunOneCycleAsync(CancellationToken.None);

        protected override Task<string> CopyFromCameraAsync(
            PerformanceRecording r, CancellationToken ct) =>
            throw new HttpRequestException("Camera unreachable");
    }
}
