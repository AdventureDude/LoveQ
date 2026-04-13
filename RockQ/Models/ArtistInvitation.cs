namespace RockQ.Models;

public class ArtistInvitation
{
	public int ID { get; set; }
	public int ArtistID { get; set; }
	public Artist? Artist { get; set; }
	public int InvitedByUserID { get; set; }
	public User? InvitedByUser { get; set; }
	public string Email { get; set; } = string.Empty;
	public string InvitationToken { get; set; } = string.Empty;
	public DateTime SentAt { get; set; } = DateTime.UtcNow;
	public DateTime? ViewedAt { get; set; }
	public DateTime? ClaimedAt { get; set; }
	public DateTime? ExpiresAt { get; set; }
	public InvitationStatus Status { get; set; } = InvitationStatus.Pending;

	public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
	public bool IsValid => Status == InvitationStatus.Pending && !IsExpired;

	public override string ToString() => $"Invitation to {Email}";
}

public enum InvitationStatus
{
	Pending,
	Viewed,
	Claimed,
	Expired,
	Cancelled
}
