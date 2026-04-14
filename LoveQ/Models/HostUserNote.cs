namespace LoveQ.Models;

public class HostUserNote
{
	public int ID { get; set; }
	public int HostID { get; set; }
	public Host? Host { get; set; }
	public int UserID { get; set; }
	public User? User { get; set; }
	public string Note { get; set; } = string.Empty;
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime? UpdatedAt { get; set; }
	public bool IsImportant { get; set; } = false;

	public override string ToString() => $"Note about {User?.Username} by {Host?.DisplayName}";
}
