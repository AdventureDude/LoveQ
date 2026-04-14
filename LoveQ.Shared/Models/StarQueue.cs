namespace LoveQ.Shared.Models;

public class StarQueue : BaseEntity
{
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
