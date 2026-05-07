namespace LoveQ.Shared.Models;

public class Artist : BaseEntity
{
	private string _stageName = string.Empty;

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
	public string PhoneNumber { get; set; } = string.Empty;
	
	public string InvitationEmail { get; set; } = string.Empty;
	public DateTime? InvitationSentAt { get; set; }
	public DateTime? ClaimedAt { get; set; }
	
	public DateTime? LastPerformanceDate { get; set; }
	public bool IsActive { get; set; } = true;
	
	public int GuestPerformances { get; set; } = 0;
	public int StarPerformances { get; set; } = 0;
	public int TotalPerformances => GuestPerformances + StarPerformances;
	
	public bool HasPhotoUpgrade { get; set; } = false;
	public int PhotoRetentionDays { get; set; } = 7;
	
	public List<string> Pictures { get; set; } = [];
	
	public bool HasCustomStageName => !string.IsNullOrWhiteSpace(_stageName);
	public string FullName => $"{FirstName} {LastName}".Trim();
	public bool IsGuestArtist => UserID == null && AddedByUserID != null;
	public bool HasPendingInvitation => !string.IsNullOrWhiteSpace(InvitationEmail) && InvitationSentAt != null && ClaimedAt == null;

	public override string ToString() => FullName;
}
