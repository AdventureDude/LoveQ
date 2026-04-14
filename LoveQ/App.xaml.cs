using Microsoft.Extensions.DependencyInjection;
using LoveQ.Shared.Data;

namespace LoveQ;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		// Seed the database on first run
		Task.Run(async () => await SeedDatabaseAsync());

		return new Window(new AppShell());
	}

	private async Task SeedDatabaseAsync()
	{
		try
		{
			var serviceProvider = Handler?.MauiContext?.Services;
			if (serviceProvider == null)
				return;

			using var scope = serviceProvider.CreateScope();
			var context = scope.ServiceProvider.GetRequiredService<LoveQDbContext>();

			// Ensure database is created
			await context.Database.EnsureCreatedAsync();

			// Seed data
			var seedService = new LoveQ.Shared.Data.SeedDataService(context);
			var seedFilePath = Path.Combine(AppContext.BaseDirectory, "seed-data.json");

			// Check if seed file exists
			if (File.Exists(seedFilePath))
			{
				await seedService.SeedFromJsonAsync(seedFilePath);
			}
			else
			{
				System.Diagnostics.Debug.WriteLine($"Seed file not found at: {seedFilePath}");
			}
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Error seeding database: {ex.Message}");
		}
	}
}