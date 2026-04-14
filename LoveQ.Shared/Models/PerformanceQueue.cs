namespace LoveQ.Shared.Models;

public class PerformanceQueue : BaseEntity
{
	public int VenueEventID { get; set; }
	public VenueEvent? VenueEvent { get; set; }
	public int PerformanceID { get; set; }
	public Performance? Performance { get; set; }
	
	public int SortOrder { get; set; }
	public PerformanceStatus Status { get; set; } = PerformanceStatus.Queued;
	
	public DateTime QueuedAt { get; set; } = DateTime.UtcNow;
	public DateTime? StartedAt { get; set; }
	public DateTime? CompletedAt { get; set; }

	public override string ToString() => $"{SortOrder}. {Performance?.Title ?? "Performance"}";
}

public enum PerformanceStatus
{
	Queued,
	Current,
	Completed,
	Skipped,
	Cancelled
}
