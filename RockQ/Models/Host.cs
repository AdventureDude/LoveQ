namespace RockQ.Models;

public class Host
{
	public int ID { get; set; }
	public int UserID { get; set; }
	public User? User { get; set; }
	public string DisplayName { get; set; } = string.Empty;
	public string Bio { get; set; } = string.Empty;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public bool IsActive { get; set; } = true;

	public List<VenueEvent> Events { get; set; } = [];

	public override string ToString() => DisplayName;
}

public class VenueEvent
{
	public int ID { get; set; }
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
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public bool IsActive { get; set; } = true;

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
