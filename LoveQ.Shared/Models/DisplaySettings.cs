namespace LoveQ.Shared.Models;

public class DisplaySettings : BaseEntity
{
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
