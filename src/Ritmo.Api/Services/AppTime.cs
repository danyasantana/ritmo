namespace Ritmo.Api.Services;

public static class AppTime
{
    private static readonly TimeZoneInfo Zone = ResolveZone();

    private static TimeZoneInfo ResolveZone()
    {
        foreach (var id in new[] { "America/Sao_Paulo", "E. South America Standard Time" })
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
            }
            catch (InvalidTimeZoneException)
            {
            }
        }

        return TimeZoneInfo.Utc;
    }

    public static DateTime ToLocal(DateTime utc)
    {
        var value = utc.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(utc, DateTimeKind.Utc) : utc.ToUniversalTime();
        return TimeZoneInfo.ConvertTimeFromUtc(value, Zone);
    }

    public static DateTime LocalDate(DateTime utc) => ToLocal(utc).Date;

    public static DateTime LocalToday() => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone).Date;
}
