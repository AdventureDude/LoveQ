namespace RockQ.Models;

public class PerformanceQueue
{
	public int ID { get; set; }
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

public class StarQueue
{
	public int ID { get; set; }
	public int VenueEventID { get; set; }
	public VenueEvent? VenueEvent { get; set; }
	public int ArtistID { get; set; }
	public Artist? Artist { get; set; }
	public int SortOrder { get; set; }
	public int TimesPerformed { get; set; } = 0;
	public DateTime? LastPerformedAt { get; set; }
	public bool IsActive { get; set; } = true;

	public override string ToString() => $"{SortOrder}. {Artist?.StageName ?? "Artist"}";
}

public enum PerformanceStatus
{
	Queued,
	Current,
	Completed,
	Skipped,
	Cancelled
}
