using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LoveQ.Shared.Data;
using LoveQ.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace LoveQ.PageModels;

public partial class AddVenuePageModel : ObservableObject, IQueryAttributable
{
    private readonly IDbContextFactory<LoveQDbContext> _dbFactory;
    private int _venueId;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanSave))]
    private string name = string.Empty;

    [ObservableProperty]
    private VenueType type = VenueType.Bar;

    [ObservableProperty]
    private string address = string.Empty;

    [ObservableProperty]
    private string city = string.Empty;

    [ObservableProperty]
    private string state = string.Empty;

    [ObservableProperty]
    private string zipCode = string.Empty;

    [ObservableProperty]
    private string phoneNumber = string.Empty;

    [ObservableProperty]
    private bool hasFood;

    [ObservableProperty] private string facebook    = string.Empty;
    [ObservableProperty] private string instagram   = string.Empty;
    [ObservableProperty] private string twitter     = string.Empty;
    [ObservableProperty] private string website     = string.Empty;
    [ObservableProperty] private string tikTok      = string.Empty;

    [ObservableProperty]
    private bool isSaving;

    public bool CanSave => !string.IsNullOrWhiteSpace(Name);
    public bool IsEditing => _venueId > 0;
    public string PageTitle => IsEditing ? "Edit Venue" : "Add Venue";
    public string SaveLabel => IsEditing ? "Save Changes" : "Save Venue";

    public IReadOnlyList<VenueType> VenueTypes { get; } = Enum.GetValues<VenueType>();

    partial void OnNameChanged(string value) => SaveCommand.NotifyCanExecuteChanged();

    partial void OnPhoneNumberChanged(string value)
    {
        var digits = new string(value.Where(char.IsDigit).ToArray());
        if (digits.Length > 10) digits = digits[..10];
        string formatted = digits.Length switch
        {
            10     => $"({digits[..3]}) {digits[3..6]}-{digits[6..]}",
            >= 7   => $"({digits[..3]}) {digits[3..6]}-{digits[6..]}",
            >= 4   => $"({digits[..3]}) {digits[3..]}",
            >= 1   => $"({digits}",
            _      => string.Empty
        };
        if (formatted != value) PhoneNumber = formatted;
    }

    partial void OnZipCodeChanged(string value)
    {
        var digits = new string(value.Where(char.IsDigit).ToArray());
        if (digits.Length > 9) digits = digits[..9];
        string formatted = digits.Length > 5 ? $"{digits[..5]}-{digits[5..]}" : digits;
        if (formatted != value) ZipCode = formatted;
    }

    public AddVenuePageModel(IDbContextFactory<LoveQDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("venueId", out var id))
        {
            _venueId = Convert.ToInt32(id);
            OnPropertyChanged(nameof(IsEditing));
            OnPropertyChanged(nameof(PageTitle));
            OnPropertyChanged(nameof(SaveLabel));
            LoadVenueCommand.Execute(null);
        }
    }

    [RelayCommand]
    private async Task LoadVenueAsync()
    {
        if (_venueId <= 0) return;
        try
        {
            IsSaving = true;
            await using var db = await _dbFactory.CreateDbContextAsync();
            var venue = await db.Venues.FindAsync(_venueId);
            if (venue is null) return;

            Name        = venue.Name;
            Type        = venue.Type;
            Address     = venue.Address;
            City        = venue.City;
            State       = venue.State;
            ZipCode     = venue.ZipCode;
            PhoneNumber = venue.PhoneNumber;
            HasFood     = venue.HasFood;
            Facebook    = venue.Socials.Facebook;
            Instagram   = venue.Socials.Instagram;
            Twitter     = venue.Socials.Twitter;
            Website     = venue.Socials.Website;
            TikTok      = venue.Socials.TikTok;
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Failed to load venue: {ex.Message}", "OK");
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
                var venue = await db.Venues.FindAsync(_venueId);
                if (venue is null)
                {
                    await Shell.Current.DisplayAlertAsync("Error", "Venue not found.", "OK");
                    return;
                }
                venue.Name             = Name.Trim();
                venue.Type             = Type;
                venue.Address          = Address.Trim();
                venue.City             = City.Trim();
                venue.State            = State.Trim();
                venue.ZipCode          = ZipCode.Trim();
                venue.PhoneNumber      = PhoneNumber.Trim();
                venue.HasFood          = HasFood;
                venue.Socials.Facebook  = Facebook.Trim();
                venue.Socials.Instagram = Instagram.Trim();
                venue.Socials.Twitter   = Twitter.Trim();
                venue.Socials.Website   = Website.Trim();
                venue.Socials.TikTok    = TikTok.Trim();
                venue.UpdatedAt        = DateTime.UtcNow;
            }
            else
            {
                db.Venues.Add(new Venue
                {
                    Name        = Name.Trim(),
                    Type        = Type,
                    Address     = Address.Trim(),
                    City        = City.Trim(),
                    State       = State.Trim(),
                    ZipCode     = ZipCode.Trim(),
                    PhoneNumber = PhoneNumber.Trim(),
                    HasFood     = HasFood,
                    Socials     = new SocialMedia
                    {
                        Facebook  = Facebook.Trim(),
                        Instagram = Instagram.Trim(),
                        Twitter   = Twitter.Trim(),
                        Website   = Website.Trim(),
                        TikTok    = TikTok.Trim()
                    },
                    CreatedAt   = DateTime.UtcNow,
                    UpdatedAt   = DateTime.UtcNow
                });
            }

            await db.SaveChangesAsync();
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync("Error", $"Failed to save venue: {ex.Message}", "OK");
        }
        finally
        {
            IsSaving = false;
        }
    }

    [RelayCommand]
    private async Task CancelAsync() => await Shell.Current.GoToAsync("..");
}
