using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LoveQ.Shared.Data;
using LoveQ.Shared.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;

namespace LoveQ.PageModels;

public class GuestSingerItem
{
    public int? ArtistId { get; set; }
    public string GuestName { get; set; } = string.Empty;
}

public partial class SongItem : ObservableObject
{
    public int Id { get; set; }
    public int StarId { get; set; }
    public int EventId { get; set; }

    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string originalArtist = string.Empty;
    [ObservableProperty] private int keyModifier;
    [ObservableProperty] private int tempoModifier = 100;
    [ObservableProperty] private int sortOrder;
    [ObservableProperty] private bool isDirty;

    public ObservableCollection<GuestSingerItem> Guests { get; } = [];

    partial void OnTitleChanged(string value)         => IsDirty = true;
    partial void OnOriginalArtistChanged(string value) => IsDirty = true;
    partial void OnKeyModifierChanged(int value)       => IsDirty = true;
    partial void OnTempoModifierChanged(int value)     => IsDirty = true;

    [RelayCommand] private void IncrementKey()  => KeyModifier++;
    [RelayCommand] private void DecrementKey()  => KeyModifier--;
    [RelayCommand] private void IncrementTempo() => TempoModifier += 5;
    [RelayCommand] private void DecrementTempo() => TempoModifier = Math.Max(5, TempoModifier - 5);

    [RelayCommand]
    private void RemoveGuest(GuestSingerItem guest)
    {
        Guests.Remove(guest);
        IsDirty = true;
    }
}

public partial class SingerSongsPageModel : ObservableObject, IQueryAttributable
{
    private readonly IDbContextFactory<LoveQDbContext> _dbFactory;
    private int _eventId;
    private int _artistId;
    private List<SingerOption> _allSingers = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageTitle))]
    private string artistName = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasNoSongs))]
    private ObservableCollection<SongItem> songs = [];

    [ObservableProperty] private bool isLoading;

    public bool HasNoSongs => Songs.Count == 0;
    public string PageTitle => string.IsNullOrWhiteSpace(ArtistName) ? "Songs" : $"{ArtistName}'s Songs";

    public SingerSongsPageModel(IDbContextFactory<LoveQDbContext> dbFactory)
        => _dbFactory = dbFactory;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("eventId", out var eid)) _eventId = Convert.ToInt32(eid);
        if (query.TryGetValue("artistId", out var aid)) _artistId = Convert.ToInt32(aid);
        LoadSongsCommand.Execute(null);
    }

    [RelayCommand]
    private async Task LoadSongsAsync()
    {
        if (IsLoading) return;
        IsLoading = true;
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var artist = await db.Artists.FindAsync(_artistId);
            ArtistName = artist?.FullName ?? "Unknown";

            var performances = await db.Performances
                .Where(p => p.VenueEventID == _eventId && p.StarID == _artistId && !p.IsCompleted)
                .Include(p => p.GuestStars).ThenInclude(g => g.Artist)
                .OrderBy(p => p.SortOrder).ThenBy(p => p.CreatedAt)
                .ToListAsync();

            _allSingers = (await db.Artists
                .Where(a => a.IsActive && a.ID != _artistId)
                .OrderBy(a => a.FirstName).ThenBy(a => a.LastName)
                .ToListAsync())
                .Select(a => new SingerOption
                {
                    Id = a.ID,
                    DisplayName = a.HasCustomStageName ? $"{a.StageName} ({a.FullName})" : a.FullName
                }).ToList();

            Songs = new ObservableCollection<SongItem>(performances.Select(p =>
            {
                var item = new SongItem
                {
                    Id = p.ID, StarId = p.StarID, EventId = p.VenueEventID, SortOrder = p.SortOrder,
                    Title = p.Title, OriginalArtist = p.OriginalArtist,
                    KeyModifier = p.KeyModifier, TempoModifier = p.TempoModifier,
                };
                foreach (var g in p.GuestStars)
                    item.Guests.Add(new GuestSingerItem { ArtistId = g.ArtistID, GuestName = g.DisplayName });
                item.IsDirty = false; // reset — load doesn't count as a change
                return item;
            }));
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Failed to load: {ex.Message}", "OK");
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task SaveSongAsync(SongItem song)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var entry = await db.Performances
                .Include(p => p.GuestStars)
                .FirstOrDefaultAsync(p => p.ID == song.Id);
            if (entry is null) return;

            entry.Title          = song.Title.Trim();
            entry.OriginalArtist = song.OriginalArtist.Trim();
            entry.KeyModifier    = song.KeyModifier;
            entry.TempoModifier  = song.TempoModifier;
            entry.SortOrder      = song.SortOrder;
            entry.UpdatedAt      = DateTime.UtcNow;

            entry.GuestStars.Clear();
            foreach (var g in song.Guests)
                entry.GuestStars.Add(new GuestPerformer
                {
                    ArtistID  = g.ArtistId,
                    GuestName = g.ArtistId == null ? g.GuestName : string.Empty
                });

            await db.SaveChangesAsync();
            song.IsDirty = false;
        }
        catch (Exception ex) { await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK"); }
    }

    [RelayCommand]
    private async Task DeleteSongAsync(SongItem song)
    {
        var label = string.IsNullOrWhiteSpace(song.Title) ? "this song" : $"\"{song.Title}\"";
        if (!await Shell.Current.DisplayAlert("Delete Song", $"Remove {label}?", "Yes", "Cancel")) return;
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var entry = await db.Performances.FindAsync(song.Id);
            if (entry != null) db.Performances.Remove(entry);
            await db.SaveChangesAsync();
            Songs.Remove(song);
            for (int i = 0; i < Songs.Count; i++) Songs[i].SortOrder = i;
            OnPropertyChanged(nameof(HasNoSongs));
        }
        catch (Exception ex) { await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK"); }
    }

    [RelayCommand]
    private async Task AddGuestAsync(SongItem song)
    {
        if (!_allSingers.Any()) return;
        var selected = await Shell.Current.DisplayActionSheet(
            "Select Guest Singer", "Cancel", null,
            _allSingers.Select(s => s.DisplayName).ToArray());
        if (string.IsNullOrEmpty(selected) || selected == "Cancel") return;

        var artist = _allSingers.FirstOrDefault(s => s.DisplayName == selected);
        if (artist is null) return;
        song.Guests.Add(new GuestSingerItem { ArtistId = artist.Id, GuestName = artist.DisplayName });
        song.IsDirty = true;
    }

    [RelayCommand]
    private void MoveSongUp(SongItem song)
    {
        var idx = Songs.IndexOf(song);
        if (idx <= 0) return;
        Songs.Move(idx, idx - 1);
        for (int i = 0; i < Songs.Count; i++) Songs[i].SortOrder = i;
    }

    [RelayCommand]
    private void MoveSongDown(SongItem song)
    {
        var idx = Songs.IndexOf(song);
        if (idx < 0 || idx >= Songs.Count - 1) return;
        Songs.Move(idx, idx + 1);
        for (int i = 0; i < Songs.Count; i++) Songs[i].SortOrder = i;
    }

    [RelayCommand]
    private async Task AddNewSongAsync()
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var perf = new Performance
            {
                VenueEventID  = _eventId,
                StarID        = _artistId,
                Title         = string.Empty,
                TempoModifier = 100,
                SortOrder     = Songs.Count,
                CreatedAt     = DateTime.UtcNow,
                UpdatedAt     = DateTime.UtcNow
            };
            db.Performances.Add(perf);
            await db.SaveChangesAsync();

            Songs.Add(new SongItem
            {
                Id = perf.ID, StarId = _artistId, EventId = _eventId,
                SortOrder = Songs.Count - 1, TempoModifier = 100
            });
            OnPropertyChanged(nameof(HasNoSongs));
        }
        catch (Exception ex) { await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK"); }
    }
}
