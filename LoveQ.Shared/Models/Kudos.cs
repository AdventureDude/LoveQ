namespace LoveQ.Shared.Models;

public class Kudos : BaseEntity
{
	public int PerformanceID { get; set; }
	public Performance? Performance { get; set; }
	
	public int ToArtistID { get; set; }
	public Artist? ToArtist { get; set; }
	
	public int FromUserID { get; set; }
	public User? FromUser { get; set; }
	
	public string Message { get; set; } = string.Empty;
	public int VenueEventID { get; set; }
	public VenueEvent? VenueEvent { get; set; }
	
	public bool IsPreselected { get; set; } = false;
	
	public KudosStatus Status { get; set; } = KudosStatus.PendingReview;
	public bool IsApprovedForFutureUse { get; set; } = false;
	public DateTime? ReviewedAt { get; set; }
	public int? ReviewedByHostID { get; set; }
	
	public bool ShowOnDisplay { get; set; } = false;
	public DateTime? DisplayedAt { get; set; }

	public override string ToString() => $"Kudos from {FromUser?.Username}: {Message}";
}

public enum KudosStatus
{
	AutoApproved,
	PendingReview,
	Approved,
	Denied
}
