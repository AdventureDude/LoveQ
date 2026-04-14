namespace LoveQ.Shared.Models;

public class HostUserNote : BaseEntity
{
	public int HostID { get; set; }
	public Host? Host { get; set; }
	public int UserID { get; set; }
	public User? User { get; set; }
	
	public string Note { get; set; } = string.Empty;
	public bool IsImportant { get; set; } = false;

	public override string ToString() => $"Note about {User?.Username} by {Host?.DisplayName}";
}
