using Microsoft.EntityFrameworkCore;
using LoveQ.Shared.Data;
using LoveQ.Shared.Models;

namespace LoveQ.Services;

public interface IShowNavigationService
{
	Task<VenueEvent?> GetActiveShowForHostAsync(int userId);
	Task NavigateToActiveShowIfExistsAsync(int userId);
}

public class ShowNavigationService : IShowNavigationService
{
	private readonly IDbContextFactory<LoveQDbContext> _dbFactory;


    public ShowNavigationService(IDbContextFactory<LoveQDbContext> dbFactory)
	{
        _dbFactory = dbFactory;
	}

	public async Task<VenueEvent?> GetActiveShowForHostAsync(int userId)
	{
		var now = DateTime.Now;
		var currentTime = TimeOnly.FromDateTime(now);
		var twoHoursFromNow = now.AddHours(2);
        await using var db = await _dbFactory.CreateDbContextAsync();  // ← fresh db per call

        // Find the host record for this user
        var host = await db.Hosts
			.Where(h => h.UserID == userId)
			.FirstOrDefaultAsync();

		if (host == null)
			return null;

		// Find active shows that:
		// 1. Are hosted by this user
		// 2. Are happening today and have already started, OR
		// 3. Are happening today and will start within the next 2 hours
		var activeShow = await db.VenueEvents
			.Include(e => e.Venue)
			.Include(e => e.Host)
			.Where(e => e.HostID == host.ID)
			.Where(e => e.EventDate.Date == now.Date)
			.Where(e => 
				// Show has already started and either has no end time or hasn't ended
				(e.StartTime <= currentTime && (e.EndTime == null || e.EndTime >= currentTime)) ||
				// Show starts within the next 2 hours
				(e.EventDate.Date == now.Date && e.StartTime > currentTime && e.StartTime <= TimeOnly.FromDateTime(twoHoursFromNow)))
			.OrderBy(e => e.StartTime)
			.FirstOrDefaultAsync();

		return activeShow;
	}

	public async Task NavigateToActiveShowIfExistsAsync(int userId)
	{
		var activeShow = await GetActiveShowForHostAsync(userId);
		
		if (activeShow != null)
		{
            // Navigate to the show detail page
            await Shell.Current.GoToAsync($"showdetail?eventId={activeShow.ID}");
        }
    }
}
