using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using LoveQ.Services;
using LoveQ.Shared.Data;

namespace LoveQ.PageModels;

public partial class LoginPageModel : ObservableObject
{
    private readonly IDbContextFactory<LoveQDbContext> _dbFactory;
    private readonly ICurrentUserService _currentUserService;
    private readonly IShowNavigationService _showNavigationService;

    [ObservableProperty] private string username = string.Empty;
    [ObservableProperty] private string password = string.Empty;
    [ObservableProperty] private bool rememberMe = true;
    [ObservableProperty] private bool isLoading;
    [ObservableProperty] private string errorMessage = string.Empty;

    public LoginPageModel(
        IDbContextFactory<LoveQDbContext> dbFactory,
        ICurrentUserService currentUserService,
        IShowNavigationService showNavigationService)
    {
        _dbFactory = dbFactory;
        _currentUserService = currentUserService;
        _showNavigationService = showNavigationService;
        LoadSavedCredentials();
    }

    private void LoadSavedCredentials()
    {
        if (Preferences.ContainsKey("RememberMe") && Preferences.Get("RememberMe", false))
        {
            Username = Preferences.Get("SavedUsername", string.Empty);
            Password = Preferences.Get("SavedPassword", string.Empty);
            RememberMe = true;
        }
    }

    private void SaveCredentials()
    {
        if (RememberMe)
        {
            Preferences.Set("RememberMe", true);
            Preferences.Set("SavedUsername", Username);
            Preferences.Set("SavedPassword", Password);
        }
        else
        {
            Preferences.Remove("RememberMe");
            Preferences.Remove("SavedUsername");
            Preferences.Remove("SavedPassword");
        }
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username))
        {
            ErrorMessage = "Please enter username";
            return;
        }

        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;

            await using var db = await _dbFactory.CreateDbContextAsync();

            // AsNoTracking removed — entity must be tracked to save LastLoginAt below
            var user = await db.Users
                .FirstOrDefaultAsync(u => u.Username == Username && u.IsActive);

            if (user == null)
            {
                ErrorMessage = "Invalid username or password";
                return;
            }

            SaveCredentials();
            _currentUserService.SetCurrentUser(user.ID);

            user.LastLoginAt = DateTime.UtcNow;
            user.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();

            var activeShow = await _showNavigationService.GetActiveShowForHostAsync(user.ID);

            if (activeShow != null)
                await Shell.Current.GoToAsync($"showdetail?eventId={activeShow.ID}");
            else
                await Shell.Current.GoToAsync("//venues");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Login failed: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task RegisterAsync()
    {
        await Shell.Current.DisplayAlert("Register", "Registration feature coming soon!", "OK");
    }
}


