namespace RockQ.Shared.Models;

public class DisplayMessage : BaseEntity
{
	public int VenueEventID { get; set; }
	public VenueEvent? VenueEvent { get; set; }
	public DisplayMessageType Type { get; set; }
	public string Message { get; set; } = string.Empty;
	public int Priority { get; set; } = 0;
	public DateTime? ExpiresAt { get; set; }
	public bool IsActive { get; set; } = true;

	public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
	public bool ShouldDisplay => IsActive && !IsExpired;

	public override string ToString() => Message;
}

public enum DisplayMessageType
{
	HostAlert,
	NextEvent,
	SocialMedia,
	Announcement,
	Birthday,
	Warning
}
