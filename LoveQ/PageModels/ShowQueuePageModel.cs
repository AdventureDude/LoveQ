using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using LoveQ.Shared.Data;
using System.Collections.ObjectModel;

namespace LoveQ.PageModels;

public partial class PerformanceItem : ObservableObject
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ArtistName { get; set; } = string.Empty;
    public string OriginalArtist { get; set; } = string.Empty;
    [ObservableProperty] private int position;
    [ObservableProperty] private bool isCompleted;
}

public partial class QueuedSingerItem : ObservableObject
{
    public int Id { get; set; }
    public int ArtistId { get; set; }
    public string SingerName { get; set; } = string.Empty;
    public string SongTitle { get; set; } = string.Empty;
    [ObservableProperty] private int position;
}

public partial class ShowQueuePageModel : ObservableObject, IQueryAttributable
{
    private readonly IDbContextFactory<LoveQDbContext> _dbFactory;
    private int _eventId;

    [ObservableProperty] private ObservableCollection<PerformanceItem> _performances = [];
    [ObservableProperty] private ObservableCollection<QueuedSingerItem> _queuedSingers = [];
    [ObservableProperty] private bool _isBusy;

    public ShowQueuePageModel(IDbContextFactory<LoveQDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("eventId", out var id))
            _eventId = Convert.ToInt32(id);
    }

    [RelayCommand]
    private async Task LoadQueueAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var performances = await db.Performances
                .Where(p => p.VenueEventID == _eventId)
                .Include(p => p.Star)
                .OrderBy(p => p.SortOrder).ThenBy(p => p.CreatedAt)
                .ToListAsync();

            var queue = await db.StarQueues
                .Where(q => q.VenueEventID == _eventId && q.IsActive)
                .Include(q => q.Artist)
                .OrderBy(q => q.SortOrder)
                .ToListAsync();

            Performances = new ObservableCollection<PerformanceItem>(
                performances.Select((p, i) => new PerformanceItem
                {
                    Id = p.ID,
                    Title = p.Title,
                    ArtistName = p.Star != null ? $"{p.Star.FirstName} {p.Star.LastName}".Trim() : "Unknown",
                    OriginalArtist = p.OriginalArtist ?? string.Empty,
                    Position = i + 1,
                    IsCompleted = p.IsCompleted
                }));

            QueuedSingers = new ObservableCollection<QueuedSingerItem>(
                queue.Select((q, i) => new QueuedSingerItem
                {
                    Id = q.ID,
                    ArtistId = q.ArtistID,
                    SingerName = q.Artist != null ? $"{q.Artist.FirstName} {q.Artist.LastName}".Trim() : "Unknown",
                    Position = i + 1
                }));
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task MoveSingerUpAsync(QueuedSingerItem singer)
    {
        var idx = QueuedSingers.IndexOf(singer);
        if (idx <= 0) return;

        var above = QueuedSingers[idx - 1];
        QueuedSingers.Move(idx, idx - 1);
        (singer.Position, above.Position) = (above.Position, singer.Position);
        await UpdateSortOrdersAsync();
    }

    [RelayCommand]
    private async Task MoveSingerDownAsync(QueuedSingerItem singer)
    {
        var idx = QueuedSingers.IndexOf(singer);
        if (idx < 0 || idx >= QueuedSingers.Count - 1) return;

        var below = QueuedSingers[idx + 1];
        QueuedSingers.Move(idx, idx + 1);
        (singer.Position, below.Position) = (below.Position, singer.Position);
        await UpdateSortOrdersAsync();
    }

    private async Task UpdateSortOrdersAsync()
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            for (int i = 0; i < QueuedSingers.Count; i++)
            {
                var entry = await db.StarQueues.FindAsync(QueuedSingers[i].Id);
                if (entry != null)
                    entry.SortOrder = i;
            }
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task MovePerformanceUpAsync(PerformanceItem performance)
    {
        var idx = Performances.IndexOf(performance);
        if (idx <= 0) return;
        var above = Performances[idx - 1];
        Performances.Move(idx, idx - 1);
        (performance.Position, above.Position) = (above.Position, performance.Position);
        await UpdatePerformanceSortOrdersAsync();
    }

    [RelayCommand]
    private async Task MovePerformanceDownAsync(PerformanceItem performance)
    {
        var idx = Performances.IndexOf(performance);
        if (idx < 0 || idx >= Performances.Count - 1) return;
        var below = Performances[idx + 1];
        Performances.Move(idx, idx + 1);
        (performance.Position, below.Position) = (below.Position, performance.Position);
        await UpdatePerformanceSortOrdersAsync();
    }

    private async Task UpdatePerformanceSortOrdersAsync()
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            for (int i = 0; i < Performances.Count; i++)
            {
                var entry = await db.Performances.FindAsync(Performances[i].Id);
                if (entry != null)
                    entry.SortOrder = i;
            }
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task RemovePerformanceAsync(PerformanceItem performance)
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "Remove Performance", $"Remove \"{performance.Title}\" from the queue?", "Yes", "Cancel");
        if (!confirm) return;

        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var entry = await db.Performances.FindAsync(performance.Id);
            if (entry != null)
            {
                db.Performances.Remove(entry);
                await db.SaveChangesAsync();
            }
            Performances.Remove(performance);
            for (int i = 0; i < Performances.Count; i++)
                Performances[i].Position = i + 1;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task TogglePerformanceCompleteAsync(PerformanceItem performance)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var entry = await db.Performances
                .Include(p => p.GuestStars)
                .FirstOrDefaultAsync(p => p.ID == performance.Id);
            if (entry is null) return;

            bool completing = !entry.IsCompleted;
            entry.IsCompleted = completing;
            entry.UpdatedAt = DateTime.UtcNow;

            if (completing)
            {
                // Increment star performer count
                var star = await db.Artists.FindAsync(entry.StarID);
                if (star != null)
                {
                    star.StarPerformances++;
                    star.LastPerformanceDate = DateTime.UtcNow;
                    star.UpdatedAt = DateTime.UtcNow;
                }

                // Increment guest performer counts
                foreach (var guest in entry.GuestStars.Where(g => g.ArtistID.HasValue))
                {
                    var guestArtist = await db.Artists.FindAsync(guest.ArtistID!.Value);
                    if (guestArtist != null)
                    {
                        guestArtist.GuestPerformances++;
                        guestArtist.UpdatedAt = DateTime.UtcNow;
                    }
                }

                // Move star's queue entry to the bottom
                var queueEntries = await db.StarQueues
                    .Where(q => q.VenueEventID == _eventId && q.IsActive)
                    .OrderBy(q => q.SortOrder)
                    .ToListAsync();

                var singerEntry = queueEntries.FirstOrDefault(q => q.ArtistID == entry.StarID);
                if (singerEntry != null)
                {
                    queueEntries.Remove(singerEntry);
                    queueEntries.Add(singerEntry);
                    for (int i = 0; i < queueEntries.Count; i++)
                        queueEntries[i].SortOrder = i;

                    singerEntry.TimesPerformed++;
                    singerEntry.LastPerformedAt = DateTime.UtcNow;
                    singerEntry.UpdatedAt = DateTime.UtcNow;
                }
            }

            await db.SaveChangesAsync();
            performance.IsCompleted = entry.IsCompleted;

            if (completing)
            {
                // Reload singer queue to reflect the new order
                var queue = await db.StarQueues
                    .Where(q => q.VenueEventID == _eventId && q.IsActive)
                    .Include(q => q.Artist)
                    .OrderBy(q => q.SortOrder)
                    .ToListAsync();

                QueuedSingers = new ObservableCollection<QueuedSingerItem>(
                    queue.Select((q, i) => new QueuedSingerItem
                    {
                        Id = q.ID,
                        ArtistId = q.ArtistID,
                        SingerName = q.Artist != null ? $"{q.Artist.FirstName} {q.Artist.LastName}".Trim() : "Unknown",
                        Position = i + 1
                    }));
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task AddSingerAsync()
    {
        await Shell.Current.GoToAsync($"addsinger?eventId={_eventId}");
    }

    [RelayCommand]
    private async Task RemoveSingerAsync(QueuedSingerItem singer)
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "Remove Singer", $"Remove {singer.SingerName} from the queue?", "Yes", "Cancel");
        if (!confirm) return;

        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var entry = await db.StarQueues.FindAsync(singer.Id);
            if (entry != null)
            {
                entry.IsActive = false;
                await db.SaveChangesAsync();
            }
            QueuedSingers.Remove(singer);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }
}