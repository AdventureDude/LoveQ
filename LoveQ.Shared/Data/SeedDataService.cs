using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using LoveQ.Shared.Models;

namespace LoveQ.Shared.Data;

public class SeedDataService
{
	private readonly LoveQDbContext _context;

	public SeedDataService(LoveQDbContext context)
	{
		_context = context;
	}

	public async Task SeedFromJsonAsync(string jsonFilePath)
	{
		// Check if database already has data
		if (await _context.Users.AnyAsync())
		{
			Console.WriteLine("Database already contains data. Skipping seed.");
			return;
		}

		Console.WriteLine("Reading seed data from JSON...");
		var json = await File.ReadAllTextAsync(jsonFilePath);
		var seedData = JsonSerializer.Deserialize<SeedDataDto>(json, new JsonSerializerOptions
		{
			PropertyNameCaseInsensitive = true
		});

		if (seedData == null)
		{
			throw new InvalidOperationException("Failed to deserialize seed data");
		}

		Console.WriteLine("Seeding users...");
		await SeedUsers(seedData.Users);

		Console.WriteLine("Seeding venues...");
		await SeedVenues(seedData.Venues);

		Console.WriteLine("Seeding hosts...");
		await SeedHosts(seedData.Hosts);

		Console.WriteLine("Seeding artists...");
		await SeedArtists(seedData.Artists);

		Console.WriteLine("Seeding events...");
		await SeedEvents(seedData.Events);

		Console.WriteLine("Seeding performances...");
		await SeedPerformances(seedData.Performances, seedData.Events);

		Console.WriteLine("Seeding preselected kudos...");
		await SeedPreselectedKudos(seedData.PreselectedKudos, seedData.Events);

		Console.WriteLine("Seed data completed successfully!");
	}

	private async Task SeedUsers(List<UserDto> users)
	{
		foreach (var userDto in users)
		{
			var user = new User
			{
				Email = userDto.Email,
				Username = userDto.Username,
				Role = Enum.Parse<UserRole>(userDto.Role),
				PasswordHash = userDto.PasswordHash ?? "$2a$11$defaultHashForDevelopment",
				Birthday = userDto.Birthday,
				IsActive = true
			};

			_context.Users.Add(user);
		}

		await _context.SaveChangesAsync();
	}

	private async Task SeedVenues(List<VenueDto> venues)
	{
		foreach (var venueDto in venues)
		{
			var venue = new Venue
			{
				Name = venueDto.Name,
				Type = Enum.Parse<VenueType>(venueDto.Type),
				Address = venueDto.Address,
				City = venueDto.City,
				State = venueDto.State,
				ZipCode = venueDto.ZipCode,
				PhoneNumber = venueDto.PhoneNumber ?? string.Empty,
				Latitude = venueDto.Latitude,
				Longitude = venueDto.Longitude,
				Socials = new SocialMedia
				{
					Facebook = venueDto.Socials?.Facebook ?? string.Empty,
					Instagram = venueDto.Socials?.Instagram ?? string.Empty,
					Twitter = venueDto.Socials?.Twitter ?? string.Empty,
					Website = venueDto.Socials?.Website ?? string.Empty,
					TikTok = venueDto.Socials?.TikTok ?? string.Empty
				}
			};

			_context.Venues.Add(venue);
		}

		await _context.SaveChangesAsync();
	}

	private async Task SeedHosts(List<HostDto> hosts)
	{
		foreach (var hostDto in hosts)
		{
			var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == hostDto.UserEmail);
			if (user == null)
			{
				Console.WriteLine($"Warning: User not found for host {hostDto.DisplayName}");
				continue;
			}

			var host = new Host
			{
				UserID = user.ID,
				DisplayName = hostDto.DisplayName,
				Bio = hostDto.Bio ?? string.Empty,
				VenmoHandle = hostDto.VenmoHandle ?? string.Empty,
				PayPalLink = hostDto.PaypalLink ?? string.Empty,
				CashAppHandle = hostDto.CashAppHandle ?? string.Empty,
				IsActive = true
			};

			_context.Hosts.Add(host);
		}

		await _context.SaveChangesAsync();
	}

	private async Task SeedArtists(List<ArtistDto> artists)
	{
		foreach (var artistDto in artists)
		{
			User? user = null;
			User? addedByUser = null;

			if (!string.IsNullOrEmpty(artistDto.UserEmail))
			{
				user = await _context.Users.FirstOrDefaultAsync(u => u.Email == artistDto.UserEmail);
			}

			if (!string.IsNullOrEmpty(artistDto.AddedByEmail))
			{
				addedByUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == artistDto.AddedByEmail);
			}

			var artist = new Artist
			{
				UserID = user?.ID,
				AddedByUserID = addedByUser?.ID,
				FirstName = artistDto.FirstName,
				LastName = artistDto.LastName,
				StageName = artistDto.StageName ?? string.Empty,
				IsActive = true
			};

			_context.Artists.Add(artist);
		}

		await _context.SaveChangesAsync();
	}

	private async Task SeedEvents(List<EventDto> events)
	{
		foreach (var eventDto in events)
		{
			var venue = await _context.Venues.FirstOrDefaultAsync(v => v.Name == eventDto.VenueName);
			if (venue == null)
			{
				Console.WriteLine($"Warning: Venue not found for event {eventDto.Name}");
				continue;
			}

			var host = await _context.Hosts.FirstOrDefaultAsync(h => h.DisplayName == eventDto.HostDisplayName);
			if (host == null)
			{
				Console.WriteLine($"Warning: Host not found for event {eventDto.Name}");
				continue;
			}

			// Handle special date/time values for testing
			var eventDate = eventDto.EventDate == "TODAY" 
				? DateTime.Now.Date 
				: DateTime.Parse(eventDto.EventDate);

			var startTime = eventDto.StartTime == "CURRENT_TIME_PLUS_1_HOUR"
				? TimeOnly.FromDateTime(DateTime.Now.AddHours(1))
				: TimeOnly.Parse(eventDto.StartTime);

			var venueEvent = new VenueEvent
			{
				Name = eventDto.Name,
				Description = eventDto.Description ?? string.Empty,
				Type = Enum.Parse<EventType>(eventDto.EventType),
				VenueID = venue.ID,
				HostID = host.ID,
				EventDate = eventDate,
				StartTime = startTime,
				EndTime = !string.IsNullOrEmpty(eventDto.EndTime) ? TimeOnly.Parse(eventDto.EndTime) : null,
				IsActive = true
			};

			_context.VenueEvents.Add(venueEvent);
		}

		await _context.SaveChangesAsync();
	}

	private async Task SeedPerformances(List<PerformanceDto> performances, List<EventDto> events)
	{
		// Get the first upcoming event to add performances to
		var firstEvent = await _context.VenueEvents
			.OrderBy(e => e.EventDate)
			.FirstOrDefaultAsync();

		if (firstEvent == null)
		{
			Console.WriteLine("No events found to add performances to");
			return;
		}

		int sortOrder = 1;
		foreach (var perfDto in performances)
		{
			var artist = await _context.Artists
				.FirstOrDefaultAsync(a => a.FirstName == perfDto.ArtistFirstName && a.LastName == perfDto.ArtistLastName);

			if (artist == null)
			{
				Console.WriteLine($"Warning: Artist not found for performance {perfDto.Title}");
				continue;
			}

			var performance = new Performance
			{
				StarID = artist.ID,
				Title = perfDto.Title,
				OriginalArtist = perfDto.OriginalArtist,
				Type = Enum.Parse<PerformanceType>(perfDto.Type),
				KeyModifier = perfDto.KeyModifier,
				TempoModifier = perfDto.TempoModifier,
				EstimatedDurationSeconds = 210
			};

			_context.Performances.Add(performance);
			await _context.SaveChangesAsync(); // Save to get ID

			// Add to queue
			var queueEntry = new PerformanceQueue
			{
				VenueEventID = firstEvent.ID,
				PerformanceID = performance.ID,
				SortOrder = sortOrder++,
				Status = sortOrder == 2 ? PerformanceStatus.Current : PerformanceStatus.Queued,
				QueuedAt = DateTime.UtcNow
			};

			_context.PerformanceQueues.Add(queueEntry);

			// Add artist to StarQueue if not already there
			var starQueueExists = await _context.StarQueues
				.AnyAsync(sq => sq.VenueEventID == firstEvent.ID && sq.ArtistID == artist.ID);

			if (!starQueueExists)
			{
				var starQueue = new StarQueue
				{
					VenueEventID = firstEvent.ID,
					ArtistID = artist.ID,
					SortOrder = await _context.StarQueues.CountAsync(sq => sq.VenueEventID == firstEvent.ID) + 1,
					TimesPerformed = 0,
					IsActive = true
				};

				_context.StarQueues.Add(starQueue);
			}
		}

		await _context.SaveChangesAsync();
	}

	private async Task SeedPreselectedKudos(List<PreselectedKudosDto> kudos, List<EventDto> events)
	{
		// Add preselected kudos to all events
		var allEvents = await _context.VenueEvents.ToListAsync();

		foreach (var venueEvent in allEvents)
		{
			int sortOrder = 1;
			foreach (var kudosDto in kudos)
			{
				var preselectedKudos = new PreselectedKudos
				{
					VenueEventID = venueEvent.ID,
					Message = kudosDto.Message,
					Emoji = kudosDto.Emoji,
					SortOrder = sortOrder++,
					IsActive = true
				};

				_context.PreselectedKudos.Add(preselectedKudos);
			}
		}

		await _context.SaveChangesAsync();
	}
}

// DTOs for JSON deserialization
public class SeedDataDto
{
	public List<UserDto> Users { get; set; } = [];
	public List<VenueDto> Venues { get; set; } = [];
	public List<HostDto> Hosts { get; set; } = [];
	public List<ArtistDto> Artists { get; set; } = [];
	public List<EventDto> Events { get; set; } = [];
	public List<PerformanceDto> Performances { get; set; } = [];
	public List<PreselectedKudosDto> PreselectedKudos { get; set; } = [];
}

public class UserDto
{
	public string Email { get; set; } = string.Empty;
	public string Username { get; set; } = string.Empty;
	public string Role { get; set; } = "Standard";
	public string? PasswordHash { get; set; }
	public DateTime? Birthday { get; set; }
}

public class VenueDto
{
	public string Name { get; set; } = string.Empty;
	public string Type { get; set; } = "Bar";
	public string Address { get; set; } = string.Empty;
	public string City { get; set; } = string.Empty;
	public string State { get; set; } = string.Empty;
	public string ZipCode { get; set; } = string.Empty;
	public string? PhoneNumber { get; set; }
	public double? Latitude { get; set; }
	public double? Longitude { get; set; }
	public SocialMediaDto? Socials { get; set; }
}

public class SocialMediaDto
{
	public string Facebook { get; set; } = string.Empty;
	public string Instagram { get; set; } = string.Empty;
	public string Twitter { get; set; } = string.Empty;
	public string Website { get; set; } = string.Empty;
	public string TikTok { get; set; } = string.Empty;
}

public class HostDto
{
	public string UserEmail { get; set; } = string.Empty;
	public string DisplayName { get; set; } = string.Empty;
	public string? Bio { get; set; }
	public string? VenmoHandle { get; set; }
	public string? PaypalLink { get; set; }
	public string? CashAppHandle { get; set; }
}

public class ArtistDto
{
	public string? UserEmail { get; set; }
	public string? AddedByEmail { get; set; }
	public string FirstName { get; set; } = string.Empty;
	public string LastName { get; set; } = string.Empty;
	public string? StageName { get; set; }
}

public class EventDto
{
	public string Name { get; set; } = string.Empty;
	public string? Description { get; set; }
	public string VenueName { get; set; } = string.Empty;
	public string HostDisplayName { get; set; } = string.Empty;
	public string EventDate { get; set; } = string.Empty;
	public string StartTime { get; set; } = string.Empty;
	public string? EndTime { get; set; }
	public string EventType { get; set; } = "Karaoke";
}

public class PerformanceDto
{
	public string ArtistFirstName { get; set; } = string.Empty;
	public string ArtistLastName { get; set; } = string.Empty;
	public string Title { get; set; } = string.Empty;
	public string OriginalArtist { get; set; } = string.Empty;
	public string Type { get; set; } = "KaraokeSong";
	public int KeyModifier { get; set; } = 0;
	public int TempoModifier { get; set; } = 0;
}

public class PreselectedKudosDto
{
	public string Message { get; set; } = string.Empty;
	public string Emoji { get; set; } = string.Empty;
}
