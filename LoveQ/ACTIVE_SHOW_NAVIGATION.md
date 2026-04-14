# Active Show Navigation Feature

## Overview
When a user logs in and they are hosting a show that is currently active or will start within the next 2 hours, the app will automatically navigate to that show's detail page instead of the venues list.

## How It Works

### Services
1. **ICurrentUserService** - Tracks the currently logged-in user
2. **IShowNavigationService** - Checks for active shows and handles navigation

### Flow
1. App starts at the **Login Page**
2. User enters their username (password validation not implemented yet)
3. After successful authentication:
   - The system queries for active shows hosted by that user
   - Active shows are defined as:
     - Shows happening today that have already started (and haven't ended)
     - Shows happening today that will start within the next 2 hours
   - If an active show is found → Navigate to **Show Detail Page**
   - If no active show → Navigate to **Venues List Page**
4. User can logout via the flyout menu button

## Login Page

The login page (`LoginPage.xaml`) provides:
- Username and password entry fields
- Login button that authenticates and checks for active shows
- Error message display
- Register button (placeholder for future implementation)
- Dev note indicating password is not yet validated

## Testing

### Quick Test Instructions
1. Run the app - it will start at the login page
2. **First time**: Enter username "Tony" (password is optional)
3. **Next time**: Your credentials will be automatically filled in from the Remember Me feature
4. Click Login
5. Since today's seed data includes an event for "Tony's Karaoke" starting in 1 hour, you'll be taken directly to the **Show Detail Page**
6. If the event isn't within the 2-hour window yet, you'll see the **Venues List** instead

### Seed Data
The seed data now includes a special event that always runs today, 1 hour from when the data is seeded:
- Event: "Tonight's Karaoke Show"
- Host: Tony's Karaoke
- Venue: Oakley Pub & Grill
- Start Time: Current time + 1 hour

This ensures you can always test the active show navigation feature!

## Integration with Login

### Option 1: Using IShowNavigationService (Recommended)
To integrate this with your login flow, call `SetCurrentUser` on the `ICurrentUserService` after successful authentication:

```csharp
// In your login page model or service
public class LoginPageModel
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IShowNavigationService _showNavigationService;

    public async Task LoginAsync(string username, string password)
    {
        // Your authentication logic here
        var userId = await AuthenticateUserAsync(username, password);

        if (userId > 0)
        {
            // Set the current user
            _currentUserService.SetCurrentUser(userId);

            // Check for active shows and navigate if found
            await _showNavigationService.NavigateToActiveShowIfExistsAsync(userId);

            // If no active show, navigation remains at default location
        }
    }
}
```

### Option 2: Using AppShell Method
Alternatively, you can call the public method on AppShell after login:

```csharp
// After successful login
_currentUserService.SetCurrentUser(userId);

// Trigger the check via AppShell
if (Shell.Current is AppShell appShell)
{
    await appShell.CheckForActiveShowAsync();
}
```

## Testing

To test this feature during development, you can temporarily set a test user in `AppShell.xaml.cs`:

```csharp
private async Task CheckAndNavigateToActiveShowAsync()
{
    // Uncomment this line and set to a valid host user ID for testing
    // _currentUserService.SetCurrentUser(1); 
    
    if (_currentUserService.IsLoggedIn && _currentUserService.CurrentUserId.HasValue)
    {
        await _showNavigationService.NavigateToActiveShowIfExistsAsync(_currentUserService.CurrentUserId.Value);
    }
}
```

## Database Requirements

Make sure your database has:
- A User with an associated Host record
- A VenueEvent with:
  - `HostID` matching the Host's ID
  - `EventDate` set to today
  - `StartTime` either in the past (show is active) or within 2 hours from now
  - `IsActive` set to true

### Example SQL to Create Test Data
```sql
-- Assuming you have a user with ID = 1
INSERT INTO Hosts (UserID, DisplayName, IsActive, CreatedAt, UpdatedAt)
VALUES (1, 'Test Host', 1, GETDATE(), GETDATE());

-- Get the Host ID
DECLARE @HostID INT = SCOPE_IDENTITY();

-- Create a venue (if needed)
INSERT INTO Venues (Name, City, State, IsActive, CreatedAt, UpdatedAt)
VALUES ('Test Venue', 'Test City', 'CA', 1, GETDATE(), GETDATE());

DECLARE @VenueID INT = SCOPE_IDENTITY();

-- Create an active event starting in 1 hour
INSERT INTO VenueEvents (Name, Type, VenueID, HostID, EventDate, StartTime, IsActive, CreatedAt, UpdatedAt)
VALUES ('Tonight''s Karaoke', 0, @VenueID, @HostID, CAST(GETDATE() AS DATE), 
        CAST(DATEADD(HOUR, 1, GETDATE()) AS TIME), 1, GETDATE(), GETDATE());
```

## Notes
- The feature is designed to be non-intrusive - if there's an error checking for shows, it logs the error but doesn't interrupt the user experience
- The navigation uses the Shell's routing system with the route "showdetail"
- The show detail page displays basic event information and can be extended with performance queue management, tipping features, etc.
