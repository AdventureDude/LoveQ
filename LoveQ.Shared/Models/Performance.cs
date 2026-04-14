namespace LoveQ.Shared.Models;

public class Performance : BaseEntity
{
	public int VenueEventID { get; set; }

	public int StarID { get; set; }
	public Artist? Star { get; set; }
	public List<GuestPerformer> GuestStars { get; set; } = [];
	public PerformanceType Type { get; set; } = PerformanceType.KaraokeSong;

	public string Title { get; set; } = string.Empty;
	public string OriginalArtist { get; set; } = string.Empty;
	public string Notes { get; set; } = string.Empty;

	public int KeyModifier { get; set; } = 0;
	public int TempoModifier { get; set; } = 100;
	public int EstimatedDurationSeconds { get; set; } = 210;
	public int SortOrder { get; set; } = 0;
	public bool IsCompleted { get; set; } = false;

	public override string ToString() => !string.IsNullOrWhiteSpace(Title) ? Title : $"Performance {ID}";
}

public class GuestPerformer
{
	public int? ArtistID { get; set; }
	public Artist? Artist { get; set; }
	public string GuestName { get; set; } = string.Empty;

	public string DisplayName => Artist?.StageName ?? GuestName;

	public override string ToString() => DisplayName;
}

public enum PerformanceType
{
	KaraokeSong,
	Song,
	Scene
}