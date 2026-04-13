namespace RockQ.Models;

public class Artist
{
	private string _stageName = string.Empty;

	public int ID { get; set; }
	public int? UserID { get; set; }
	public User? User { get; set; }
	public int? AddedByUserID { get; set; }
	public User? AddedByUser { get; set; }
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public string StageName
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(_stageName))
				return _stageName;

			if (!string.IsNullOrWhiteSpace(FirstName) && !string.IsNullOrWhiteSpace(LastName))
				return $"{FirstName} {LastName[0]}";

			return string.Empty;
		}
		set => _stageName = value;
	}
	public string InvitationEmail { get; set; } = string.Empty;
	public string PhoneNumber { get; set; } = string.Empty;
	public DateTime? InvitationSentAt { get; set; }
	public DateTime? ClaimedAt { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime? LastPerformanceDate { get; set; }
	public bool IsActive { get; set; } = true;

	public bool IsGuestArtist => UserID == null && AddedByUserID != null;
	public bool HasPendingInvitation => !string.IsNullOrWhiteSpace(InvitationEmail) && InvitationSentAt != null && ClaimedAt == null;

	public int GuestPerformances { get; set; } = 0;
	public int StarPerformances { get; set; } = 0;

	public int TotalPerformances => GuestPerformances + StarPerformances;

	public List<string> Pictures { get; set; } = [];

	public string FullName => $"{FirstName} {LastName}".Trim();

	public override string ToString() => FullName;
}
