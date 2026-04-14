namespace LoveQ.Shared.Models;

public class PreselectedKudos : BaseEntity
{
	public int VenueEventID { get; set; }
	public VenueEvent? VenueEvent { get; set; }
	
	public string Message { get; set; } = string.Empty;
	public string Emoji { get; set; } = string.Empty;
	public int SortOrder { get; set; }
	public bool IsActive { get; set; } = true;

	public override string ToString() => $"{Emoji} {Message}";
}
