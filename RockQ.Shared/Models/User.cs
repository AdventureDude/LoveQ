namespace RockQ.Shared.Models;

public class User : BaseEntity
{
	public string Email { get; set; } = string.Empty;
	public string PasswordHash { get; set; } = string.Empty;
	public string Username { get; set; } = string.Empty;
	public DateTime? Birthday { get; set; }
	public UserRole Role { get; set; } = UserRole.Standard;
	public bool IsActive { get; set; } = true;
	public DateTime? LastLoginAt { get; set; }
	public List<string> Permissions { get; set; } = [];

	public bool HasPermission(string permission) => Permissions.Contains(permission) || Role == UserRole.Admin;

	public override string ToString() => Username;
}

public enum UserRole
{
	Standard,
	Moderator,
	VenueManager,
	Admin
}
