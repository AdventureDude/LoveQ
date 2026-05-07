using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using LoveQ.Shared.Data;
using System.Collections.ObjectModel;

namespace LoveQ.PageModels;

public partial class PerformanceItem : ObservableObject
{
    public int Id { get; set; }
    public int StarId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string ArtistName { get; set; } = string.Empty;
    public string OriginalArtist { get; set; } = string.Empty;
    [ObservableProperty] private int position;
    [ObservableProperty] private bool isCompleted;
    [ObservableProperty] private bool isLocked;
}

public partial class QueuedSingerItem : ObservableObject
{
    public int Id { get; set; }
    public int ArtistId { get; set; }
    public string SingerName { get; set; } = string.Empty;
    public string SongTitle { get; set; } = string.Empty;
    [ObservableProperty] private int position;
    [ObservableProperty] private bool isLocked;
}

public partial class ShowQueuePageModel : ObservableObject, IQueryAttributable
{
    private readonly IDbContextFactory<LoveQDbContext> _dbFactory;
    private int _eventId;
    private PerformanceItem? _draggingPerformance;
    private QueuedSingerItem? _draggingSinger;

    [ObservableProperty] private ObservableCollection<PerformanceItem> _performances = [];
    [ObservableProperty] private ObservableCollection<QueuedSingerItem> _queuedSingers = [];
    [ObservableProperty] private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PerformancesLockIcon))]
    private bool performancesLocked;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SingersLockIcon))]
    private bool singersLocked;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PerformancesSectionIcon))]
    [NotifyPropertyChangedFor(nameof(PerformancesGridColumnSpan))]
    [NotifyPropertyChangedFor(nameof(SingersGridColumn))]
    [NotifyPropertyChangedFor(nameof(SingersGridColumnSpan))]
    private bool showPerformances = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SingersSectionIcon))]
    [NotifyPropertyChangedFor(nameof(PerformancesGridColumnSpan))]
    [NotifyPropertyChangedFor(nameof(SingersGridColumn))]
    [NotifyPropertyChangedFor(nameof(SingersGridColumnSpan))]
    private bool showSingers = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HistorySectionIcon))]
    private bool showHistory;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BatchSizeInt))]
    private double batchSize;

    public int BatchSizeInt => (int)Math.Round(BatchSize);

    [ObservableProperty] private ObservableCollection<PerformanceItem> _performanceHistory = [];

    public string PerformancesLockIcon    => PerformancesLocked ? "\U0001F512" : "\U0001F513";
    public string SingersLockIcon         => SingersLocked      ? "\U0001F512" : "\U0001F513";
    public string PerformancesSectionIcon => ShowPerformances    ? "\u25BC" : "\u25B6";
    public string SingersSectionIcon      => ShowSingers         ? "\u25BC" : "\u25B6";
    public string HistorySectionIcon      => ShowHistory          ? "\u25BC" : "\u25B6";

    public int PerformancesGridColumnSpan => ShowSingers     ? 1 : 2;
    public int SingersGridColumn          => ShowPerformances ? 1 : 0;
    public int SingersGridColumnSpan      => ShowPerformances ? 1 : 2;

    public ShowQueuePageModel(IDbContextFactory<LoveQDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
        batchSize = Preferences.Default.Get("QueueBatchSize", 4);
    }

    partial void OnBatchSizeChanged(double value)
        => Preferences.Default.Set("QueueBatchSize", (int)Math.Round(value));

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
                    StarId = p.StarID,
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
            "Remove Performance", $"Remove \"{performance.Title}\"?", "Yes", "Cancel");
        if (!confirm) return;

        bool removeSinger = await Shell.Current.DisplayAlert(
            "Also Remove Singer?",
            $"Remove {performance.ArtistName} from the singer queue as well?", "Yes", "No");

        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var entry = await db.Performances.FindAsync(performance.Id);
            if (entry != null) db.Performances.Remove(entry);

            if (removeSinger)
            {
                var queueEntry = await db.StarQueues.FirstOrDefaultAsync(
                    q => q.VenueEventID == _eventId && q.ArtistID == performance.StarId && q.IsActive);
                if (queueEntry != null) queueEntry.IsActive = false;
                var singerItem = QueuedSingers.FirstOrDefault(s => s.ArtistId == performance.StarId);
                if (singerItem != null)
                {
                    QueuedSingers.Remove(singerItem);
                    for (int i = 0; i < QueuedSingers.Count; i++) QueuedSingers[i].Position = i + 1;
                }
            }

            await db.SaveChangesAsync();
            Performances.Remove(performance);
            for (int i = 0; i < Performances.Count; i++) Performances[i].Position = i + 1;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private async Task PerformanceStartedAsync(PerformanceItem performance)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();

            var entry = await db.Performances
                .Include(p => p.GuestStars)
                .FirstOrDefaultAsync(p => p.ID == performance.Id);
            if (entry is null) return;

            entry.IsCompleted = true;
            entry.UpdatedAt = DateTime.UtcNow;

            // Increment star count
            var star = await db.Artists.FindAsync(entry.StarID);
            if (star != null)
            {
                star.StarPerformances++;
                star.LastPerformanceDate = DateTime.UtcNow;
                star.UpdatedAt = DateTime.UtcNow;
            }

            // Increment guest counts
            foreach (var guest in entry.GuestStars.Where(g => g.ArtistID.HasValue))
            {
                var guestArtist = await db.Artists.FindAsync(guest.ArtistID!.Value);
                if (guestArtist != null)
                {
                    guestArtist.GuestPerformances++;
                    guestArtist.UpdatedAt = DateTime.UtcNow;
                }
            }

            // Rotate singer to bottom of queue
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

            await db.SaveChangesAsync();

            // Reload singer queue within same context
            var queue = await db.StarQueues
                .Where(q => q.VenueEventID == _eventId && q.IsActive)
                .Include(q => q.Artist)
                .OrderBy(q => q.SortOrder)
                .ToListAsync();

            // Update UI
            if (ShowHistory)
                PerformanceHistory.Add(new PerformanceItem
                {
                    Id = performance.Id, StarId = performance.StarId,
                    Title = performance.Title, ArtistName = performance.ArtistName,
                    OriginalArtist = performance.OriginalArtist,
                    Position = PerformanceHistory.Count + 1, IsCompleted = true
                });

            Performances.Remove(performance);
            for (int i = 0; i < Performances.Count; i++) Performances[i].Position = i + 1;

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
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private void TogglePerformancesLock()
    {
        PerformancesLocked = !PerformancesLocked;
        foreach (var p in Performances) p.IsLocked = PerformancesLocked;
    }

    [RelayCommand]
    private void ToggleSingersLock()
    {
        SingersLocked = !SingersLocked;
        foreach (var s in QueuedSingers) s.IsLocked = SingersLocked;
    }

    [RelayCommand]
    private void TogglePerformanceLock(PerformanceItem item) => item.IsLocked = !item.IsLocked;

    [RelayCommand]
    private void ToggleSingerLock(QueuedSingerItem item) => item.IsLocked = !item.IsLocked;

    [RelayCommand]
    private void TogglePerformancesSection() => ShowPerformances = !ShowPerformances;

    [RelayCommand]
    private void ToggleSingersSection() => ShowSingers = !ShowSingers;

    [RelayCommand]
    private void ToggleHistorySection()
    {
        ShowHistory = !ShowHistory;
        if (ShowHistory) LoadHistoryCommand.Execute(null);
    }

    [RelayCommand]
    private async Task LoadHistoryAsync()
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var completed = await db.Performances
                .Where(p => p.VenueEventID == _eventId && p.IsCompleted)
                .Include(p => p.Star)
                .OrderBy(p => p.SortOrder).ThenBy(p => p.CreatedAt)
                .ToListAsync();
            PerformanceHistory = new ObservableCollection<PerformanceItem>(
                completed.Select((p, i) => new PerformanceItem
                {
                    Id = p.ID, StarId = p.StarID, Title = p.Title,
                    ArtistName = p.Star != null ? $"{p.Star.FirstName} {p.Star.LastName}".Trim() : "Unknown",
                    OriginalArtist = p.OriginalArtist ?? string.Empty,
                    Position = i + 1, IsCompleted = true
                }));
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    [RelayCommand]
    private void DragPerformanceStarted(PerformanceItem item)
        => _draggingPerformance = item.IsLocked ? null : item;

    [RelayCommand]
    private async Task DropPerformanceAsync(PerformanceItem target)
    {
        if (_draggingPerformance is null || _draggingPerformance == target) return;
        var from = Performances.IndexOf(_draggingPerformance);
        var to   = Performances.IndexOf(target);
        if (from < 0 || to < 0) { _draggingPerformance = null; return; }
        Performances.Move(from, to);
        for (int i = 0; i < Performances.Count; i++) Performances[i].Position = i + 1;
        await UpdatePerformanceSortOrdersAsync();
        _draggingPerformance = null;
    }

    [RelayCommand]
    private void DragSingerStarted(QueuedSingerItem item)
        => _draggingSinger = item.IsLocked ? null : item;

    [RelayCommand]
    private async Task DropSingerAsync(QueuedSingerItem target)
    {
        if (_draggingSinger is null || _draggingSinger == target) return;
        var from = QueuedSingers.IndexOf(_draggingSinger);
        var to   = QueuedSingers.IndexOf(target);
        if (from < 0 || to < 0) { _draggingSinger = null; return; }
        QueuedSingers.Move(from, to);
        for (int i = 0; i < QueuedSingers.Count; i++) QueuedSingers[i].Position = i + 1;
        await UpdateSortOrdersAsync();
        _draggingSinger = null;
    }

    [RelayCommand]
    private async Task StageBatchAsync()
    {
        var n = BatchSizeInt;
        var topSingers = QueuedSingers.Take(n).ToList();

        // Find each singer's first non-completed performance, preserving queue order
        var staged = topSingers
            .Select(s => Performances.FirstOrDefault(p => p.StarId == s.ArtistId && !p.IsCompleted))
            .Where(p => p is not null)
            .ToList();

        if (staged.Count == 0) return;

        // Move each staged performance into position 0, 1, 2 …
        for (int i = 0; i < staged.Count; i++)
        {
            var idx = Performances.IndexOf(staged[i]!);
            if (idx != i) Performances.Move(idx, i);
        }

        for (int i = 0; i < Performances.Count; i++) Performances[i].Position = i + 1;
        await UpdatePerformanceSortOrdersAsync();
    }

    [RelayCommand]
    private async Task AddSingerAsync()
    {
        await Shell.Current.GoToAsync($"addsinger?eventId={_eventId}");
    }

    [RelayCommand]
    private async Task EditSingerSongsAsync(QueuedSingerItem singer)
        => await Shell.Current.GoToAsync($"singersongs?eventId={_eventId}&artistId={singer.ArtistId}");

    [RelayCommand]
    private async Task EditPerformanceSongsAsync(PerformanceItem performance)
        => await Shell.Current.GoToAsync($"singersongs?eventId={_eventId}&artistId={performance.StarId}");

    [RelayCommand]
    private async Task RemoveSingerAsync(QueuedSingerItem singer)
    {
        bool confirm = await Shell.Current.DisplayAlert(
            "Remove Singer", $"Remove {singer.SingerName} from the queue?", "Yes", "Cancel");
        if (!confirm) return;

        bool removePerformances = await Shell.Current.DisplayAlert(
            "Also Remove Performances?",
            $"Remove all performances added by {singer.SingerName}?", "Yes", "No");

        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync();
            var entry = await db.StarQueues.FindAsync(singer.Id);
            if (entry != null) entry.IsActive = false;

            if (removePerformances)
            {
                var perfEntries = await db.Performances
                    .Where(p => p.VenueEventID == _eventId && p.StarID == singer.ArtistId)
                    .ToListAsync();
                db.Performances.RemoveRange(perfEntries);
                foreach (var p in Performances.Where(p => p.StarId == singer.ArtistId).ToList())
                    Performances.Remove(p);
                for (int i = 0; i < Performances.Count; i++) Performances[i].Position = i + 1;
            }

            await db.SaveChangesAsync();
            QueuedSingers.Remove(singer);
            for (int i = 0; i < QueuedSingers.Count; i++) QueuedSingers[i].Position = i + 1;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
        }
    }
}