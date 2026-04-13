namespace RockQ.Models;

public class DisplayMessage
{
	public int ID { get; set; }
	public int VenueEventID { get; set; }
	public VenueEvent? VenueEvent { get; set; }
	public DisplayMessageType Type { get; set; }
	public string Message { get; set; } = string.Empty;
	public int Priority { get; set; } = 0;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime? ExpiresAt { get; set; }
	public bool IsActive { get; set; } = true;

	public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
	public bool ShouldDisplay => IsActive && !IsExpired;

	public override string ToString() => Message;
}

public class DisplaySettings
{
	public int ID { get; set; }
	public int VenueEventID { get; set; }
	public VenueEvent? VenueEvent { get; set; }
	public int TopNotificationScrollSpeed { get; set; } = 50;
	public int QueueScrollSpeed { get; set; } = 30;
	public bool ShowNextEventInfo { get; set; } = true;
	public bool ShowSocialMedia { get; set; } = true;
	public string CustomHeader { get; set; } = string.Empty;
	public string CustomFooter { get; set; } = string.Empty;
	public int TopPerformersCount { get; set; } = 3;
	public bool ShowQRCode { get; set; } = true;
	public string QRCodePosition { get; set; } = "BottomRight";

	public override string ToString() => $"Display Settings for Event {VenueEventID}";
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
