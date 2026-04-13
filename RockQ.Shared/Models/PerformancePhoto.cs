namespace RockQ.Shared.Models;

public class PerformancePhoto : BaseEntity
{
	public int PerformanceID { get; set; }
	public Performance? Performance { get; set; }
	
	public int PerformingArtistID { get; set; }
	public Artist? PerformingArtist { get; set; }
	
	public int TakenByUserID { get; set; }
	public User? TakenByUser { get; set; }
	
	public string ImageUrl { get; set; } = string.Empty;
	public string ThumbnailUrl { get; set; } = string.Empty;
	
	public PhotoApprovalStatus HostApprovalStatus { get; set; } = PhotoApprovalStatus.PendingHost;
	public PhotoApprovalStatus ArtistApprovalStatus { get; set; } = PhotoApprovalStatus.NotRequired;
	public DateTime? HostApprovedAt { get; set; }
	public DateTime? ArtistApprovedAt { get; set; }
	
	public DateTime ExpiresAt { get; set; }
	public bool IsUpgraded { get; set; } = false;
	
	public bool ShowOnDisplay { get; set; } = false;
	public DateTime TakenAt { get; set; } = DateTime.UtcNow;

	public override string ToString() => $"Photo of {PerformingArtist?.StageName}";
}

public enum PhotoApprovalStatus
{
	PendingHost,
	HostDenied,
	CrowdReaction,
	PendingArtist,
	ArtistDenied,
	FullyApproved,
	NotRequired
}
