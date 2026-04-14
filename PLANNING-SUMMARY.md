# LoveQ - Karaoke Queue Management System
## Planning Summary & Architecture Document

**Date:** January 2025  
**Status:** Pre-Development Planning Complete  
**Next Step:** Create LoveQ.Shared and refactor models

---

## 📋 Table of Contents
1. [Project Overview](#project-overview)
2. [Architecture Decisions](#architecture-decisions)
3. [Complete Model Specifications](#complete-model-specifications)
4. [Feature Requirements](#feature-requirements)
5. [Implementation Roadmap](#implementation-roadmap)
6. [Seed Data Requirements](#seed-data-requirements)

---

## 🎯 Project Overview

### Vision
A comprehensive karaoke queue management platform with:
- Real-time queue management for hosts
- Mobile app for performers
- Public display screens for venues
- Social features (kudos, photos, tipping)
- Multi-venue/multi-host support

### Target Users
- **Hosts/KJs** - Manage events and queues
- **Performers/Artists** - Sign up, view queue, interact
- **Venue Managers** - Configure venues and events
- **Admins** - Platform administration

### Deployment Strategy
**Phase 1:** Personal testing at own show (notepad replacement)  
**Phase 2:** Add public display, beta with 2-5 hosts  
**Phase 3:** Release Star App for performers  
**Phase 4:** Scale with additional features

---

## 🏗️ Architecture Decisions

### ✅ Decision Summary (15 Core Decisions)

| # | Decision | Choice | Rationale |
|---|----------|--------|-----------|
| 1 | Project Structure | LoveQ.Api + LoveQ.Shared | Clean separation, industry standard |
| 2 | Authentication | Google OAuth (adventrdude@gmail.com = admin) | Easier than passwords, trusted |
| 3 | Real-time Updates | SignalR with polling fallback | Best of both worlds |
| 4 | Database | LocalDB → SQL Server Express | Easy dev-to-prod path |
| 5 | ORM | Entity Framework Core | Standard for .NET |
| 6 | Many-to-Many | EF Core auto-junction | Simpler initially |
| 7 | Seed Data | JSON file approach | Flexible, editable |
| 8 | DbContext Config | Hybrid (conventions + minimal Fluent API) | Clean, minimal code |
| 9 | Query Filters | Auto-exclude inactive (IsActive=false) | Safety, prevent accidents |
| 10 | Delete Strategy | Cascade inactive status (soft delete) | Retain history |
| 11 | Timestamps | BaseEntity base class | DRY & consistent |
| 12 | Nested Objects | Separate tables | Better querying |
| 13 | Performance Indexes | Add to all identified fields | Better search performance |
| 14 | Auto-friend | Yes (when guest claims profile) | Smooth social connection |
| 15 | Duplicate Profiles | Merge with alert | Clean data |

### Application Architecture

```
┌─────────────────────────────────────────────────────┐
│                   LoveQ Ecosystem                    │
├─────────────────────────────────────────────────────┤
│                                                      │
│  ┌──────────────┐  ┌──────────────┐  ┌───────────┐ │
│  │  LoveQ.Web   │  │ LoveQ.StarApp│  │  LoveQ    │ │
│  │  (Admin)     │  │  (MAUI)      │  │ .HostApp  │ │
│  │  Blazor      │  │  Performers  │  │  (MAUI)   │ │
│  └──────┬───────┘  └──────┬───────┘  └─────┬─────┘ │
│         │                 │                 │        │
│         └─────────────────┼─────────────────┘        │
│                           │                          │
│                  ┌────────▼────────┐                 │
│                  │   LoveQ.Api     │                 │
│                  │  (ASP.NET Core) │                 │
│                  │  Web API        │                 │
│                  └────────┬────────┘                 │
│                           │                          │
│                  ┌────────▼────────┐                 │
│                  │  LoveQ.Shared   │                 │
│                  │  (Models, DTOs) │                 │
│                  └────────┬────────┘                 │
│                           │                          │
│                  ┌────────▼────────┐                 │
│                  │  SQL Server     │                 │
│                  │  Express / DB   │                 │
│                  └─────────────────┘                 │
│                                                      │
│  ┌──────────────┐                                   │
│  │LoveQ.Display │  (SignalR real-time updates)     │
│  │App (MAUI)    │◄─────────────────────────────────┤
│  │TV Screens    │                                   │
│  └──────────────┘                                   │
└─────────────────────────────────────────────────────┘
```

### Technology Stack

**Backend:**
- ASP.NET Core 10 Web API
- Entity Framework Core 10
- SQL Server Express (LocalDB for dev)
- SignalR for real-time updates

**Frontend:**
- .NET MAUI 10 (Cross-platform apps)
- Blazor (Web admin portal)

**Authentication:**
- Google OAuth 2.0
- JWT tokens

**Storage (Phase 2):**
- Azure Blob Storage (photos)

**Deployment:**
- Azure App Service or similar
- ~$10-30/month hosting

---

## 📦 Complete Model Specifications

### BaseEntity (New - Base Class)

```csharp
public abstract class BaseEntity
{
    public int ID { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
```

**Purpose:** DRY timestamps across all entities  
**Applied to:** All models except nested value objects (SocialMedia, VenueHours, AgeRestriction)

---

### 👤 User Models

#### User (Updated)

```csharp
public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public DateTime? Birthday { get; set; }  // NEW
    public UserRole Role { get; set; } = UserRole.Standard;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginAt { get; set; }
    public List<string> Permissions { get; set; } = [];

    public bool HasPermission(string permission);
}

public enum UserRole
{
    Standard,
    Moderator,
    VenueManager,
    Admin
}
```

**Changes:**
- ✅ Inherits BaseEntity (adds CreatedAt, UpdatedAt)
- ✅ Added Birthday (optional)

---

#### Artist (Updated)

```csharp
public class Artist : BaseEntity
{
    private string _stageName = string.Empty;

    public int? UserID { get; set; }
    public User? User { get; set; }
    public int? AddedByUserID { get; set; }  // NEW - Guest workflow
    public User? AddedByUser { get; set; }    // NEW
    
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string StageName { get; set; }  // Smart property
    public string PhoneNumber { get; set; } = string.Empty;  // NEW
    
    // Guest claiming workflow
    public string InvitationEmail { get; set; } = string.Empty;
    public DateTime? InvitationSentAt { get; set; }
    public DateTime? ClaimedAt { get; set; }  // NEW
    
    public DateTime? LastPerformanceDate { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Performance metrics
    public int GuestPerformances { get; set; } = 0;
    public int StarPerformances { get; set; } = 0;
    public int TotalPerformances => GuestPerformances + StarPerformances;
    
    // Photo feature upgrade (opt-in)
    public bool HasPhotoUpgrade { get; set; } = false;  // NEW
    public int PhotoRetentionDays { get; set; } = 7;    // NEW
    
    public List<string> Pictures { get; set; } = [];
    
    public string FullName => $"{FirstName} {LastName}".Trim();
    public bool IsGuestArtist => UserID == null && AddedByUserID != null;  // NEW
    public bool HasPendingInvitation => !string.IsNullOrWhiteSpace(InvitationEmail) && InvitationSentAt != null && ClaimedAt == null;  // NEW
}
```

**Changes:**
- ✅ Inherits BaseEntity
- ✅ AddedByUserID (who created guest artist)
- ✅ PhoneNumber (for SMS invites)
- ✅ ClaimedAt (guest claim tracking)
- ✅ Photo upgrade fields
- ✅ Helper properties (IsGuestArtist, HasPendingInvitation)

**StageName Logic:**
- If set explicitly, use that
- Else: FirstName + LastName initial (e.g., "John S")

---

#### Host (Updated)

```csharp
public class Host : BaseEntity
{
    public int UserID { get; set; }
    public User? User { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    
    // Payment links (for tipping)
    public string VenmoHandle { get; set; } = string.Empty;  // NEW
    public string PayPalLink { get; set; } = string.Empty;   // NEW
    public string CashAppHandle { get; set; } = string.Empty;  // NEW
    
    // Photo feature (opt-in)
    public bool PhotoFeatureEnabled { get; set; } = false;  // NEW
    public int PhotoRetentionDays { get; set; } = 7;        // NEW
    
    public List<VenueEvent> Events { get; set; } = [];
}
```

**Changes:**
- ✅ Inherits BaseEntity
- ✅ Payment links (Venmo, PayPal, CashApp)
- ✅ Photo feature opt-in

---

### 🏢 Venue Models

#### Venue (Updated)

```csharp
public class Venue : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public VenueType Type { get; set; } = VenueType.Bar;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public double? Latitude { get; set; }   // NEW - Geolocation
    public double? Longitude { get; set; }  // NEW
    
    // Payment links (for venue-level tipping)
    public string VenmoHandle { get; set; } = string.Empty;  // NEW
    public string PayPalLink { get; set; } = string.Empty;   // NEW
    public string CashAppHandle { get; set; } = string.Empty;  // NEW
    
    public List<User> Managers { get; set; } = [];
    public SocialMedia Socials { get; set; } = new();
    public List<VenueHours> RegularHours { get; set; } = [];
    public List<VenueHours> KitchenHours { get; set; } = [];
    public List<AgeRestriction> AgeRestrictions { get; set; } = [];
}

public enum VenueType
{
    Bar, Theater, Home, Club, Restaurant, CoffeeHouse, Other
}
```

**Changes:**
- ✅ Inherits BaseEntity
- ✅ Latitude/Longitude (for "find nearest events")
- ✅ Payment links (venue-level tipping)

**Nested Value Objects (NO BaseEntity):**
- SocialMedia
- VenueHours
- AgeRestriction

---

#### VenueEvent (Updated)

```csharp
public class VenueEvent : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public EventType Type { get; set; } = EventType.Karaoke;
    
    public int VenueID { get; set; }
    public Venue? Venue { get; set; }
    public int HostID { get; set; }
    public Host? Host { get; set; }
    
    public DateTime EventDate { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public string SignupUrl { get; set; } = string.Empty;  // NEW - QR code URL
    public bool IsActive { get; set; } = true;
    
    // Tipping configuration
    public decimal SuggestedTipPerSong { get; set; } = 1.00m;  // NEW
    public decimal SuggestedTipPerEvent { get; set; } = 5.00m; // NEW
    public bool TippingEnabled { get; set; } = true;           // NEW
    public TipRecipient TipRecipient { get; set; } = TipRecipient.Host;  // NEW
    
    // Kudos configuration
    public bool KudosEnabled { get; set; } = true;  // NEW
    public bool AutoApproveKudos { get; set; } = false;  // NEW
    public int MaxKudosLength { get; set; } = 200;  // NEW
    public int KudosPerUserLimit { get; set; } = 5;  // NEW
    
    // Photo configuration
    public bool PhotosEnabled { get; set; } = false;  // NEW
    public int PhotoRetentionDays { get; set; } = 7;   // NEW
    public int MaxPhotosPerPerformance { get; set; } = 10;  // NEW
    
    public int TransitionTimeSeconds { get; set; } = 30;  // NEW - Time between acts
    
    public List<User> Managers { get; set; } = [];
    public List<Performance> Performances { get; set; } = [];
}

public enum EventType
{
    Karaoke, OpenJam, PoetrySlam, OpenMic, LiveMusic, ComedyNight, TriviaNight, Other
}

public enum TipRecipient
{
    Host,          // Default - tips go to host
    Venue,         // Tips go to venue
    HostAndVenue,  // Split (future)
    UserChoice     // Let tipper decide (future)
}
```

**Changes:**
- ✅ Inherits BaseEntity
- ✅ SignupUrl (for QR codes)
- ✅ Tipping configuration (per song, per event, enabled, recipient)
- ✅ Kudos configuration (enabled, auto-approve, limits)
- ✅ Photo configuration (enabled, retention, max)
- ✅ TransitionTimeSeconds (for time estimates)

---

### 🎤 Performance Models

#### Performance (Updated)

```csharp
public class Performance : BaseEntity
{
    public int StarID { get; set; }
    public Artist? Star { get; set; }
    public List<GuestPerformer> GuestStars { get; set; } = [];
    public PerformanceType Type { get; set; } = PerformanceType.KaraokeSong;
    
    public string Title { get; set; } = string.Empty;
    public string OriginalArtist { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    
    public int KeyModifier { get; set; } = 0;  // -6 to +6
    public int TempoModifier { get; set; } = 0;  // -20% to +20%
    public int EstimatedDurationSeconds { get; set; } = 210;  // NEW - ~3.5 min default
}

public enum PerformanceType
{
    KaraokeSong, Song, Scene
}
```

**Changes:**
- ✅ Inherits BaseEntity
- ✅ EstimatedDurationSeconds (for time estimates)

**Related (unchanged):**
- GuestPerformer (unchanged)

---

#### PerformanceQueue (Updated)

```csharp
public class PerformanceQueue : BaseEntity
{
    public int VenueEventID { get; set; }
    public VenueEvent? VenueEvent { get; set; }
    public int PerformanceID { get; set; }
    public Performance? Performance { get; set; }
    
    public int SortOrder { get; set; }
    public PerformanceStatus Status { get; set; } = PerformanceStatus.Queued;
    
    public DateTime QueuedAt { get; set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public enum PerformanceStatus
{
    Queued, Current, Completed, Skipped, Cancelled
}
```

**Changes:**
- ✅ Inherits BaseEntity

---

#### StarQueue (Updated)

```csharp
public class StarQueue : BaseEntity
{
    public int VenueEventID { get; set; }
    public VenueEvent? VenueEvent { get; set; }
    public int ArtistID { get; set; }
    public Artist? Artist { get; set; }
    
    public int SortOrder { get; set; }
    public int TimesPerformed { get; set; } = 0;
    public DateTime? LastPerformedAt { get; set; }
    public bool IsActive { get; set; } = true;
}
```

**Changes:**
- ✅ Inherits BaseEntity

---

### 📱 Display Models

#### DisplayMessage (Updated)

```csharp
public class DisplayMessage : BaseEntity
{
    public int VenueEventID { get; set; }
    public VenueEvent? VenueEvent { get; set; }
    public DisplayMessageType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public int Priority { get; set; } = 0;
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;

    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
    public bool ShouldDisplay => IsActive && !IsExpired;
}

public enum DisplayMessageType
{
    HostAlert, NextEvent, SocialMedia, Announcement, Birthday, Warning
}
```

**Changes:**
- ✅ Inherits BaseEntity

---

#### DisplaySettings (Updated)

```csharp
public class DisplaySettings : BaseEntity
{
    public int VenueEventID { get; set; }
    public VenueEvent? VenueEvent { get; set; }
    
    public int TopNotificationScrollSpeed { get; set; } = 50;
    public int QueueScrollSpeed { get; set; } = 30;
    public bool ShowNextEventInfo { get; set; } = true;
    public bool ShowSocialMedia { get; set; } = true;
    public string CustomHeader { get; set; } = string.Empty;
    public string CustomFooter { get; set; } = string.Empty;
    public int TopPerformersCount { get; set; } = 3;
    
    // QR Code settings
    public bool ShowQRCode { get; set; } = true;  // NEW
    public string QRCodePosition { get; set; } = "BottomRight";  // NEW
}
```

**Changes:**
- ✅ Inherits BaseEntity
- ✅ QR code display settings

---

### 🤝 Social Models

#### UserFriend (Existing)

```csharp
public class UserFriend : BaseEntity
{
    public int UserID { get; set; }
    public User? User { get; set; }
    public int FriendID { get; set; }
    public User? Friend { get; set; }
    
    public FriendshipStatus Status { get; set; } = FriendshipStatus.Pending;
    public bool AllowManage { get; set; } = false;  // Can manage performances
    public DateTime? ManageDuration { get; set; }    // Expiration
    public DateTime? AcceptedAt { get; set; }

    public bool CanManage => AllowManage && (!ManageDuration.HasValue || ManageDuration.Value > DateTime.UtcNow);
}

public enum FriendshipStatus
{
    Pending, Accepted, Declined, Blocked
}
```

**Changes:**
- ✅ Inherits BaseEntity

**Auto-Friend Rule:** When guest claims profile → auto-create friendship with inviter

---

#### UserFan (Existing)

```csharp
public class UserFan : BaseEntity
{
    public int UserID { get; set; }
    public User? User { get; set; }
    public int ArtistID { get; set; }
    public Artist? Artist { get; set; }
    
    public bool NotificationsEnabled { get; set; } = true;
    public bool IsActive { get; set; } = true;
}
```

**Changes:**
- ✅ Inherits BaseEntity

**Purpose:** One-way follow for notifications when favorite artists perform

---

#### ArtistInvitation (Existing)

```csharp
public class ArtistInvitation : BaseEntity
{
    public int ArtistID { get; set; }
    public Artist? Artist { get; set; }
    public int InvitedByUserID { get; set; }
    public User? InvitedByUser { get; set; }
    
    public string Email { get; set; } = string.Empty;
    public string InvitationToken { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? ViewedAt { get; set; }
    public DateTime? ClaimedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public InvitationStatus Status { get; set; } = InvitationStatus.Pending;

    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;
    public bool IsValid => Status == InvitationStatus.Pending && !IsExpired;
}

public enum InvitationStatus
{
    Pending, Viewed, Claimed, Expired, Cancelled
}
```

**Changes:**
- ✅ Inherits BaseEntity

---

#### HostUserNote (Existing)

```csharp
public class HostUserNote : BaseEntity
{
    public int HostID { get; set; }
    public Host? Host { get; set; }
    public int UserID { get; set; }
    public User? User { get; set; }
    
    public string Note { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public bool IsImportant { get; set; } = false;
}
```

**Changes:**
- ✅ Inherits BaseEntity

**Purpose:** Host keeps notes about users ("Skipped last week", "Birthday coming up")

---

### 💰 Tipping Models (NEW)

#### Tip (New)

```csharp
public class Tip : BaseEntity
{
    public int VenueEventID { get; set; }
    public VenueEvent? VenueEvent { get; set; }
    
    public int ArtistID { get; set; }
    public Artist? Artist { get; set; }
    
    public decimal SuggestedAmount { get; set; }
    public decimal? CustomAmount { get; set; }
    public decimal FinalAmount => CustomAmount ?? SuggestedAmount;
    public int SongsPerformed { get; set; }
    
    public PaymentMethod PaymentMethod { get; set; }
    public TipStatus Status { get; set; } = TipStatus.Suggested;
    
    public DateTime SuggestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PaidAt { get; set; }
    public bool HostNotified { get; set; } = false;
}

public enum PaymentMethod
{
    Venmo, PayPal, CashApp, Cash, Other
}

public enum TipStatus
{
    Suggested,  // Shown to user
    Pending,    // User clicked payment link
    Paid,       // User confirmed payment
    Declined,   // User said no thanks
    Skipped     // User left without responding
}
```

**Calculation Logic:**
```csharp
int songsPerformed = 3;
decimal tipPerSong = event.SuggestedTipPerSong * songsPerformed;  // $1 * 3 = $3
decimal tipPerEvent = event.SuggestedTipPerEvent;  // $5
decimal suggestedTip = Math.Min(tipPerSong, tipPerEvent);  // $3
```

**Workflow:**
1. Artist marks "I'm leaving"
2. Calculate suggested tip (min of per-song vs per-event)
3. Show payment links (Venmo, PayPal, CashApp)
4. User can customize amount or decline
5. If paid, notify host

---

### 💬 Kudos Models (NEW)

#### Kudos (New)

```csharp
public class Kudos : BaseEntity
{
    public int PerformanceID { get; set; }
    public Performance? Performance { get; set; }
    
    public int ToArtistID { get; set; }
    public Artist? ToArtist { get; set; }
    
    public int FromUserID { get; set; }
    public User? FromUser { get; set; }
    
    public string Message { get; set; } = string.Empty;
    public int VenueEventID { get; set; }
    public VenueEvent? VenueEvent { get; set; }
    
    public bool IsPreselected { get; set; } = false;  // From quick-select list
    
    // Smart approval system
    public KudosStatus Status { get; set; } = KudosStatus.PendingReview;
    public bool IsApprovedForFutureUse { get; set; } = false;  // Store for auto-approve
    public DateTime? ReviewedAt { get; set; }
    public int? ReviewedByHostID { get; set; }
    
    // Display
    public bool ShowOnDisplay { get; set; } = false;
    public DateTime? DisplayedAt { get; set; }
}

public enum KudosStatus
{
    AutoApproved,    // Preselected or previously approved
    PendingReview,   // Custom message, needs host review
    Approved,        // Host approved
    Denied           // Host rejected
}
```

**Approval Workflow:**
1. User sends kudos to current performer
2. If preselected → Auto-approved
3. If custom → Host reviews
   - Approve → Shows on display
   - Approve + "Save for future" → Next time auto-approves same message
   - Deny → Hidden

**Features:**
- Show sender name (not anonymous)
- Only to current performer
- Display on screen during/after performance

---

#### PreselectedKudos (New)

```csharp
public class PreselectedKudos : BaseEntity
{
    public int VenueEventID { get; set; }
    public VenueEvent? VenueEvent { get; set; }
    
    public string Message { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
```

**Default Quick Kudos:**
- "Great job! 🎤"
- "Amazing!"
- "Loved it! ❤️"
- "Encore! 👏"
- "Fire! 🔥"

**Purpose:** Quick-select options that are auto-approved

---

### 📸 Photo Models (NEW - Opt-In Feature)

#### PerformancePhoto (New)

```csharp
public class PerformancePhoto : BaseEntity
{
    public int PerformanceID { get; set; }
    public Performance? Performance { get; set; }
    
    public int PerformingArtistID { get; set; }
    public Artist? PerformingArtist { get; set; }
    
    public int TakenByUserID { get; set; }
    public User? TakenByUser { get; set; }
    
    public string ImageUrl { get; set; } = string.Empty;
    public string ThumbnailUrl { get; set; } = string.Empty;
    
    // Approval workflow
    public PhotoApprovalStatus HostApprovalStatus { get; set; } = PhotoApprovalStatus.PendingHost;
    public PhotoApprovalStatus ArtistApprovalStatus { get; set; } = PhotoApprovalStatus.NotRequired;
    public DateTime? HostApprovedAt { get; set; }
    public DateTime? ArtistApprovedAt { get; set; }
    
    // Retention management
    public DateTime ExpiresAt { get; set; }  // Default: 7 days from TakenAt
    public bool IsUpgraded { get; set; } = false;  // Extended retention
    
    public bool ShowOnDisplay { get; set; } = false;
    public DateTime TakenAt { get; set; } = DateTime.UtcNow;
}

public enum PhotoApprovalStatus
{
    PendingHost,      // Waiting for host review
    HostDenied,       // Host rejected
    CrowdReaction,    // Host approved, no artist approval needed
    PendingArtist,    // Host approved, waiting for artist
    ArtistDenied,     // Artist rejected
    FullyApproved     // Both approved (or CrowdReaction)
}
```

**Approval Workflow:**
```
Photo Taken 
  ↓
Host Reviews
  ├─→ Deny (deleted/hidden)
  ├─→ Approve as "Crowd Reaction" (public immediately)
  └─→ "Star Approve Required" (waits for artist)
       ↓
     Artist Reviews
       ├─→ Approve (now public)
       └─→ Deny (hidden from their profile)
```

**Retention:**
- Default: 7 days
- Host upgrade: 30 days
- Performer upgrade: 1 year
- Auto-delete job runs nightly

**Storage:**
- Azure Blob Storage (~$5-10/month)
- Feature is opt-in (disabled by default)

---

## 🎯 Feature Requirements

### Core Features (MVP - Phase 1)

**Host App:**
- ✅ Select/create event
- ✅ Add walk-in artists (name only, fast)
- ✅ Add performances to queue
- ✅ Reorder queue (drag & drop)
- ✅ Mark current/complete/skip
- ✅ View artist rotation (StarQueue)
- ✅ Manage both queues simultaneously

**Database:**
- ✅ LocalDB for development
- ✅ All core models
- ✅ Seed data (Cincinnati venues)

**Requirements:**
- Works offline (wifi not required initially)
- Fast artist/song entry
- Clear visual queue management

### Phase 2 Features (Beta)

**Display App:**
- ✅ Real-time queue display
- ✅ QR code for signup
- ✅ Top 3 performers highlighted
- ✅ Auto-scrolling remaining queue
- ✅ Top scrolling notifications
- ✅ Bottom host alerts
- ✅ SignalR real-time updates

**Star App (Basic):**
- ✅ Find events (location/search)
- ✅ Sign up to event
- ✅ Add performance to queue
- ✅ View queue position
- ✅ Mark "leaving" (triggers tip prompt)

**API:**
- ✅ ASP.NET Core Web API
- ✅ SQL Server Express
- ✅ Google OAuth
- ✅ Basic CRUD endpoints
- ✅ SignalR hub for real-time

### Phase 3 Features (Post-Beta)

**Social Features:**
- ✅ Kudos system
- ✅ User friends (manage performances)
- ✅ Follow artists (notifications)
- ✅ Guest claiming workflow
- ✅ Profile merge (duplicate detection)

**Tipping:**
- ✅ Suggested tips (per song vs per event)
- ✅ Payment links (Venmo, PayPal, CashApp)
- ✅ Custom amounts
- ✅ Host notifications
- ✅ Tip tracking

**Web Admin:**
- ✅ Venue management
- ✅ Event management
- ✅ User/host management
- ✅ Reports/analytics

### Phase 4 Features (Future)

**Photos (Opt-In):**
- ✅ Photo capture during performances
- ✅ Two-tier approval (host + artist)
- ✅ Display on screens
- ✅ Azure Blob Storage
- ✅ Auto-retention cleanup
- ✅ Upgrade tiers (retention extension)

**Advanced:**
- ✅ AI content moderation (kudos/photos)
- ✅ Analytics dashboard
- ✅ Video recordings
- ✅ Spotify/YouTube integration
- ✅ Multi-language support

---

## 🗺️ Implementation Roadmap

### Step 1: Database Foundation ✅ NEXT

**Create LoveQ.Shared Project:**
```
LoveQ.Shared/
  ├── Models/
  │   ├── BaseEntity.cs (NEW)
  │   ├── User.cs (MOVED + UPDATED)
  │   ├── Artist.cs (MOVED + UPDATED)
  │   ├── Venue.cs (MOVED + UPDATED)
  │   ├── Performance.cs (MOVED + UPDATED)
  │   ├── ... (all existing)
  │   ├── Tip.cs (NEW)
  │   ├── Kudos.cs (NEW)
  │   ├── PreselectedKudos.cs (NEW)
  │   └── PerformancePhoto.cs (NEW)
  ├── Data/
  │   ├── LoveQDbContext.cs (NEW)
  │   └── SeedDataService.cs (NEW)
  └── LoveQ.Shared.csproj (NEW)
```

**Tasks:**
1. Create LoveQ.Shared class library (.NET 10)
2. Create BaseEntity base class
3. Move all existing models from LoveQ/Models to LoveQ.Shared/Models
4. Update all models to inherit BaseEntity (where appropriate)
5. Add new fields to existing models
6. Create new models (Tip, Kudos, PreselectedKudos, PerformancePhoto)
7. Add project reference from LoveQ → LoveQ.Shared

**EF Core Packages:**
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.*" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.*" />
```

**DbContext Configuration:**
- Hybrid approach (conventions + minimal Fluent API)
- Global query filter (IsActive = true)
- Indexes on search fields
- Cascade behaviors (soft delete)

---

### Step 2: Create LoveQDbContext

**Entity Configurations:**
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // Global query filter - exclude inactive
    modelBuilder.Entity<Artist>().HasQueryFilter(a => a.IsActive);
    modelBuilder.Entity<Venue>().HasQueryFilter(v => v.IsActive);
    modelBuilder.Entity<VenueEvent>().HasQueryFilter(e => e.IsActive);
    // ... etc
    
    // Many-to-many relationships (auto-junction)
    modelBuilder.Entity<Venue>()
        .HasMany(v => v.Managers)
        .WithMany()
        .UsingEntity(j => j.ToTable("VenueManagers"));
    
    modelBuilder.Entity<VenueEvent>()
        .HasMany(e => e.Managers)
        .WithMany()
        .UsingEntity(j => j.ToTable("EventManagers"));
    
    // Indexes for performance
    modelBuilder.Entity<Venue>().HasIndex(v => new { v.City, v.State });
    modelBuilder.Entity<Venue>().HasIndex(v => v.Name);
    modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
    modelBuilder.Entity<Artist>().HasIndex(a => a.LastName);
    modelBuilder.Entity<VenueEvent>().HasIndex(e => e.EventDate);
    modelBuilder.Entity<PerformanceQueue>().HasIndex(p => new { p.VenueEventID, p.SortOrder });
    modelBuilder.Entity<StarQueue>().HasIndex(s => new { s.VenueEventID, s.SortOrder });
    
    // Cascade delete behaviors
    // Artist delete → Set performances to null (orphan)
    // Venue inactive → Events inactive (handled in app logic)
    // ... etc
    
    // Owned entities (stored in parent table)
    modelBuilder.Entity<Venue>().OwnsOne(v => v.Socials);
    // Note: RegularHours, KitchenHours, AgeRestrictions as separate tables
}

protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
    {
        optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=LoveQ;Trusted_Connection=true");
    }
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
```

---

### Step 3: Seed Data (JSON Approach)

**Create seed-data.json:**
```json
{
  "users": [
    {
      "email": "adventrdude@gmail.com",
      "username": "Tony",
      "role": "Admin"
    }
  ],
  "venues": [
    {
      "name": "Oakley Pub & Grill",
      "type": "Bar",
      "address": "3020 Madison Rd",
      "city": "Cincinnati",
      "state": "OH",
      "zipCode": "45209",
      "latitude": 39.1454,
      "longitude": -84.4308
    },
    {
      "name": "Molly Malone's Irish Pub",
      "type": "Bar",
      "address": "112 E 6th St",
      "city": "Cincinnati",
      "state": "OH",
      "zipCode": "45202",
      "latitude": 39.1015,
      "longitude": -84.5124
    },
    {
      "name": "The Mainstrasse Pub",
      "type": "Bar",
      "address": "639 Main St",
      "city": "Covington",
      "state": "KY",
      "zipCode": "41011",
      "latitude": 39.0839,
      "longitude": -84.5085
    },
    {
      "name": "Hofbräuhaus Newport",
      "type": "Restaurant",
      "address": "200 E 3rd St",
      "city": "Newport",
      "state": "KY",
      "zipCode": "41071",
      "latitude": 39.0914,
      "longitude": -84.4930
    },
    {
      "name": "The Vogue",
      "type": "Theater",
      "address": "6259 N College Ave",
      "city": "Indianapolis",
      "state": "IN",
      "zipCode": "46220",
      "latitude": 39.8733,
      "longitude": -86.1547
    }
  ],
  "artists": [
    {
      "firstName": "Sarah",
      "lastName": "Miller",
      "stageName": "Sarah M"
    },
    {
      "firstName": "Mike",
      "lastName": "Thompson"
    }
    // ... 20-30 more
  ],
  "events": [
    {
      "name": "Friday Night Karaoke",
      "venueName": "Oakley Pub & Grill",
      "eventDate": "2025-01-24",
      "startTime": "20:00",
      "eventType": "Karaoke"
    }
    // ... 5-10 events
  ]
}
```

**SeedDataService.cs:**
```csharp
public class SeedDataService
{
    private readonly LoveQDbContext _context;
    
    public async Task SeedFromJsonAsync(string jsonFilePath)
    {
        var json = await File.ReadAllTextAsync(jsonFilePath);
        var data = JsonSerializer.Deserialize<SeedData>(json);
        
        // Seed users (with password hashing)
        // Seed venues
        // Seed artists
        // Seed events
        // Seed sample queues
        
        await _context.SaveChangesAsync();
    }
}
```

---

### Step 4: Create LoveQ.Api Project

**ASP.NET Core Web API:**
```
LoveQ.Api/
  ├── Controllers/
  │   ├── ArtistsController.cs
  │   ├── VenuesController.cs
  │   ├── EventsController.cs
  │   ├── PerformancesController.cs
  │   ├── QueueController.cs
  │   └── AuthController.cs
  ├── Hubs/
  │   └── QueueHub.cs (SignalR)
  ├── Services/
  │   ├── IRepository<T>
  │   └── Repository<T>
  ├── appsettings.json
  └── Program.cs
```

**Authentication Setup:**
- Google OAuth 2.0
- JWT token generation
- adventrdude@gmail.com → Admin role

**SignalR Hub:**
```csharp
public class QueueHub : Hub
{
    public async Task JoinEvent(int eventId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"Event_{eventId}");
    }
    
    public async Task NotifyQueueUpdated(int eventId)
    {
        await Clients.Group($"Event_{eventId}").SendAsync("QueueUpdated");
    }
}
```

---

### Step 5: Host App (MAUI)

**Pages:**
- EventSelectionPage
- QueueManagementPage (main)
- AddArtistPage (quick)
- AddPerformancePage

**Core Features:**
- Queue drag & drop reordering
- Quick artist add (name only)
- Performance status management
- Real-time sync with API

---

### Step 6: Display App (MAUI)

**Single Page:**
- Top 3 performers (large)
- Scrolling queue
- Top scrolling messages
- Bottom host alerts
- QR code (configurable position)

**Updates:**
- SignalR primary
- Polling fallback (5 seconds)

---

### Step 7: Star App (MAUI)

**Phase 2 Features:**
- Find events (geolocation + search)
- Sign up to event
- Add to queue
- View position
- Time estimate
- Leave (tip prompt)

**Phase 3 Features:**
- Send kudos
- Take photos
- Manage friends
- Follow artists

---

## 📊 Database Indexes

**Performance-critical indexes:**

```sql
-- User lookup (login)
CREATE INDEX IX_Users_Email ON Users(Email);

-- Venue search
CREATE INDEX IX_Venues_City_State ON Venues(City, State);
CREATE INDEX IX_Venues_Name ON Venues(Name);
CREATE INDEX IX_Venues_LatLong ON Venues(Latitude, Longitude);

-- Event search
CREATE INDEX IX_VenueEvents_EventDate ON VenueEvents(EventDate);
CREATE INDEX IX_VenueEvents_VenueID ON VenueEvents(VenueID);

-- Artist search
CREATE INDEX IX_Artists_LastName ON Artists(LastName);
CREATE INDEX IX_Artists_StageName ON Artists(StageName);

-- Queue ordering (critical!)
CREATE INDEX IX_PerformanceQueue_EventID_SortOrder ON PerformanceQueue(VenueEventID, SortOrder);
CREATE INDEX IX_StarQueue_EventID_SortOrder ON StarQueue(VenueEventID, SortOrder);

-- Kudos/Tips lookup
CREATE INDEX IX_Kudos_PerformanceID ON Kudos(PerformanceID);
CREATE INDEX IX_Tips_VenueEventID ON Tips(VenueEventID);
```

---

## 🌱 Seed Data Requirements

### Cincinnati Area Venues (5-7)

**Cincinnati, OH:**
1. Oakley Pub & Grill (Bar) - 39.1454, -84.4308
2. Molly Malone's Irish Pub (Bar) - 39.1015, -84.5124
3. The Comet (Bar) - 39.1105, -84.5198
4. MOTR Pub (Bar) - 39.1105, -84.5171

**Covington, KY:**
5. The Mainstrasse Pub (Bar) - 39.0839, -84.5085

**Newport, KY:**
6. Hofbräuhaus Newport (Restaurant) - 39.0914, -84.4930

**Indianapolis, IN (distance test):**
7. The Vogue (Theater) - 39.8733, -86.1547

### Sample Data Volumes

- **Users:** 10-15 (including admin, hosts, artists)
- **Hosts:** 3-5
- **Artists:** 20-30 (mix of users and guests)
- **Venues:** 5-7 (above)
- **Events:** 5-10 (past and upcoming)
- **Performances:** 30-50 (spread across events)
- **Queue entries:** Sample queues for upcoming events

### Special Seed Data

**Admin User:**
- Email: adventrdude@gmail.com
- Role: Admin
- Username: Tony

**Sample Events:**
- Friday Night Karaoke (Oakley Pub)
- Tuesday Open Mic (Molly Malone's)
- Saturday Karaoke (Hofbräuhaus)

**Sample Preselected Kudos:**
- "Great job! 🎤"
- "Amazing!"
- "Loved it! ❤️"
- "Encore! 👏"
- "Fire! 🔥"
- "Beautiful voice! 🎵"

---

## 🔒 Data Retention & Cleanup

### Soft Delete Strategy

**When entity becomes inactive:**
```csharp
// Venue becomes inactive
venue.IsActive = false;
venue.UpdatedAt = DateTime.UtcNow;

// Cascade: All venue's events become inactive
foreach (var evt in venue.Events)
{
    evt.IsActive = false;
    evt.UpdatedAt = DateTime.UtcNow;
}
```

**Global Query Filter:**
- All queries automatically exclude `IsActive = false`
- Use `IgnoreQueryFilters()` to see inactive records

### Hard Delete Rules (6-month cleanup)

**Nightly job checks:**
```csharp
// Artists inactive > 6 months with NO active data
var inactiveArtists = await _context.Artists
    .IgnoreQueryFilters()
    .Where(a => !a.IsActive 
        && a.UpdatedAt < DateTime.UtcNow.AddMonths(-6)
        && !a.Performances.Any(p => p.Performance.VenueEvent.IsActive))
    .ToListAsync();

// Hard delete
_context.Artists.RemoveRange(inactiveArtists);
```

**Never delete if:**
- Artist has performances at active events
- Event has active performers
- User is linked to active artist/host

---

## 🎨 UI/UX Notes

### Queue Management (Host App)

**Layout:**
```
┌─────────────────────────────────────────┐
│ [Event: Friday Karaoke @ Oakley Pub]    │
├─────────────────────────────────────────┤
│ STAR QUEUE          PERFORMANCE QUEUE   │
│ ┌─────────────┐     ┌─────────────────┐│
│ │ 1. Sarah M  │     │ ▶ John S        ││
│ │ 2. Mike T   │     │   "Wonderwall"  ││
│ │ 3. Lisa P   │     ├─────────────────┤│
│ │ [+ Add]     │     │ 2. Sarah M      ││
│ └─────────────┘     │   "Rolling..."  ││
│                     │ 3. Mike T       ││
│                     │   [Not picked]  ││
│                     │ [+ Add]         ││
│                     └─────────────────┘│
└─────────────────────────────────────────┘
```

**Quick Actions:**
- Tap artist → Add to queue
- Long press → Edit/Remove
- Drag to reorder
- Swipe → Skip/Complete

---

### Display Screen Layout

```
┌───────────────────────────────────────────────┐
│ [SCROLLING] Next Show: Sat 8pm | Follow @... │
├───────────────────────────────────────────────┤
│                                               │
│  🎤 UP NEXT:                                  │
│   1. ▶ John S - "Wonderwall"                  │
│   2. Sarah M - "Rolling in the Deep"          │
│   3. Mike T - TBD                             │
│                                               │
├───────────────────────────────────────────────┤
│  [AUTO-SCROLLING QUEUE]                       │
│   4. Lisa P                                   │
│   5. Tom W                                    │
│   6. Amy L                                    │
│   ... (continues scrolling)                   │
│                                               │
│                                 ┌───────────┐ │
│                                 │  QR CODE  │ │
│                                 │   Scan    │ │
│                                 │  to Join  │ │
│                                 └───────────┘ │
├───────────────────────────────────────────────┤
│ 💬 "Great job! 🎤" - Sarah M                  │
├───────────────────────────────────────────────┤
│ 🔔 Mike J, please come see the host           │
└───────────────────────────────────────────────┘
```

---

## 📱 Star App - Tipping Flow

**When user marks "Leaving":**
```
┌─────────────────────────────────┐
│  Thanks for singing tonight!    │
│                                 │
│  You performed 3 songs          │
│  Suggested tip: $3.00           │
│                                 │
│  ┌───────────────────────────┐ │
│  │ 💰 Tip Host Bob           │ │
│  │                           │ │
│  │ [Venmo @BobTheHost]       │ │
│  │ [PayPal.me/BobTheHost]    │ │
│  │ [CashApp $BobTheHost]     │ │
│  │                           │ │
│  │ Custom: [$____]           │ │
│  │                           │ │
│  │ [Send Tip] [No Thanks]    │ │
│  └───────────────────────────┘ │
└─────────────────────────────────┘
```

**After clicking payment link:**
- Opens Venmo/PayPal/CashApp with amount pre-filled
- User completes payment externally
- Returns to app → "Mark as paid" button
- Host receives notification

---

## 🚀 Next Steps (IMMEDIATE)

### Step 1: Checkpoint Current State ✅
- **Create this PLANNING-SUMMARY.md** ✅
- Git commit: `git commit -m "Planning complete - pre-refactor checkpoint"`
- Git tag: `git tag v0.1-planning-complete`

### Step 2: Create LoveQ.Shared Project
```powershell
# In solution directory
dotnet new classlib -n LoveQ.Shared -f net10.0
dotnet sln add LoveQ.Shared/LoveQ.Shared.csproj
```

### Step 3: Create BaseEntity
```csharp
// LoveQ.Shared/Models/BaseEntity.cs
namespace LoveQ.Shared.Models;

public abstract class BaseEntity
{
    public int ID { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
```

### Step 4: Move & Update Models
- Move all .cs files from `LoveQ/Models` to `LoveQ.Shared/Models`
- Update namespaces to `LoveQ.Shared.Models`
- Update existing models to inherit BaseEntity
- Add new properties to existing models
- Create new models (Tip, Kudos, etc.)

### Step 5: Add Project Reference
```powershell
# LoveQ MAUI project references LoveQ.Shared
dotnet add LoveQ/LoveQ.csproj reference LoveQ.Shared/LoveQ.Shared.csproj
```

### Step 6: Create DbContext
- Add EF Core packages to LoveQ.Shared
- Create LoveQDbContext.cs
- Configure relationships, indexes, filters

### Step 7: Create Initial Migration
```powershell
dotnet ef migrations add InitialCreate --project LoveQ.Shared --startup-project LoveQ
dotnet ef database update --project LoveQ.Shared --startup-project LoveQ
```

---

## 📝 Notes & Considerations

### Challenges & Solutions

**Challenge:** Moving 15+ model files without breaking references  
**Solution:** Do all in one commit, fix namespaces systematically

**Challenge:** Complex many-to-many relationships  
**Solution:** Let EF auto-create junction tables initially, explicit models later if needed

**Challenge:** Real-time updates for Display App  
**Solution:** SignalR primary, polling fallback (5s)

**Challenge:** Photo moderation at scale  
**Solution:** Start manual (host approval), add AI later

**Challenge:** Solo dev managing 4 apps  
**Solution:** Phase properly, MVP first, iterate based on real usage

### Risk Mitigation

**Risk:** Scope creep (too many features)  
**Mitigation:** Strict MVP definition, phases clearly defined

**Risk:** Database design mistakes  
**Mitigation:** This planning doc, EF migrations allow evolution

**Risk:** Performance at scale (hundreds of users)  
**Mitigation:** Indexes planned, can optimize later

**Risk:** Photo storage costs  
**Mitigation:** Opt-in feature, auto-cleanup, upgrade tiers

### Future Considerations

**Multi-tenant support:**
- Currently single instance
- Could add TenantID later for SaaS model

**Internationalization:**
- English-first
- Strings extractable for future translation

**Mobile vs Web:**
- MAUI covers mobile + desktop
- Web admin for complex management
- Could add PWA later

**Analytics:**
- Track key metrics from day 1
- Can add analytics dashboard later

---

## ✅ Checklist Before Building

- [x] All architectural decisions made
- [x] All models specified
- [x] Database strategy defined
- [x] Seed data requirements clear
- [x] Implementation roadmap created
- [x] Git checkpoint ready
- [x] Create LoveQ.Shared project
- [x] Move and update models
- [x] Create DbContext
- [x] Generate migration
- [x] Seed database
- [x] Test build

---

## 📞 Contact & Admin

**Admin User:**
- Email: adventrdude@gmail.com
- Role: Admin (auto-assigned on login)
- First user to create venues, events, become host

**Support:**
- GitHub repo: [TBD]
- Documentation: [This file]

---

**Document Version:** 1.0  
**Last Updated:** January 2025  
**Status:** Ready for implementation  
**Next Action:** Create LoveQ.Shared project

---

## Appendix: Decision Log

All 15+ decisions made during planning session captured above.  
See "Architecture Decisions" section for full details.

**Key Philosophy:**
- Start simple, iterate based on real usage
- Build for solo dev sustainability
- Feature flags for optional complexity
- Progressive enhancement (works offline → real-time → advanced)

---

**END OF PLANNING DOCUMENT**

Ready to build! 🚀
