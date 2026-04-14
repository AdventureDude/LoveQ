using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using LoveQ.Services;
using Font = Microsoft.Maui.Font;
namespace LoveQ;

public partial class AppShell : Shell
{
	private readonly ICurrentUserService _currentUserService;
	private readonly IShowNavigationService _showNavigationService;

	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute("showdetail", typeof(Pages.ShowDetailPage));
		Routing.RegisterRoute("showqueue", typeof(Pages.ShowQueuePage));
		Routing.RegisterRoute("addsinger", typeof(Pages.AddSingerPage));
		Routing.RegisterRoute("addvenue", typeof(Pages.AddVenuePage));
		Routing.RegisterRoute("addshow", typeof(Pages.AddShowPage));

        var currentTheme = Application.Current!.RequestedTheme;		
		ThemeSegmentedControl.SelectedIndex = currentTheme == AppTheme.Light ? 0 : 1;

		// Get services from the service provider
		_currentUserService = Application.Current!.Handler!.MauiContext!.Services.GetRequiredService<ICurrentUserService>();
		_showNavigationService = Application.Current!.Handler!.MauiContext!.Services.GetRequiredService<IShowNavigationService>();

		// Don't check for active shows here - we'll do it after login
	}

	private async Task CheckAndNavigateToActiveShowAsync()
	{
		// TODO: Replace with actual logged-in user ID
		// For now, this demonstrates the flow - you'll want to set this after actual login
		// _currentUserService.SetCurrentUser(1); // Example user ID

		if (_currentUserService.IsLoggedIn && _currentUserService.CurrentUserId.HasValue)
		{
			try
			{
				await _showNavigationService.NavigateToActiveShowIfExistsAsync(_currentUserService.CurrentUserId.Value);
			}
			catch (Exception ex)
			{
				// Log or handle the error silently - don't interrupt the user experience
				System.Diagnostics.Debug.WriteLine($"Error checking for active show: {ex.Message}");
			}
		}
	}

	/// <summary>
	/// Public method to trigger active show check. Call this after user login.
	/// </summary>
	public async Task CheckForActiveShowAsync()
	{
		await CheckAndNavigateToActiveShowAsync();
	}

	public static async Task DisplaySnackbarAsync(string message)
	{
		CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

		var snackbarOptions = new SnackbarOptions
		{
			BackgroundColor = Color.FromArgb("#FF3300"),
			TextColor = Colors.White,
			ActionButtonTextColor = Colors.Yellow,
			CornerRadius = new CornerRadius(0),
			Font = Font.SystemFontOfSize(18),
			ActionButtonFont = Font.SystemFontOfSize(14)
		};

		var snackbar = Snackbar.Make(message, visualOptions: snackbarOptions);

		await snackbar.Show(cancellationTokenSource.Token);
	}

	public static async Task DisplayToastAsync(string message)
	{
		// Toast is currently not working in MCT on Windows
		if (OperatingSystem.IsWindows())
			return;

		var toast = Toast.Make(message, textSize: 18);

		var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
		await toast.Show(cts.Token);
	}

	private void SfSegmentedControl_SelectionChanged(object? sender, Syncfusion.Maui.Toolkit.SegmentedControl.SelectionChangedEventArgs e)
	{
		Application.Current!.UserAppTheme = e.NewIndex == 0 ? AppTheme.Light : AppTheme.Dark;
	}

	private async void OnLogoutClicked(object? sender, EventArgs e)
	{
		// Clear the current user
		_currentUserService.ClearCurrentUser();

		// Close the flyout
		FlyoutIsPresented = false;

		// Navigate to login page
		await GoToAsync("//login");
	}
}
