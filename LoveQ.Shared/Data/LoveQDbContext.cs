using Microsoft.EntityFrameworkCore;
using LoveQ.Shared.Models;

namespace LoveQ.Shared.Data;

public class LoveQDbContext : DbContext
{
	// User-related entities
	public DbSet<User> Users { get; set; }
	public DbSet<Artist> Artists { get; set; }
	public DbSet<Host> Hosts { get; set; }
	
	// Venue-related entities
	public DbSet<Venue> Venues { get; set; }
	public DbSet<VenueEvent> VenueEvents { get; set; }
	
	// Performance-related entities
	public DbSet<Performance> Performances { get; set; }
	public DbSet<PerformanceQueue> PerformanceQueues { get; set; }
	public DbSet<StarQueue> StarQueues { get; set; }
	
	// Display-related entities
	public DbSet<DisplayMessage> DisplayMessages { get; set; }
	public DbSet<DisplaySettings> DisplaySettings { get; set; }
	
	// Social-related entities
	public DbSet<UserFriend> UserFriends { get; set; }
	public DbSet<UserFan> UserFans { get; set; }
	public DbSet<ArtistInvitation> ArtistInvitations { get; set; }
	public DbSet<HostUserNote> HostUserNotes { get; set; }
	
	// Tipping & Kudos
	public DbSet<Tip> Tips { get; set; }
	public DbSet<Kudos> Kudos { get; set; }
	public DbSet<PreselectedKudos> PreselectedKudos { get; set; }
	
	// Photos
	public DbSet<PerformancePhoto> PerformancePhotos { get; set; }
	public DbSet<PerformanceRecording> PerformanceRecordings { get; set; }

	public LoveQDbContext(DbContextOptions<LoveQDbContext> options) : base(options)
	{
	}

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
		if (!optionsBuilder.IsConfigured)
		{
			optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=LoveQ;Trusted_Connection=true");
		}
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		// ========================================
		// Global Query Filters (Soft Delete)
		// ========================================
		modelBuilder.Entity<Artist>().HasQueryFilter(a => a.IsActive);
		modelBuilder.Entity<Host>().HasQueryFilter(h => h.IsActive);
		modelBuilder.Entity<User>().HasQueryFilter(u => u.IsActive);
		modelBuilder.Entity<VenueEvent>().HasQueryFilter(e => e.IsActive);
		modelBuilder.Entity<StarQueue>().HasQueryFilter(s => s.IsActive);
		modelBuilder.Entity<DisplayMessage>().HasQueryFilter(d => d.IsActive);
		modelBuilder.Entity<UserFan>().HasQueryFilter(f => f.IsActive);
		modelBuilder.Entity<PreselectedKudos>().HasQueryFilter(k => k.IsActive);

		// ========================================
		// Many-to-Many Relationships
		// ========================================
		
		// Venue <-> User (Managers)
		modelBuilder.Entity<Venue>()
			.HasMany(v => v.Managers)
			.WithMany()
			.UsingEntity(j => j.ToTable("VenueManagers"));

		// VenueEvent <-> User (Managers)
		modelBuilder.Entity<VenueEvent>()
			.HasMany(e => e.Managers)
			.WithMany()
			.UsingEntity(j => j.ToTable("EventManagers"));

		// ========================================
		// Owned Entities (Value Objects)
		// ========================================

		// SocialMedia is owned by Venue (stored in same table)
		modelBuilder.Entity<Venue>()
			.OwnsOne(v => v.Socials, social =>
			{
				social.Property(s => s.Facebook).HasMaxLength(200);
				social.Property(s => s.Instagram).HasMaxLength(200);
				social.Property(s => s.Twitter).HasMaxLength(200);
				social.Property(s => s.Website).HasMaxLength(500);
				social.Property(s => s.TikTok).HasMaxLength(200);
			});

		// VenueHours, AgeRestriction - owned collections (stored in separate tables)
		modelBuilder.Entity<Venue>()
			.OwnsMany(v => v.RegularHours, hours =>
			{
				hours.ToTable("VenueRegularHours");
				hours.WithOwner().HasForeignKey("VenueID");
				hours.Property<int>("Id");
				hours.HasKey("Id");
			});

		modelBuilder.Entity<Venue>()
			.OwnsMany(v => v.KitchenHours, hours =>
			{
				hours.ToTable("VenueKitchenHours");
				hours.WithOwner().HasForeignKey("VenueID");
				hours.Property<int>("Id");
				hours.HasKey("Id");
			});

		modelBuilder.Entity<Venue>()
			.OwnsMany(v => v.AgeRestrictions, restriction =>
			{
				restriction.ToTable("VenueAgeRestrictions");
				restriction.WithOwner().HasForeignKey("VenueID");
				restriction.Property<int>("Id");
				restriction.HasKey("Id");
			});

		// GuestPerformer - owned collection by Performance
		modelBuilder.Entity<Performance>()
			.OwnsMany(p => p.GuestStars, guest =>
			{
				guest.ToTable("PerformanceGuests");
				guest.WithOwner().HasForeignKey("PerformanceID");
				guest.Property<int>("Id");
				guest.HasKey("Id");
			});

		// ========================================
		// Indexes for Performance
		// ========================================
		
		// User indexes
		modelBuilder.Entity<User>()
			.HasIndex(u => u.Email)
			.IsUnique();

		// Artist indexes
		modelBuilder.Entity<Artist>()
			.HasIndex(a => a.LastName);

		// Venue indexes
		modelBuilder.Entity<Venue>()
			.HasIndex(v => new { v.City, v.State });
		
		modelBuilder.Entity<Venue>()
			.HasIndex(v => v.Name);

		// VenueEvent indexes
		modelBuilder.Entity<VenueEvent>()
			.HasIndex(e => e.EventDate);
		
		modelBuilder.Entity<VenueEvent>()
			.HasIndex(e => e.VenueID);

		// Queue indexes (CRITICAL for performance)
		modelBuilder.Entity<PerformanceQueue>()
			.HasIndex(p => new { p.VenueEventID, p.SortOrder });
		
		modelBuilder.Entity<StarQueue>()
			.HasIndex(s => new { s.VenueEventID, s.SortOrder });

		// Kudos/Tips indexes
		modelBuilder.Entity<Kudos>()
			.HasIndex(k => k.PerformanceID);
		
		modelBuilder.Entity<Tip>()
			.HasIndex(t => t.VenueEventID);

		// ========================================
		// String Length Constraints
		// ========================================
		
		// User
		modelBuilder.Entity<User>()
			.Property(u => u.Email)
			.HasMaxLength(256)
			.IsRequired();
		
		modelBuilder.Entity<User>()
			.Property(u => u.Username)
			.HasMaxLength(100)
			.IsRequired();

		// Artist
		modelBuilder.Entity<Artist>()
			.Property(a => a.FirstName)
			.HasMaxLength(100);
		
		modelBuilder.Entity<Artist>()
			.Property(a => a.LastName)
			.HasMaxLength(100);
		
		modelBuilder.Entity<Artist>()
			.Property(a => a.PhoneNumber)
			.HasMaxLength(20);

		// Venue
		modelBuilder.Entity<Venue>()
			.Property(v => v.Name)
			.HasMaxLength(200)
			.IsRequired();
		
		modelBuilder.Entity<Venue>()
			.Property(v => v.Address)
			.HasMaxLength(500);
		
		modelBuilder.Entity<Venue>()
			.Property(v => v.City)
			.HasMaxLength(100);
		
		modelBuilder.Entity<Venue>()
			.Property(v => v.State)
			.HasMaxLength(50);
		
		modelBuilder.Entity<Venue>()
			.Property(v => v.ZipCode)
			.HasMaxLength(20);

		// VenueEvent
		modelBuilder.Entity<VenueEvent>()
			.Property(e => e.Name)
			.HasMaxLength(200)
			.IsRequired();

		// Performance
		modelBuilder.Entity<Performance>()
			.Property(p => p.Title)
			.HasMaxLength(300);
		
		modelBuilder.Entity<Performance>()
			.Property(p => p.OriginalArtist)
			.HasMaxLength(200);

		// ========================================
		// Decimal Precision
		// ========================================
		
		modelBuilder.Entity<VenueEvent>()
			.Property(e => e.SuggestedTipPerSong)
			.HasPrecision(18, 2);
		
		modelBuilder.Entity<VenueEvent>()
			.Property(e => e.SuggestedTipPerEvent)
			.HasPrecision(18, 2);

		modelBuilder.Entity<Tip>()
			.Property(t => t.SuggestedAmount)
			.HasPrecision(18, 2);
		
		modelBuilder.Entity<Tip>()
			.Property(t => t.CustomAmount)
			.HasPrecision(18, 2);

		// ========================================
		// Delete Behaviors
		// ========================================
		
		// Artist -> Performance (optional relationship, allow orphaned performances)
		modelBuilder.Entity<Performance>()
			.HasOne(p => p.Star)
			.WithMany()
			.HasForeignKey(p => p.StarID)
			.OnDelete(DeleteBehavior.Restrict);

		// VenueEvent -> Performance (cascade delete)
		modelBuilder.Entity<VenueEvent>()
			.HasMany(e => e.Performances)
			.WithOne()
			.OnDelete(DeleteBehavior.Cascade);

		// Host -> VenueEvent (restrict - can't delete host with events)
		modelBuilder.Entity<Host>()
			.HasMany(h => h.Events)
			.WithOne(e => e.Host)
			.HasForeignKey(e => e.HostID)
			.OnDelete(DeleteBehavior.Restrict);

		// ========================================
		// Navigation Properties Configuration
		// ========================================
		
		// Artist invited by user relationship
		modelBuilder.Entity<Artist>()
			.HasOne(a => a.AddedByUser)
			.WithMany()
			.HasForeignKey(a => a.AddedByUserID)
			.OnDelete(DeleteBehavior.Restrict);

		// Artist user relationship
		modelBuilder.Entity<Artist>()
			.HasOne(a => a.User)
			.WithMany()
			.HasForeignKey(a => a.UserID)
			.OnDelete(DeleteBehavior.Restrict);

		// UserFriend relationships (prevent cascade)
		modelBuilder.Entity<UserFriend>()
			.HasOne(uf => uf.User)
			.WithMany()
			.HasForeignKey(uf => uf.UserID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<UserFriend>()
			.HasOne(uf => uf.Friend)
			.WithMany()
			.HasForeignKey(uf => uf.FriendID)
			.OnDelete(DeleteBehavior.Restrict);

		// Host -> User (restrict)
		modelBuilder.Entity<Host>()
			.HasOne(h => h.User)
			.WithMany()
			.HasForeignKey(h => h.UserID)
			.OnDelete(DeleteBehavior.Restrict);

		// UserFan relationships (prevent cascade)
		modelBuilder.Entity<UserFan>()
			.HasOne(f => f.User)
			.WithMany()
			.HasForeignKey(f => f.UserID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<UserFan>()
			.HasOne(f => f.Artist)
			.WithMany()
			.HasForeignKey(f => f.ArtistID)
			.OnDelete(DeleteBehavior.Restrict);

		// ArtistInvitation relationships
		modelBuilder.Entity<ArtistInvitation>()
			.HasOne(i => i.Artist)
			.WithMany()
			.HasForeignKey(i => i.ArtistID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<ArtistInvitation>()
			.HasOne(i => i.InvitedByUser)
			.WithMany()
			.HasForeignKey(i => i.InvitedByUserID)
			.OnDelete(DeleteBehavior.Restrict);

		// HostUserNote relationships
		modelBuilder.Entity<HostUserNote>()
			.HasOne(n => n.Host)
			.WithMany()
			.HasForeignKey(n => n.HostID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<HostUserNote>()
			.HasOne(n => n.User)
			.WithMany()
			.HasForeignKey(n => n.UserID)
			.OnDelete(DeleteBehavior.Restrict);

		// Tip relationships
		modelBuilder.Entity<Tip>()
			.HasOne(t => t.VenueEvent)
			.WithMany()
			.HasForeignKey(t => t.VenueEventID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<Tip>()
			.HasOne(t => t.Artist)
			.WithMany()
			.HasForeignKey(t => t.ArtistID)
			.OnDelete(DeleteBehavior.Restrict);

		// Kudos relationships
		modelBuilder.Entity<Kudos>()
			.HasOne(k => k.Performance)
			.WithMany()
			.HasForeignKey(k => k.PerformanceID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<Kudos>()
			.HasOne(k => k.ToArtist)
			.WithMany()
			.HasForeignKey(k => k.ToArtistID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<Kudos>()
			.HasOne(k => k.FromUser)
			.WithMany()
			.HasForeignKey(k => k.FromUserID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<Kudos>()
			.HasOne(k => k.VenueEvent)
			.WithMany()
			.HasForeignKey(k => k.VenueEventID)
			.OnDelete(DeleteBehavior.Restrict);

		// PreselectedKudos relationships
		modelBuilder.Entity<PreselectedKudos>()
			.HasOne(k => k.VenueEvent)
			.WithMany()
			.HasForeignKey(k => k.VenueEventID)
			.OnDelete(DeleteBehavior.Restrict);

		// PerformancePhoto relationships
		modelBuilder.Entity<PerformancePhoto>()
			.HasOne(p => p.Performance)
			.WithMany()
			.HasForeignKey(p => p.PerformanceID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<PerformancePhoto>()
			.HasOne(p => p.PerformingArtist)
			.WithMany()
			.HasForeignKey(p => p.PerformingArtistID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<PerformancePhoto>()
			.HasOne(p => p.TakenByUser)
			.WithMany()
			.HasForeignKey(p => p.TakenByUserID)
			.OnDelete(DeleteBehavior.Restrict);

		// DisplayMessage/DisplaySettings relationships
		modelBuilder.Entity<DisplayMessage>()
			.HasOne(d => d.VenueEvent)
			.WithMany()
			.HasForeignKey(d => d.VenueEventID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<DisplaySettings>()
			.HasOne(d => d.VenueEvent)
			.WithMany()
			.HasForeignKey(d => d.VenueEventID)
			.OnDelete(DeleteBehavior.Restrict);

		// PerformanceQueue/StarQueue relationships
		modelBuilder.Entity<PerformanceQueue>()
			.HasOne(q => q.VenueEvent)
			.WithMany()
			.HasForeignKey(q => q.VenueEventID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<PerformanceQueue>()
			.HasOne(q => q.Performance)
			.WithMany()
			.HasForeignKey(q => q.PerformanceID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<StarQueue>()
			.HasOne(q => q.VenueEvent)
			.WithMany()
			.HasForeignKey(q => q.VenueEventID)
			.OnDelete(DeleteBehavior.Restrict);

		modelBuilder.Entity<StarQueue>()
			.HasOne(q => q.Artist)
			.WithMany()
			.HasForeignKey(q => q.ArtistID)
			.OnDelete(DeleteBehavior.Restrict);
	}

	public override int SaveChanges()
	{
		UpdateTimestamps();
		return base.SaveChanges();
	}

	public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
	{
		UpdateTimestamps();
		return base.SaveChangesAsync(cancellationToken);
	}

	private void UpdateTimestamps()
	{
		var entries = ChangeTracker.Entries()
			.Where(e => e.Entity is BaseEntity && (e.State == EntityState.Added || e.State == EntityState.Modified));

		foreach (var entry in entries)
		{
			var entity = (BaseEntity)entry.Entity;

			if (entry.State == EntityState.Added)
			{
				entity.CreatedAt = DateTime.UtcNow;
			}

			entity.UpdatedAt = DateTime.UtcNow;
		}
	}
}
