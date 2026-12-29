using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ritmo.Api.Contracts;
using Ritmo.Api.Extensions;
using Ritmo.Api.Services;
using Ritmo.Domain.Models;
using Ritmo.Infrastructure.Data;

namespace Ritmo.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/progress")]
public class ProgressController : ControllerBase
{
    private readonly RitmoDbContext _db;

    public ProgressController(RitmoDbContext db)
    {
        _db = db;
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ProgressSummaryDto>> Summary()
    {
        var sessions = await LoadCompletedSessions();
        var unit = await GetUserUnit();
        var today = AppTime.LocalToday();
        var currentMonday = WorkoutMetrics.WeekStart(today);

        var weeklyKeys = Enumerable.Range(0, 8)
            .Select(i => currentMonday.AddDays(-7 * (7 - i)))
            .ToList();
        var weekly = weeklyKeys.Select(key => new FrequencyPeriodDto(
            key.ToString("yyyy-MM-dd"),
            key.ToString("dd/MM"),
            sessions.Count(x => WorkoutMetrics.WeekStartLocal(x.StartedAt) == key))).ToList();

        var monthlyKeys = Enumerable.Range(0, 6)
            .Select(i => new DateTime(today.Year, today.Month, 1).AddMonths(i - 5))
            .ToList();
        var monthly = monthlyKeys.Select(key => new FrequencyPeriodDto(
            key.ToString("yyyy-MM"),
            key.ToString("MMM/yy", new CultureInfo("pt-BR")),
            sessions.Count(x =>
            {
                var local = AppTime.ToLocal(x.StartedAt);
                return local.Year == key.Year && local.Month == key.Month;
            }))).ToList();

        var currentSince = today.AddDays(-28);
        var previousSince = today.AddDays(-56);
        var current = sessions.Where(x => AppTime.LocalDate(x.StartedAt) >= currentSince).ToList();
        var previous = sessions.Where(x => AppTime.LocalDate(x.StartedAt) >= previousSince && AppTime.LocalDate(x.StartedAt) < currentSince).ToList();

        var allSets = sessions.SelectMany(x => x.Exercises.SelectMany(e => e.Sets)).ToList();
        var durations = sessions.Where(x => x.DurationSeconds.HasValue).Select(x => x.DurationSeconds!.Value).ToList();

        var exerciseRows = sessions
            .SelectMany(x => x.Exercises.Select(e => new { Session = x, Exercise = e }))
            .ToList();
        var exercises = exerciseRows
            .GroupBy(x => x.Exercise.ExerciseId ?? Guid.Empty)
            .Select(group =>
            {
                var sets = group.SelectMany(x => x.Exercise.Sets).ToList();
                var name = group.OrderByDescending(x => x.Session.StartedAt)
                    .First().Exercise.ExerciseNameSnapshot;
                return new ExerciseProgressDto(
                    group.Key == Guid.Empty ? null : group.Key,
                    name,
                    group.Select(x => x.Session.Id).Distinct().Count(),
                    WorkoutMetrics.TotalSets(sets),
                    WorkoutMetrics.CompletedSets(sets),
                    WorkoutMetrics.TotalReps(sets),
                    WorkoutMetrics.TotalVolume(sets, unit),
                    UnitConverter.FromCanonicalKg(WorkoutMetrics.BestLoad(sets), unit),
                    WorkoutMetrics.BestReps(sets),
                    group.Max(x => x.Session.StartedAt));
            })
            .OrderByDescending(x => x.TotalVolume)
            .ThenBy(x => x.ExerciseName)
            .ToList();

        return Ok(new ProgressSummaryDto(
            sessions.Count,
            WorkoutMetrics.TotalSets(allSets),
            WorkoutMetrics.CompletedSets(allSets),
            WorkoutMetrics.TotalReps(allSets),
            WorkoutMetrics.TotalVolume(allSets, unit),
            sessions.Count(x => WorkoutMetrics.WeekStartLocal(x.StartedAt) == currentMonday),
            sessions.Count(x => { var local = AppTime.ToLocal(x.StartedAt); return local.Year == today.Year && local.Month == today.Month; }),
            durations.Count == 0 ? null : (int)Math.Round(durations.Average()),
            weekly,
            monthly,
            exercises,
            new ProgressComparisonDto(
                current.Count,
                previous.Count,
                Volume(current, unit),
                Volume(previous, unit),
                Sets(current),
                Sets(previous))));
    }

    [HttpGet("exercises/{exerciseId:guid}")]
    public async Task<ActionResult<ExerciseHistoryDto>> Exercise(Guid exerciseId)
    {
        var userId = User.GetUserId();
        var exercise = await _db.Exercises
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == exerciseId && (x.Source == ExerciseSource.Global || x.OwnerUserId == userId));
        if (exercise is null) return NotFound();

        var sessions = await LoadCompletedSessions();
        var unit = await GetUserUnit();
        var entries = sessions
            .SelectMany(x => x.Exercises
                .Where(e => e.ExerciseId == exerciseId)
                .Select(e => new { Session = x, Exercise = e }))
            .OrderBy(x => x.Session.StartedAt)
            .ToList();

        var sets = entries.SelectMany(x => x.Exercise.Sets).ToList();
        var name = entries.OrderByDescending(x => x.Session.StartedAt).FirstOrDefault()?.Exercise.ExerciseNameSnapshot
            ?? exercise.Name;

        var points = entries.Select(x =>
        {
            var itemSets = x.Exercise.Sets;
            return new ExerciseHistoryPointDto(
                x.Session.Id,
                x.Session.StartedAt,
                x.Session.WorkoutPlanNameSnapshot,
                WorkoutMetrics.CompletedSets(itemSets),
                WorkoutMetrics.TotalReps(itemSets),
                WorkoutMetrics.TotalVolume(itemSets, unit),
                UnitConverter.FromCanonicalKg(WorkoutMetrics.BestLoad(itemSets), unit),
                WorkoutMetrics.BestReps(itemSets));
        }).ToList();

        return Ok(new ExerciseHistoryDto(
            exerciseId,
            name,
            entries.Count,
            WorkoutMetrics.TotalSets(sets),
            WorkoutMetrics.CompletedSets(sets),
            WorkoutMetrics.TotalReps(sets),
            WorkoutMetrics.TotalVolume(sets, unit),
            UnitConverter.FromCanonicalKg(WorkoutMetrics.BestLoad(sets), unit),
            WorkoutMetrics.BestReps(sets),
            points));
    }

    private async Task<WeightUnit> GetUserUnit()
    {
        var unit = await _db.UserProfiles.AsNoTracking()
            .Where(x => x.UserId == User.GetUserId())
            .Select(x => x.WeightUnit)
            .FirstOrDefaultAsync();
        return unit;
    }

    private async Task<List<WorkoutSession>> LoadCompletedSessions()
    {
        var userId = User.GetUserId();
        return await _db.WorkoutSessions
            .AsNoTracking()
            .Include(x => x.Exercises)
            .ThenInclude(x => x.Sets)
            .Where(x => x.UserId == userId && x.Status == WorkoutSessionStatus.Completed)
            .ToListAsync();
    }

    private static decimal Volume(IEnumerable<WorkoutSession> sessions, WeightUnit unit) =>
        sessions.Sum(x => WorkoutMetrics.TotalVolume(x.Exercises.SelectMany(e => e.Sets), unit));

    private static int Sets(IEnumerable<WorkoutSession> sessions) =>
        sessions.Sum(x => WorkoutMetrics.TotalSets(x.Exercises.SelectMany(e => e.Sets)));
}
