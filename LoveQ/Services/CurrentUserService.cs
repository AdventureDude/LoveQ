namespace LoveQ.Services;

public class CurrentUserService : ICurrentUserService
{
	private int? _currentUserId;

	public int? CurrentUserId => _currentUserId;

	public bool IsLoggedIn => _currentUserId.HasValue;

	public void SetCurrentUser(int userId)
	{
		_currentUserId = userId;
	}

	public void ClearCurrentUser()
	{
		_currentUserId = null;
	}
}
