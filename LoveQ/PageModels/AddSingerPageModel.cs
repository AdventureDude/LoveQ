using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using LoveQ.Shared.Data;
using System.Collections.ObjectModel;

namespace LoveQ.PageModels;

public partial class SingerOption : ObservableObject
{
    public int Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public int StarPerformances { get; set; }
    public int GuestPerformances { get; set; }
}

public partial class AddSingerPageModel : ObservableObject, IQueryAttributable
{
    private readonly IDbContextFactory<LoveQDbContext> _dbFactory;
    private int _eventId;
    private List<SingerOption> _allSingers = [];

    [ObservableProperty] private ObservableCollection<SingerOption> _filteredSingers = [];
    [ObservableProperty] private SingerOption? _selectedSinger;
    [ObservableProperty] private string _singerSearch = string.Empty;
    [ObservableProperty] private string _songTitle = string.Empty;
    [ObservableProperty] private string _originalArtist = string.Empty;
    [ObservableProperty] private int _keyModifier;
    [ObservableProperty] private int _tempoModifier = 100;

    public bool CanAdd => SelectedSinger != null;

    public AddSingerPageModel(IDbContextFactory<LoveQDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("eventId", out var id))
            _eventId = Convert.ToInt32(id);
        LoadSingersCommand.Execute(null);
    }

    [RelayCommand]
    private async Task LoadSingersAsync()
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var artists = await db.Artists
                .Where(a => a.IsActive)
                .OrderBy(a => a.FirstName).ThenBy(a => a.LastName)
                .ToListAsync();

            _allSingers = artists.Select(a => new SingerOption
            {
                Id = a.ID,
                DisplayName = a.HasCustomStageName
                    ? $"{a.StageName} ({a.FullName})"
                    : a.FullName,
                StarPerformances  = a.StarPerformances,
                GuestPerformances = a.GuestPerformances
            }).ToList();

            FilteredSingers = new ObservableCollection<SingerOption>(_allSingers);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Failed to load singers: {ex.Message}", "OK");
        }
    }

    [RelayCommand]
    private void SearchSingers()
    {
        if (string.IsNullOrWhiteSpace(SingerSearch))
        {
            FilteredSingers = new ObservableCollection<SingerOption>(_allSingers);
        }
        else
        {
            var filtered = _allSingers
                .Where(s => s.DisplayName.Contains(SingerSearch, StringComparison.OrdinalIgnoreCase))
                .ToList();
            FilteredSingers = new ObservableCollection<SingerOption>(filtered);
        }
    }

    partial void OnSingerSearchChanged(string value) => SearchSingersCommand.Execute(null);
    partial void OnSelectedSingerChanged(SingerOption? value)
    {
        OnPropertyChanged(nameof(CanAdd));
        AddToQueueCommand.NotifyCanExecuteChanged();
    }

    partial void OnSongTitleChanged(string value)
    {
        OnPropertyChanged(nameof(CanAdd));
        AddToQueueCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void IncrementKey() => KeyModifier++;

    [RelayCommand]
    private void DecrementKey() => KeyModifier--;

    [RelayCommand]
    private void IncrementTempo() => TempoModifier += 5;

    [RelayCommand]
    private void DecrementTempo() => TempoModifier = Math.Max(5, TempoModifier - 5);

    [RelayCommand]
    private async Task AddNewSingerAsync()
    {
        string? name = await Shell.Current.DisplayPromptAsync(
            "New Singer", "Enter singer's name:", "Add", "Cancel");
        if (string.IsNullOrWhiteSpace(name)) return;

        var parts = name.Trim().Split(' ', 2);
        await using var db = await _dbFactory.CreateDbContextAsync();

        var artist = new LoveQ.Shared.Models.Artist
        {
            FirstName = parts[0],
            LastName = parts.Length > 1 ? parts[1] : string.Empty,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        db.Artists.Add(artist);
        await db.SaveChangesAsync();

        var option = new SingerOption { Id = artist.ID, DisplayName = name };
        _allSingers.Add(option);
        FilteredSingers.Add(option);
        SelectedSinger = option;
    }

    [RelayCommand(CanExecute = nameof(CanAdd))]
    private async Task AddToQueueAsync()
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            // Always create a new Performance entry for the song
            db.Performances.Add(new LoveQ.Shared.Models.Performance
            {
                VenueEventID = _eventId,
                StarID       = SelectedSinger!.Id,
                Title        = SongTitle,
                OriginalArtist = OriginalArtist,
                KeyModifier  = KeyModifier,
                TempoModifier = TempoModifier,
                CreatedAt    = DateTime.UtcNow,
                UpdatedAt    = DateTime.UtcNow
            });

            // Only add to the singer queue if they aren't already in it
            bool alreadyQueued = await db.StarQueues
                .AnyAsync(q => q.VenueEventID == _eventId && q.ArtistID == SelectedSinger.Id && q.IsActive);

            if (!alreadyQueued)
            {
                int sortOrder = await db.StarQueues
                    .CountAsync(q => q.VenueEventID == _eventId && q.IsActive);

                db.StarQueues.Add(new LoveQ.Shared.Models.StarQueue
                {
                    VenueEventID = _eventId,
                    ArtistID     = SelectedSinger.Id,
                    SortOrder    = sortOrder,
                    IsActive     = true,
                    CreatedAt    = DateTime.UtcNow,
                    UpdatedAt    = DateTime.UtcNow
                });
            }

            await db.SaveChangesAsync();
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }
}