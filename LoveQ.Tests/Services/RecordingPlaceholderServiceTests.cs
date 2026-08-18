using LoveQ.Tests.Helpers;

namespace LoveQ.Tests.Services;

public class RecordingPlaceholderServiceTests : IDisposable
{
    private readonly string _folder;
    private readonly RecordingPlaceholderService _sut;

    public RecordingPlaceholderServiceTests()
    {
        _folder = Path.Combine(Path.GetTempPath(), $"LoveQTests_{Guid.NewGuid()}");
        _sut    = new RecordingPlaceholderService(_folder);
    }

    // ── WritePlaceholder ─────────────────────────────────────────────────────

    [Fact]
    public void WritePlaceholder_CreatesFile_InConfiguredFolder()
    {
        var recording = MakeRecording(id: 1);

        var path = _sut.WritePlaceholder(recording);

        Assert.True(File.Exists(path));
        Assert.StartsWith(_folder, path);
    }

    [Fact]
    public void WritePlaceholder_FileName_MatchesConvention()
    {
        var recording = MakeRecording(id: 42);

        var path = _sut.WritePlaceholder(recording);

        Assert.Equal("recording_42.pending.txt", Path.GetFileName(path));
    }

    [Fact]
    public void WritePlaceholder_FileContains_ValidJson()
    {
        var recording = MakeRecording(id: 7, cameraName: "Stage Left",
            cameraIp: "192.168.1.10", remoteFile: "clip.mp4");

        var path    = _sut.WritePlaceholder(recording);
        var payload = _sut.ReadPlaceholder(path);

        Assert.NotNull(payload);
        Assert.Equal(7,               payload.RecordingId);
        Assert.Equal("Stage Left",    payload.CameraName);
        Assert.Equal("192.168.1.10",  payload.CameraIp);
        Assert.Equal("clip.mp4",      payload.RemoteFileName);
    }

    [Fact]
    public void WritePlaceholder_ReturnsPath_ThatIsStoredInRecording()
    {
        var recording = MakeRecording(id: 5);
        var path      = _sut.WritePlaceholder(recording);

        // Caller is expected to store the returned path in PlaceholderFilePath
        Assert.Equal($"recording_5.pending.txt", Path.GetFileName(path));
    }

    // ── ReadPlaceholder ──────────────────────────────────────────────────────

    [Fact]
    public void ReadPlaceholder_ReturnsNull_WhenFileDoesNotExist()
    {
        var result = _sut.ReadPlaceholder(
            Path.Combine(_folder, "recording_999.pending.txt"));

        Assert.Null(result);
    }

    [Fact]
    public void ReadPlaceholder_ReturnsNull_OnInvalidJson()
    {
        var bad = Path.Combine(_folder, "recording_bad.pending.txt");
        File.WriteAllText(bad, "not-json");

        var result = _sut.ReadPlaceholder(bad);

        Assert.Null(result);
    }

    [Fact]
    public void ReadPlaceholder_RoundTrips_AllFields()
    {
        var recording = MakeRecording(id: 3, cameraName: "Front",
            cameraIp: "10.0.0.1", remoteFile: "20250414_220000.mp4");

        var path    = _sut.WritePlaceholder(recording);
        var payload = _sut.ReadPlaceholder(path);

        Assert.NotNull(payload);
        Assert.Equal(recording.Id,             payload.RecordingId);
        Assert.Equal(recording.CameraName,     payload.CameraName);
        Assert.Equal(recording.CameraIp,       payload.CameraIp);
        Assert.Equal(recording.RemoteFileName, payload.RemoteFileName);
    }

    // ── GetAllPending ────────────────────────────────────────────────────────

    [Fact]
    public void GetAllPending_ReturnsAllWrittenPlaceholders()
    {
        _sut.WritePlaceholder(MakeRecording(id: 1));
        _sut.WritePlaceholder(MakeRecording(id: 2));
        _sut.WritePlaceholder(MakeRecording(id: 3));

        var pending = _sut.GetAllPending().ToList();

        Assert.Equal(3, pending.Count);
    }

    [Fact]
    public void GetAllPending_ReturnsEmpty_WhenFolderIsEmpty()
    {
        var pending = _sut.GetAllPending().ToList();

        Assert.Empty(pending);
    }

    [Fact]
    public void GetAllPending_IgnoresNonPendingFiles()
    {
        // Write a file that does NOT match *.pending.txt
        File.WriteAllText(Path.Combine(_folder, "notes.txt"), "{}");
        _sut.WritePlaceholder(MakeRecording(id: 1));

        var pending = _sut.GetAllPending().ToList();

        Assert.Single(pending);
    }

    // ── DeletePlaceholder ────────────────────────────────────────────────────

    [Fact]
    public void DeletePlaceholder_RemovesFile()
    {
        var path = _sut.WritePlaceholder(MakeRecording(id: 10));

        _sut.DeletePlaceholder(path);

        Assert.False(File.Exists(path));
    }

    [Fact]
    public void DeletePlaceholder_DoesNotThrow_WhenFileAlreadyGone()
    {
        // Should be safe to call on a path that no longer exists
        var ex = Record.Exception(() =>
            _sut.DeletePlaceholder(
                Path.Combine(_folder, "recording_404.pending.txt")));

        Assert.Null(ex);
    }

    [Fact]
    public void DeletePlaceholder_LeavesOtherFilesUntouched()
    {
        var path1 = _sut.WritePlaceholder(MakeRecording(id: 1));
        var path2 = _sut.WritePlaceholder(MakeRecording(id: 2));

        _sut.DeletePlaceholder(path1);

        Assert.False(File.Exists(path1));
        Assert.True(File.Exists(path2));
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private static PerformanceRecording MakeRecording(
        int    id,
        string cameraName  = "TestCam",
        string cameraIp    = "192.168.1.1",
        string remoteFile  = "test.mp4") =>
        new()
        {
            Id             = id,
            PerformanceId  = id * 10,
            Source         = RecordingSource.IpCameraSDCard,
            TransferStatus = RecordingTransferStatus.Pending,
            CameraName     = cameraName,
            CameraIp       = cameraIp,
            RemoteFileName = remoteFile,
            CreatedAt      = DateTime.UtcNow
        };

    public void Dispose()
    {
        if (Directory.Exists(_folder))
            Directory.Delete(_folder, recursive: true);
    }
}
