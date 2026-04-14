namespace LoveQ.Models;

public class UserFriend
{
	public int ID { get; set; }
	public int UserID { get; set; }
	public User? User { get; set; }
	public int FriendID { get; set; }
	public User? Friend { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public FriendshipStatus Status { get; set; } = FriendshipStatus.Pending;
	public bool AllowManage { get; set; } = false;
	public DateTime? ManageDuration { get; set; }
	public DateTime? AcceptedAt { get; set; }

	public bool CanManage => AllowManage && (!ManageDuration.HasValue || ManageDuration.Value > DateTime.UtcNow);

	public override string ToString() => $"{User?.Username} → {Friend?.Username}";
}

public enum FriendshipStatus
{
	Pending,
	Accepted,
	Declined,
	Blocked
}
