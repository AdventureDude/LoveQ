namespace RockQ.Shared.Models;

public class Tip : BaseEntity
{
	public int VenueEventID { get; set; }
	public VenueEvent? VenueEvent { get; set; }
	
	public int ArtistID { get; set; }
	public Artist? Artist { get; set; }
	
	public decimal SuggestedAmount { get; set; }
	public decimal? CustomAmount { get; set; }
	public decimal FinalAmount => CustomAmount ?? SuggestedAmount;
	public int SongsPerformed { get; set; }
	
	public PaymentMethod PaymentMethod { get; set; }
	public TipStatus Status { get; set; } = TipStatus.Suggested;
	
	public DateTime SuggestedAt { get; set; } = DateTime.UtcNow;
	public DateTime? PaidAt { get; set; }
	public bool HostNotified { get; set; } = false;

	public override string ToString() => $"Tip: {FinalAmount:C} for {Artist?.StageName}";
}

public enum PaymentMethod
{
	Venmo,
	PayPal,
	CashApp,
	Cash,
	Other
}

public enum TipStatus
{
	Suggested,
	Pending,
	Paid,
	Declined,
	Skipped
}
