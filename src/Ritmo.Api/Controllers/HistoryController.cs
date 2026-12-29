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
[Route("api/history")]
public class HistoryController : ControllerBase
{
    private readonly RitmoDbContext _db;

    public HistoryController(RitmoDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<HistorySessionDto>>> List(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] Guid? workoutPlanId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            return BadRequest(new { message = "O período informado é inválido." });
        }

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var userId = User.GetUserId();
        var query = _db.WorkoutSessions
            .AsNoTracking()
            .Where(x => x.UserId == userId && x.Status != WorkoutSessionStatus.InProgress && x.Status != WorkoutSessionStatus.Paused);

        if (from.HasValue)
        {
            var fromUtc = from.Value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(from.Value, DateTimeKind.Utc)
                : from.Value.ToUniversalTime();
            query = query.Where(x => x.StartedAt >= fromUtc);
        }

        if (to.HasValue)
        {
            var toUtc = to.Value.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(to.Value, DateTimeKind.Utc)
                : to.Value.ToUniversalTime();
            query = query.Where(x => x.StartedAt <= toUtc);
        }
        if (workoutPlanId.HasValue) query = query.Where(x => x.WorkoutPlanId == workoutPlanId.Value);

        var totalCount = await query.CountAsync();
        var sessions = await query
            .Include(x => x.Exercises)
            .ThenInclude(x => x.Sets)
            .OrderByDescending(x => x.StartedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var unit = await GetUserUnit();
        var items = sessions.Select(x => ToDto(x, unit)).ToList();
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);
        return Ok(new PagedResult<HistorySessionDto>(items, page, pageSize, totalCount, totalPages));
    }

    private async Task<WeightUnit> GetUserUnit()
    {
        var unit = await _db.UserProfiles.AsNoTracking()
            .Where(x => x.UserId == User.GetUserId())
            .Select(x => x.WeightUnit)
            .FirstOrDefaultAsync();
        return unit;
    }

    private static HistorySessionDto ToDto(WorkoutSession session, WeightUnit unit)
    {
        var sets = session.Exercises.SelectMany(x => x.Sets).ToList();
        return new HistorySessionDto(
            session.Id,
            session.WorkoutPlanId,
            session.WorkoutPlanNameSnapshot,
            session.Status.ToString(),
            session.StartedAt,
            session.FinishedAt,
            session.DurationSeconds,
            session.Exercises.Count,
            WorkoutMetrics.CompletedSets(sets),
            WorkoutMetrics.TotalSets(sets),
            WorkoutMetrics.TotalVolume(sets, unit),
            session.SessionNotes);
    }
}
