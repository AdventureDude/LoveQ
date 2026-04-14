using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LoveQ.Services;
using LoveQ.Shared.Data;
using LoveQ.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace LoveQ.PageModels;

public partial class AddShowPageModel : ObservableObject, IQueryAttributable
{
    private readonly IDbContextFactory<LoveQDbContext> _dbFactory;
    private readonly ICurrentUserService _currentUserService;
    private int _venueId;
    private int _eventId;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSave))]
    private string name = string.Empty;

    [ObservableProperty]
    private EventType eventType = EventType.Karaoke;

    [ObservableProperty]
    private DateTime eventDate = DateTime.Today;

    [ObservableProperty]
    private TimeSpan startTime = new(20, 0, 0);

    [ObservableProperty]
    private TimeSpan endTime = new(23, 0, 0);

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private int avgSongDurationMins = 4;

    [ObservableProperty]
    private int transitionTimeSecs = 30;

    [ObservableProperty]
    private bool isSaving;

    public bool CanSave => !string.IsNullOrWhiteSpace(Name);
    public bool IsEditing  => _eventId > 0;
    public string PageTitle => IsEditing ? "Edit Show" : "Add Show";
    public string SaveLabel => IsEditing ? "Save Changes" : "Save Show";

    public IReadOnlyList<EventType> EventTypes { get; } = Enum.GetValues<EventType>();

    partial void OnNameChanged(string value) => SaveCommand.NotifyCanExecuteChanged();

    public AddShowPageModel(IDbContextFactory<LoveQDbContext> dbFactory, ICurrentUserService currentUserService)
    {
        _dbFactory = dbFactory;
        _currentUserService = currentUserService;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("venueId", out var venueId))
            _venueId = Convert.ToInt32(venueId);
        if (query.TryGetValue("eventId", out var eventId))
        {
            _eventId = Convert.ToInt32(eventId);
            OnPropertyChanged(nameof(IsEditing));
            OnPropertyChanged(nameof(PageTitle));
            OnPropertyChanged(nameof(SaveLabel));
            LoadEventCommand.Execute(null);
        }
    }

    [RelayCommand]
    private async Task LoadEventAsync()
    {
        if (_eventId <= 0) return;
        try
        {
            IsSaving = true;
            await using var db = await _dbFactory.CreateDbContextAsync();
            var e = await db.VenueEvents.FindAsync(_eventId);
            if (e is null) return;
            Name                = e.Name;
            EventType           = e.Type;
            EventDate           = e.EventDate;
            StartTime           = e.StartTime.ToTimeSpan();
            EndTime             = e.EndTime?.ToTimeSpan() ?? new TimeSpan(23, 0, 0);
            Description         = e.Description;
            AvgSongDurationMins = Math.Max(1, e.EstimatedSongDurationSeconds / 60);
            TransitionTimeSecs  = e.TransitionTimeSeconds;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Failed to load show: {ex.Message}", "OK");
        }
        finally
        {
            IsSaving = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        try
        {
            IsSaving = true;
            await using var db = await _dbFactory.CreateDbContextAsync();

            if (IsEditing)
            {
                var venueEvent = await db.VenueEvents.FindAsync(_eventId);
                if (venueEvent is null)
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Show not found.", "OK");
                    return;
                }
                venueEvent.Name                        = Name.Trim();
                venueEvent.Type                        = EventType;
                venueEvent.EventDate                   = EventDate;
                venueEvent.StartTime                   = TimeOnly.FromTimeSpan(StartTime);
                venueEvent.EndTime                     = TimeOnly.FromTimeSpan(EndTime);
                venueEvent.Description                 = Description.Trim();
                venueEvent.EstimatedSongDurationSeconds = AvgSongDurationMins * 60;
                venueEvent.TransitionTimeSeconds        = TransitionTimeSecs;
                venueEvent.UpdatedAt                   = DateTime.UtcNow;
            }
            else
            {
                var host = await db.Hosts
                    .FirstOrDefaultAsync(h => h.UserID == _currentUserService.CurrentUserId!.Value);

                if (host is null)
                {
                    await Shell.Current.DisplayAlertAsync("Error", "No host profile found for your account.", "OK");
                    return;
                }

                db.VenueEvents.Add(new VenueEvent
                {
                    Name                        = Name.Trim(),
                    Type                        = EventType,
                    VenueID                     = _venueId,
                    HostID                      = host.ID,
                    EventDate                   = EventDate,
                    StartTime                   = TimeOnly.FromTimeSpan(StartTime),
                    EndTime                     = TimeOnly.FromTimeSpan(EndTime),
                    Description                 = Description.Trim(),
                    EstimatedSongDurationSeconds = AvgSongDurationMins * 60,
                    TransitionTimeSeconds        = TransitionTimeSecs,
                    IsActive                    = true,
                    CreatedAt                   = DateTime.UtcNow,
                    UpdatedAt                   = DateTime.UtcNow
                });
            }

            await db.SaveChangesAsync();
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Failed to save show: {ex.Message}", "OK");
        }
        finally
        {
            IsSaving = false;
        }
    }

    [RelayCommand]
    private void IncrementAvgDuration() => AvgSongDurationMins = Math.Min(AvgSongDurationMins + 1, 30);

    [RelayCommand]
    private void DecrementAvgDuration() => AvgSongDurationMins = Math.Max(AvgSongDurationMins - 1, 1);

    [RelayCommand]
    private void IncrementTransition() => TransitionTimeSecs = Math.Min(TransitionTimeSecs + 15, 300);

    [RelayCommand]
    private void DecrementTransition() => TransitionTimeSecs = Math.Max(TransitionTimeSecs - 15, 0);

    [RelayCommand]
    private async Task CancelAsync() => await Shell.Current.GoToAsync("..");
}
