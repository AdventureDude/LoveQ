using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using LoveQ.Shared.Data;
using LoveQ.Shared.Models;

namespace LoveQ.PageModels;

public partial class ShowDetailPageModel : ObservableObject, IQueryAttributable
{
    private readonly IDbContextFactory<LoveQDbContext> _dbFactory;

    [ObservableProperty]
    private int eventId;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PerformanceCount))]
    [NotifyPropertyChangedFor(nameof(TimeDisplay))]
    [NotifyPropertyChangedFor(nameof(AvgSongDurationDisplay))]
    [NotifyPropertyChangedFor(nameof(TransitionTimeDisplay))]
    private VenueEvent? venueEvent;

    public int    PerformanceCount      => VenueEvent?.Performances.Count ?? 0;
    public string TimeDisplay           => VenueEvent is null ? string.Empty
        : VenueEvent.EndTime is null
            ? VenueEvent.StartTime.ToString("h:mm tt")
            : $"{VenueEvent.StartTime:h:mm tt} \u2013 {VenueEvent.EndTime.Value:h:mm tt}";
    public string AvgSongDurationDisplay => VenueEvent is null ? string.Empty
        : $"{VenueEvent.EstimatedSongDurationSeconds / 60} min";
    public string TransitionTimeDisplay  => VenueEvent is null ? string.Empty
        : $"{VenueEvent.TransitionTimeSeconds} sec";

    [ObservableProperty]
    private bool isLoading;

    public ShowDetailPageModel(IDbContextFactory<LoveQDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    // IQueryAttributable is called by MAUI Shell BEFORE OnAppearing,
    // so EventId is set before LoadEventCommand fires — no race condition.
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("eventId", out var id))
            EventId = Convert.ToInt32(id);
    }

    [RelayCommand]
    private async Task LoadEventAsync()
    {
        // Guard prevents double execution if command is called twice
        if (EventId <= 0 || IsLoading) return;

        try
        {
            IsLoading = true;

            await using var db = await _dbFactory.CreateDbContextAsync();

            VenueEvent = await db.VenueEvents
                .Include(e => e.Venue)
                .Include(e => e.Host)
                    .ThenInclude(h => h!.User)
                .Include(e => e.Performances)
                .FirstOrDefaultAsync(e => e.ID == EventId);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Failed to load event: {ex.Message}", "OK");
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task ViewQueueAsync()
    {
        if (EventId <= 0) return;
        await Shell.Current.GoToAsync($"showqueue?eventId={EventId}");
    }

    [RelayCommand]
    private async Task EditShowAsync()
    {
        if (EventId <= 0) return;
        await Shell.Current.GoToAsync($"addshow?eventId={EventId}");
    }
}