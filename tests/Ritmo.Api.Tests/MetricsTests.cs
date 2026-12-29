using Ritmo.Api.Services;

namespace Ritmo.Api.Tests;

public class MetricsTests
{
    [Fact]
    public void WeekStartLocal_UsesSaoPauloDateBoundary()
    {
        var utc = new DateTime(2026, 12, 28, 2, 0, 0, DateTimeKind.Utc); // 2026-12-27 23:00 em Sao Paulo
        var weekStart = WorkoutMetrics.WeekStartLocal(utc);

        Assert.Equal(new DateTime(2026, 12, 21), weekStart);
    }

    [Fact]
    public void LocalDate_ConvertsUtcToSaoPaulo()
    {
        var utc = new DateTime(2026, 12, 28, 2, 30, 0, DateTimeKind.Utc);
        var localDate = AppTime.LocalDate(utc);

        Assert.Equal(new DateTime(2026, 12, 27), localDate);
    }
}
