using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ritmo.Api.Contracts;
using Ritmo.Api.Extensions;
using Ritmo.Domain.Models;
using Ritmo.Infrastructure.Data;

namespace Ritmo.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/schedule")]
public class ScheduleController : ControllerBase
{
    private readonly RitmoDbContext _db;

    public ScheduleController(RitmoDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<ScheduleEntryDto>>> Get()
    {
        var userId = User.GetUserId();
        var plans = await _db.WorkoutPlans.AsNoTracking().Where(x => x.UserId == userId).ToDictionaryAsync(x => x.Id, x => x.Name);
        var entries = await _db.WeeklyScheduleEntries.AsNoTracking().Where(x => x.UserId == userId).ToListAsync();

        var result = Enumerable.Range(0, 7).Select(day =>
        {
            var entry = entries.FirstOrDefault(x => (int)x.DayOfWeek == day);
            string? planName = null;
            if (entry is not null && plans.TryGetValue(entry.WorkoutPlanId, out var name)) planName = name;
            return new ScheduleEntryDto(day, entry?.WorkoutPlanId, planName);
        }).ToList();

        return Ok(result);
    }

    [HttpPut]
    public async Task<ActionResult<List<ScheduleEntryDto>>> Update(UpdateScheduleRequest request)
    {
        var userId = User.GetUserId();
        var entries = request.Entries ?? new List<UpsertScheduleEntryRequest>();

        foreach (var entry in entries)
        {
            if (entry.DayOfWeek < 0 || entry.DayOfWeek > 6)
            {
                return BadRequest(new { message = "Dia da semana inválido." });
            }
        }

        var planIds = entries.Where(x => x.WorkoutPlanId.HasValue).Select(x => x.WorkoutPlanId!.Value).Distinct().ToList();
        if (planIds.Count > 0)
        {
            var validCount = await _db.WorkoutPlans.CountAsync(x => x.UserId == userId && planIds.Contains(x.Id) && !x.IsArchived);
            if (validCount != planIds.Count)
            {
                return BadRequest(new { message = "Uma ou mais fichas selecionadas são inválidas." });
            }
        }

        var existing = await _db.WeeklyScheduleEntries.Where(x => x.UserId == userId).ToListAsync();
        _db.WeeklyScheduleEntries.RemoveRange(existing);

        var toAdd = entries
            .Where(x => x.WorkoutPlanId.HasValue)
            .GroupBy(x => x.DayOfWeek)
            .Select(g => new WeeklyScheduleEntry
            {
                UserId = userId,
                DayOfWeek = (DayOfWeek)g.Last().DayOfWeek,
                WorkoutPlanId = g.Last().WorkoutPlanId!.Value
            })
            .ToList();

        _db.WeeklyScheduleEntries.AddRange(toAdd);
        await _db.SaveChangesAsync();

        return await Get();
    }
}
