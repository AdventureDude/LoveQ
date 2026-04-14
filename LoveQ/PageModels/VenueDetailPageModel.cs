using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using LoveQ.Shared.Data;
using LoveQ.Shared.Models;
using System.Collections.ObjectModel;

namespace LoveQ.PageModels;

public sealed record ShowSummary(
    int EventId,
    string Name,
    string DateDisplay,
    string TimeDisplay);

public partial class VenueDetailPageModel : ObservableObject, IQueryAttributable
{
    private readonly IDbContextFactory<LoveQDbContext> _dbFactory;

    [ObservableProperty]
    private int venueId;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasAnySocials))]
    [NotifyPropertyChangedFor(nameof(ShowWebsite))]
    [NotifyPropertyChangedFor(nameof(ShowFacebook))]
    [NotifyPropertyChangedFor(nameof(ShowInstagram))]
    [NotifyPropertyChangedFor(nameof(ShowTwitter))]
    [NotifyPropertyChangedFor(nameof(ShowTikTok))]
    private Venue? venue;

    [ObservableProperty]
    private bool isLoading;

    [ObservableProperty]
    private bool isLoadingShows;

    [ObservableProperty]
    private ObservableCollection<ShowSummary> upcomingShows = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowsToggleLabel))]
    [NotifyPropertyChangedFor(nameof(ShowsSectionTitle))]
    private bool showingOlderShows;

    public string ShowsToggleLabel  => ShowingOlderShows ? "Show Upcoming" : "Show Past Shows";
    public string ShowsSectionTitle  => ShowingOlderShows ? "Past Shows" : "Upcoming Shows";

    public bool HasAnySocials => Venue?.Socials is { } s &&
        (!string.IsNullOrWhiteSpace(s.Website)   ||
         !string.IsNullOrWhiteSpace(s.Facebook)  ||
         !string.IsNullOrWhiteSpace(s.Instagram) ||
         !string.IsNullOrWhiteSpace(s.Twitter)   ||
         !string.IsNullOrWhiteSpace(s.TikTok));

    public bool ShowWebsite   => !string.IsNullOrWhiteSpace(Venue?.Socials.Website);
    public bool ShowFacebook  => !string.IsNullOrWhiteSpace(Venue?.Socials.Facebook);
    public bool ShowInstagram => !string.IsNullOrWhiteSpace(Venue?.Socials.Instagram);
    public bool ShowTwitter   => !string.IsNullOrWhiteSpace(Venue?.Socials.Twitter);
    public bool ShowTikTok    => !string.IsNullOrWhiteSpace(Venue?.Socials.TikTok);

    public VenueDetailPageModel(IDbContextFactory<LoveQDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    // IQueryAttributable is called by MAUI Shell BEFORE OnAppearing,
    // so VenueId is set before LoadVenueCommand fires - no race condition.
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("venueId", out var id))
            VenueId = Convert.ToInt32(id);
    }

    [RelayCommand]
    private async Task LoadVenueAsync()
    {
        if (VenueId <= 0 || IsLoading) return;

        try
        {
            IsLoading = true;
            await using var db = await _dbFactory.CreateDbContextAsync();
            Venue = await db.Venues
                .Include(v => v.Socials)
                .FirstOrDefaultAsync(v => v.ID == VenueId);
            await LoadShowsInternalAsync(db);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Failed to load venue: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task ToggleOlderShowsAsync()
    {
        ShowingOlderShows = !ShowingOlderShows;
        if (VenueId <= 0) return;
        try
        {
            IsLoadingShows = true;
            await using var db = await _dbFactory.CreateDbContextAsync();
            await LoadShowsInternalAsync(db);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", $"Failed to load shows: {ex.Message}", "OK");
        }
        finally
        {
            IsLoadingShows = false;
        }
    }

    [RelayCommand]
    private async Task AddShowAsync()
    {
        await Shell.Current.GoToAsync($"addshow?venueId={VenueId}");
    }

    [RelayCommand]
    private async Task EditVenueAsync()
    {
        await Shell.Current.GoToAsync($"addvenue?venueId={VenueId}");
    }

    [RelayCommand]
    private async Task OpenSocialLinkAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) return;
        var uri = url.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? url : $"https://{url}";
        await Launcher.OpenAsync(uri);
    }

    [RelayCommand]
    private async Task ShowSelectedAsync(ShowSummary show)
    {
        if (show is null) return;
        await Shell.Current.GoToAsync($"showdetail?eventId={show.EventId}");
    }

    private async Task LoadShowsInternalAsync(LoveQDbContext db)
    {
        var today = DateTime.Today;
        IQueryable<VenueEvent> query = db.VenueEvents.Where(e => e.VenueID == VenueId);

        if (!ShowingOlderShows)
            query = query
                .Where(e => e.EventDate >= today && e.EventDate < today.AddDays(7))
                .OrderBy(e => e.EventDate).ThenBy(e => e.StartTime);
        else
            query = query
                .Where(e => e.EventDate < today)
                .OrderByDescending(e => e.EventDate).ThenBy(e => e.StartTime);

        var shows = await query.ToListAsync();
        UpcomingShows = new ObservableCollection<ShowSummary>(
            shows.Select(e => new ShowSummary(
                e.ID,
                e.Name ?? "Unnamed Show",
                e.EventDate.ToString("MMM d, yyyy"),
                FormatTimeRange(e.StartTime, e.EndTime))));
    }

    private static string FormatTimeRange(TimeOnly start, TimeOnly? end)
    {
        var s = start.ToString("h:mm tt");
        return end is null ? s : $"{s} – {end.Value:h:mm tt}";
    }
}