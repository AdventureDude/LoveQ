namespace LoveQ.Shared.Models;

public class Venue : BaseEntity
{
	public string Name { get; set; } = string.Empty;
	public VenueType Type { get; set; } = VenueType.Bar;
	public string Address { get; set; } = string.Empty;
	public string City { get; set; } = string.Empty;
	public string State { get; set; } = string.Empty;
	public string ZipCode { get; set; } = string.Empty;
	public string PhoneNumber { get; set; } = string.Empty;
	public bool HasFood { get; set; } = false;
	public double? Latitude { get; set; }
	public double? Longitude { get; set; }
	
	public string VenmoHandle { get; set; } = string.Empty;
	public string PayPalLink { get; set; } = string.Empty;
	public string CashAppHandle { get; set; } = string.Empty;
	
	public List<User> Managers { get; set; } = [];
	public SocialMedia Socials { get; set; } = new();
	public List<VenueHours> RegularHours { get; set; } = [];
	public List<VenueHours> KitchenHours { get; set; } = [];
	public List<AgeRestriction> AgeRestrictions { get; set; } = [];

	public override string ToString() => Name;
}

public class SocialMedia
{
	public string Facebook { get; set; } = string.Empty;
	public string Instagram { get; set; } = string.Empty;
	public string Twitter { get; set; } = string.Empty;
	public string Website { get; set; } = string.Empty;
	public string TikTok { get; set; } = string.Empty;
}

public class VenueHours
{
	public DayOfWeek DayOfWeek { get; set; }
	public TimeOnly OpenTime { get; set; }
	public TimeOnly CloseTime { get; set; }
	public bool IsClosed { get; set; } = false;

	public override string ToString() => IsClosed ? $"{DayOfWeek}: Closed" : $"{DayOfWeek}: {OpenTime:hh:mm tt} - {CloseTime:hh:mm tt}";
}

public class AgeRestriction
{
	public TimeOnly StartTime { get; set; }
	public TimeOnly? EndTime { get; set; }
	public int MinimumAge { get; set; } = 21;
	public DayOfWeek? DayOfWeek { get; set; }

	public override string ToString()
	{
		var timeRange = EndTime.HasValue ? $"{StartTime:hh:mm tt} - {EndTime:hh:mm tt}" : $"After {StartTime:hh:mm tt}";
		var day = DayOfWeek.HasValue ? $"{DayOfWeek} " : "";
		return $"{day}{timeRange}: {MinimumAge}+";
	}
}

public enum VenueType
{
	Bar,
	Theater,
	Home,
	Club,
	Restaurant,
	CoffeeHouse,
	Other
}
