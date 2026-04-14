namespace LoveQ.Services;

public interface ICurrentUserService
{
	int? CurrentUserId { get; }
	void SetCurrentUser(int userId);
	void ClearCurrentUser();
	bool IsLoggedIn { get; }
}
