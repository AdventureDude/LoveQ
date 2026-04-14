namespace LoveQ.Models;

public class UserFan
{
	public int ID { get; set; }
	public int UserID { get; set; }
	public User? User { get; set; }
	public int ArtistID { get; set; }
	public Artist? Artist { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public bool NotificationsEnabled { get; set; } = true;
	public bool IsActive { get; set; } = true;

	public override string ToString() => $"{User?.Username} follows {Artist?.StageName}";
}
