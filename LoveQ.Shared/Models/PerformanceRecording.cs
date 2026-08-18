namespace LoveQ.Shared.Models;

/// <summary>
/// Tracks a video/audio recording associated with a single Performance.
///
/// Flow for IP cameras (IpCameraSDCard source):
///   1. When the performance completes, a placeholder .txt is written to the
///      local recordings folder. The .txt contains structured info: camera name,
///      IP address, and file name on the SD card.
///   2. TransferStatus = Pending. PlaceholderFilePath is set.
///   3. The background RecordingTransferService picks up Pending rows, ordered
///      by IsPriorityTransfer DESC, then CreatedAt ASC.
///   4. On successful copy: FilePath is set, placeholder is deleted,
///      TransferStatus = Completed.
///
/// Flow for OBS/local recordings (ObsLocal source):
///   FilePath is set immediately. TransferStatus = NotRequired.
/// </summary>
public class PerformanceRecording
{
    public int Id { get; set; }

    // ── Foreign key ───────────────────────────────────────────────────────────
    public int PerformanceId { get; set; }
    public virtual Performance Performance { get; set; } = null!;

    // ── Source & transfer state ───────────────────────────────────────────────
    public RecordingSource Source { get; set; } = RecordingSource.ObsLocal;
    public RecordingTransferStatus TransferStatus { get; set; } = RecordingTransferStatus.NotRequired;

    /// <summary>Number of consecutive transfer failures for retry back-off.</summary>
    public int TransferFailureCount { get; set; }

    /// <summary>Last error message from a failed transfer attempt.</summary>
    public string? TransferLastError { get; set; }

    /// <summary>When to next attempt transfer (null = try ASAP).</summary>
    public DateTime? TransferRetryAfter { get; set; }

    // ── Priority ──────────────────────────────────────────────────────────────
    /// <summary>
    /// When true this recording is moved to the front of the transfer queue.
    /// Set per-recording, or bulk-set via "Prioritise singer" action.
    /// </summary>
    public bool IsPriorityTransfer { get; set; }

    // ── Placeholder file (IP camera only) ─────────────────────────────────────
    /// <summary>
    /// Full local path to the .txt placeholder file written when the performance
    /// completes. Deleted once transfer is Completed.
    /// Format (JSON inside): { "RecordingId", "CameraName", "CameraIp", "RemoteFileName" }
    /// </summary>
    public string? PlaceholderFilePath { get; set; }

    // ── Camera metadata (IP camera) ───────────────────────────────────────────
    /// <summary>Human-readable label for the camera (e.g. "Stage Left").</summary>
    public string? CameraName { get; set; }

    /// <summary>IP address of the camera (e.g. "192.168.1.42").</summary>
    public string? CameraIp { get; set; }

    /// <summary>File name as it exists on the camera's SD card.</summary>
    public string? RemoteFileName { get; set; }

    // ── Local file (populated once on disk) ───────────────────────────────────
    /// <summary>Full local path to the copied/recorded file.</summary>
    public string? FilePath { get; set; }

    /// <summary>Just the local file name.</summary>
    public string? FileName { get; set; }

    // ── OBS metadata (OBS-local source) ───────────────────────────────────────
    public string? ObsSceneName { get; set; }
    public string? ObsCameraSource { get; set; }
    public string? ObsOutputFileName { get; set; }

    // ── Timing ────────────────────────────────────────────────────────────────
    public DateTime? RecordingStartedAt { get; set; }
    public DateTime? RecordingStoppedAt { get; set; }

    /// <summary>Derived or manually confirmed duration in seconds.</summary>
    public int? DurationSeconds { get; set; }

    // ── Publishing ────────────────────────────────────────────────────────────
    /// <summary>Whether this take is the designated "keeper" for the performance.</summary>
    public bool IsPrimary { get; set; }

    public bool IsUploaded { get; set; }

    /// <summary>External URL after upload (YouTube, Google Drive, etc.).</summary>
    public string? ExternalUrl { get; set; }

    // ── Misc ──────────────────────────────────────────────────────────────────
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
