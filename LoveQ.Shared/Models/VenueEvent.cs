namespace LoveQ.Shared.Models;

public class VenueEvent : BaseEntity
{
	public string Name { get; set; } = string.Empty;
	public string Description { get; set; } = string.Empty;
	public EventType Type { get; set; } = EventType.Karaoke;
	
	public int VenueID { get; set; }
	public Venue? Venue { get; set; }
	public int HostID { get; set; }
	public Host? Host { get; set; }
	
	public DateTime EventDate { get; set; }
	public TimeOnly StartTime { get; set; }
	public TimeOnly? EndTime { get; set; }
	public string SignupUrl { get; set; } = string.Empty;
	public bool IsActive { get; set; } = true;
	
	public decimal SuggestedTipPerSong { get; set; } = 1.00m;
	public decimal SuggestedTipPerEvent { get; set; } = 5.00m;
	public bool TippingEnabled { get; set; } = true;
	public TipRecipient TipRecipient { get; set; } = TipRecipient.Host;
	
	public bool KudosEnabled { get; set; } = true;
	public bool AutoApproveKudos { get; set; } = false;
	public int MaxKudosLength { get; set; } = 200;
	public int KudosPerUserLimit { get; set; } = 5;
	
	public bool PhotosEnabled { get; set; } = false;
	public int PhotoRetentionDays { get; set; } = 7;
	public int MaxPhotosPerPerformance { get; set; } = 10;
	
	public int TransitionTimeSeconds { get; set; } = 30;
	public int EstimatedSongDurationSeconds { get; set; } = 240;
	
	public List<User> Managers { get; set; } = [];
	public List<Performance> Performances { get; set; } = [];

	public override string ToString() => Name;
}

public enum EventType
{
	Karaoke,
	OpenJam,
	PoetrySlam,
	OpenMic,
	LiveMusic,
	ComedyNight,
	TriviaNight,
	Other
}

public enum TipRecipient
{
	Host,
	Venue,
	HostAndVenue,
	UserChoice
}
