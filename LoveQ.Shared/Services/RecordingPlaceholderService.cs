using System.Text.Json;
using LoveQ.Shared.Models;

namespace LoveQ.Shared.Services;

/// <summary>
/// Writes, reads, and deletes the lightweight placeholder .txt files that
/// represent IP-camera recordings not yet copied to the local machine.
///
/// Placeholder file name:  recording_{recordingId}.pending.txt
/// Placeholder file content (JSON):
/// {
///   "RecordingId": 42,
///   "CameraName": "Stage Left",
///   "CameraIp": "192.168.1.42",
///   "RemoteFileName": "20250414_223100.mp4"
/// }
/// </summary>
public class RecordingPlaceholderService
{
    private readonly string _localFolder;

    public RecordingPlaceholderService(string localRecordingsFolder)
    {
        _localFolder = localRecordingsFolder;
        Directory.CreateDirectory(_localFolder);
    }

    // ── Write ─────────────────────────────────────────────────────────────────

    /// <summary>
    /// Writes a placeholder .txt file for an IP-camera recording.
    /// Returns the full path of the created file.
    /// </summary>
    public string WritePlaceholder(PerformanceRecording recording)
    {
        var payload = new RecordingPlaceholderPayload
        {
            RecordingId    = recording.Id,
            CameraName     = recording.CameraName ?? string.Empty,
            CameraIp       = recording.CameraIp   ?? string.Empty,
            RemoteFileName = recording.RemoteFileName ?? string.Empty
        };

        var json     = JsonSerializer.Serialize(payload, _jsonOptions);
        var fileName = $"recording_{recording.Id}.pending.txt";
        var fullPath = Path.Combine(_localFolder, fileName);

        File.WriteAllText(fullPath, json);
        return fullPath;
    }

    // ── Read ──────────────────────────────────────────────────────────────────

    /// <summary>
    /// Reads and deserialises a placeholder .txt by its full path.
    /// Returns null if the file doesn't exist or cannot be parsed.
    /// </summary>
    public RecordingPlaceholderPayload? ReadPlaceholder(string placeholderFilePath)
    {
        if (!File.Exists(placeholderFilePath))
            return null;

        try
        {
            var json = File.ReadAllText(placeholderFilePath);
            return JsonSerializer.Deserialize<RecordingPlaceholderPayload>(json, _jsonOptions);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Scans the local folder and returns all unprocessed placeholder payloads.
    /// </summary>
    public IEnumerable<(string FilePath, RecordingPlaceholderPayload Payload)> GetAllPending()
    {
        foreach (var file in Directory.EnumerateFiles(_localFolder, "*.pending.txt"))
        {
            var payload = ReadPlaceholder(file);
            if (payload is not null)
                yield return (file, payload);
        }
    }

    // ── Delete ────────────────────────────────────────────────────────────────

    /// <summary>
    /// Deletes the placeholder file once the real file has been copied locally.
    /// Safe to call if the file no longer exists.
    /// </summary>
    public void DeletePlaceholder(string placeholderFilePath)
    {
        if (File.Exists(placeholderFilePath))
            File.Delete(placeholderFilePath);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };
}

/// <summary>The structured payload stored inside every placeholder .txt file.</summary>
public class RecordingPlaceholderPayload
{
    public int    RecordingId    { get; set; }
    public string CameraName     { get; set; } = string.Empty;
    public string CameraIp       { get; set; } = string.Empty;
    public string RemoteFileName { get; set; } = string.Empty;
}
