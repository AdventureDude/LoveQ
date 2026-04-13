namespace RockQ.Shared.Models;

public class Host : BaseEntity
{
	public int UserID { get; set; }
	public User? User { get; set; }
	public string DisplayName { get; set; } = string.Empty;
	public string Bio { get; set; } = string.Empty;
	public bool IsActive { get; set; } = true;
	
	public string VenmoHandle { get; set; } = string.Empty;
	public string PayPalLink { get; set; } = string.Empty;
	public string CashAppHandle { get; set; } = string.Empty;
	
	public bool PhotoFeatureEnabled { get; set; } = false;
	public int PhotoRetentionDays { get; set; } = 7;
	
	public List<VenueEvent> Events { get; set; } = [];

	public override string ToString() => DisplayName;
}
