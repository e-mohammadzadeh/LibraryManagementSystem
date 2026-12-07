namespace LibraryManagementSystem.Infrastructure.Common;

public class AppClock
{
	private static TimeZoneInfo _zone = TimeZoneInfo.Utc;


	public static TimeZoneInfo Zone
	{
		get => _zone;
		set => _zone = value ?? throw new ArgumentNullException(nameof(value));
	}


	public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _zone);

	public static DateOnly Today => DateOnly.FromDateTime(Now);

	public static TimeOnly TimeOfDay => TimeOnly.FromDateTime(Now);
}