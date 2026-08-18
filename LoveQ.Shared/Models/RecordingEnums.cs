namespace LoveQ.Shared.Models;

/// <summary>How the recording was captured / where it lives.</summary>
public enum RecordingSource
{
    /// <summary>Captured directly to PC via OBS (USB camera, etc.).</summary>
    ObsLocal = 0,

    /// <summary>Captured to SD card on an IP camera (e.g. Tapo C210).
    /// A placeholder .txt file exists locally; the real file is on the camera.</summary>
    IpCameraSDCard = 1,

    /// <summary>File was retrieved manually and is now local.</summary>
    ManualImport = 2
}

/// <summary>Transfer / copy state for IP-camera recordings.</summary>
public enum RecordingTransferStatus
{
    /// <summary>Not applicable (OBS-local recording — already on disk).</summary>
    NotRequired = 0,

    /// <summary>Placeholder .txt file written; file has not been copied yet.</summary>
    Pending = 1,

    /// <summary>Copy in progress.</summary>
    Transferring = 2,

    /// <summary>File successfully copied locally; placeholder deleted.</summary>
    Completed = 3,

    /// <summary>Transfer failed; will retry.</summary>
    Failed = 4,

    /// <summary>Singer / operator explicitly skipped this recording.</summary>
    Skipped = 5
}
