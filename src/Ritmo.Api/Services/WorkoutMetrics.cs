using Ritmo.Domain.Models;

namespace Ritmo.Api.Services;

public static class WorkoutMetrics
{
    public static int TotalSets(IEnumerable<WorkoutSet> sets) => sets.Count();

    public static int CompletedSets(IEnumerable<WorkoutSet> sets) =>
        sets.Count(x => x.Status == WorkoutSetStatus.Completed);

    public static long TotalReps(IEnumerable<WorkoutSet> sets) =>
        sets.Where(x => x.Status == WorkoutSetStatus.Completed).Sum(x => (long)(x.Reps ?? 0));

    public static decimal TotalVolume(IEnumerable<WorkoutSet> sets) =>
        sets.Where(x => x.Status == WorkoutSetStatus.Completed)
            .Sum(x => (decimal)(x.Reps ?? 0) * (x.Load ?? 0));

    public static decimal TotalVolume(IEnumerable<WorkoutSet> sets, WeightUnit unit)
    {
        var canonical = sets.Where(x => x.Status == WorkoutSetStatus.Completed)
            .Sum(x => (decimal)(x.Reps ?? 0) * (x.Load ?? 0));
        return UnitConverter.FromCanonicalVolume(canonical, unit);
    }

    public static decimal? BestLoad(IEnumerable<WorkoutSet> sets)
    {
        var value = sets.Where(x => x.Status == WorkoutSetStatus.Completed && x.Load.HasValue)
            .Select(x => x.Load!.Value)
            .DefaultIfEmpty()
            .Max();
        return value > 0 ? value : null;
    }

    public static int? BestReps(IEnumerable<WorkoutSet> sets)
    {
        var value = sets.Where(x => x.Status == WorkoutSetStatus.Completed && x.Reps.HasValue)
            .Select(x => x.Reps!.Value)
            .DefaultIfEmpty()
            .Max();
        return value > 0 ? value : null;
    }

    public static DateTime WeekStart(DateTime value)
    {
        var date = value.Date;
        var offset = ((int)date.DayOfWeek + 6) % 7;
        return date.AddDays(-offset);
    }

    public static DateTime WeekStartLocal(DateTime utcStartedAt) => WeekStart(AppTime.LocalDate(utcStartedAt));
}
