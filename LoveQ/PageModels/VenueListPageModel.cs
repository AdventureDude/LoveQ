using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using LoveQ.Shared.Models;
using Microsoft.EntityFrameworkCore;
using LoveQ.Shared.Data;

namespace LoveQ.PageModels;

public partial class VenueListPageModel : ObservableObject
{
	private readonly IDbContextFactory<LoveQDbContext> _dbFactory;

	[ObservableProperty]
	private ObservableCollection<Venue> venues = [];

	[ObservableProperty]
	private bool isLoading;

	[ObservableProperty]
	private string searchText = string.Empty;

	public VenueListPageModel(IDbContextFactory<LoveQDbContext> dbFactory)
	{
		_dbFactory = dbFactory;
	}

	[RelayCommand]
	private async Task LoadVenuesAsync()
	{
		try
		{
			IsLoading = true;
			await using var db = await _dbFactory.CreateDbContextAsync();

			var venueList = await db.Venues
				.Include(v => v.Socials)
				.OrderBy(v => v.Name)
				.ToListAsync();

			Venues = new ObservableCollection<Venue>(venueList);
		}
		catch (Exception ex)
		{
			await Shell.Current.DisplayAlert("Error", $"Failed to load venues: {ex.Message}", "OK");
		}
		finally
		{
			IsLoading = false;
		}
	}

	[RelayCommand]
	private async Task VenueSelectedAsync(Venue venue)
	{
		if (venue == null)
			return;

		await Shell.Current.GoToAsync($"venuedetail?venueId={venue.ID}");
	}

	[RelayCommand]
	private async Task AddVenueAsync()
	{
		await Shell.Current.GoToAsync("addvenue");
	}

	[RelayCommand]
	private async Task RefreshAsync()
	{
		await LoadVenuesAsync();
	}

	partial void OnSearchTextChanged(string value)
	{
		// TODO: Implement search filtering
		Task.Run(async () => await LoadVenuesAsync());
	}
}