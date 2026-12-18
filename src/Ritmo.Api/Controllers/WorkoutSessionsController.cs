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
[Route("api/workout-sessions")]
public class WorkoutSessionsController : ControllerBase
{
    private readonly RitmoDbContext _db;

    public WorkoutSessionsController(RitmoDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<WorkoutSessionSummaryDto>>> List([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var userId = User.GetUserId();
        var query = _db.WorkoutSessions.AsNoTracking().Where(x => x.UserId == userId);
        if (from.HasValue) query = query.Where(x => x.StartedAt >= from.Value);
        if (to.HasValue) query = query.Where(x => x.StartedAt <= to.Value);

        var items = await query
            .OrderByDescending(x => x.StartedAt)
            .Select(x => new WorkoutSessionSummaryDto(x.Id, x.WorkoutPlanId, x.WorkoutPlanNameSnapshot, x.Status.ToString(), x.StartedAt, x.FinishedAt, x.DurationSeconds, x.Exercises.Count))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("active")]
    public async Task<ActionResult<WorkoutSessionDetailDto?>> GetActive()
    {
        var userId = User.GetUserId();
        var session = await _db.WorkoutSessions
            .AsNoTracking()
            .Include(x => x.Exercises.OrderBy(e => e.Order))
            .ThenInclude(x => x.Sets.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(x => x.UserId == userId && x.Status == WorkoutSessionStatus.InProgress);

        return Ok(session is null ? null : ToDetailDto(session));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> Get(Guid id)
    {
        var session = await LoadOwnedSession(id);
        if (session is null) return NotFound();
        return Ok(ToDetailDto(session));
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutSessionDetailDto>> Start(StartWorkoutSessionRequest request)
    {
        var userId = User.GetUserId();
        var activeExists = await _db.WorkoutSessions.AnyAsync(x => x.UserId == userId && x.Status == WorkoutSessionStatus.InProgress);
        if (activeExists)
        {
            return Conflict(new { message = "Você já tem uma sessão em andamento." });
        }

        var plan = await _db.WorkoutPlans
            .Include(x => x.Exercises.OrderBy(e => e.Order))
            .ThenInclude(x => x.Exercise)
            .FirstOrDefaultAsync(x => x.Id == request.WorkoutPlanId && x.UserId == userId && !x.IsArchived);

        if (plan is null)
        {
            return BadRequest(new { message = "Ficha inválida para iniciar a sessão." });
        }

        if (plan.Exercises.Count == 0)
        {
            return BadRequest(new { message = "A ficha precisa ter exercícios para iniciar a sessão." });
        }

        var session = new WorkoutSession
        {
            UserId = userId,
            WorkoutPlanId = plan.Id,
            WorkoutPlanNameSnapshot = plan.Name,
            Status = WorkoutSessionStatus.InProgress,
            StartedAt = DateTime.UtcNow,
            Exercises = plan.Exercises.OrderBy(x => x.Order).Select(x => new WorkoutSessionExercise
            {
                ExerciseId = x.ExerciseId,
                ExerciseNameSnapshot = x.Exercise.Name,
                MuscleGroupSnapshot = x.Exercise.PrimaryMuscleGroup,
                Order = x.Order,
                Notes = x.Notes,
                Sets = Enumerable.Range(1, x.PlannedSets).Select(setOrder => new WorkoutSet
                {
                    Order = setOrder - 1,
                    PlannedReps = x.PlannedReps,
                    Status = WorkoutSetStatus.Planned
                }).ToList()
            }).ToList()
        };

        _db.WorkoutSessions.Add(session);
        await _db.SaveChangesAsync();

        var created = await LoadOwnedSession(session.Id);
        return CreatedAtAction(nameof(Get), new { id = session.Id }, ToDetailDto(created!));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> UpdateNotes(Guid id, UpdateWorkoutSessionRequest request)
    {
        var session = await _db.WorkoutSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (session is null) return NotFound();

        session.SessionNotes = Normalize(request.SessionNotes);
        await _db.SaveChangesAsync();
        return Ok(ToDetailDto((await LoadOwnedSession(id))!));
    }

    [HttpPut("{id:guid}/exercises/{exerciseId:guid}/sets")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> UpdateSets(Guid id, Guid exerciseId, UpdateWorkoutSessionExerciseRequest request)
    {
        var session = await _db.WorkoutSessions
            .Include(x => x.Exercises)
            .ThenInclude(x => x.Sets)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (session is null) return NotFound();
        if (session.Status != WorkoutSessionStatus.InProgress)
        {
            return BadRequest(new { message = "A sessão já foi finalizada." });
        }

        var exercise = session.Exercises.FirstOrDefault(x => x.Id == exerciseId);
        if (exercise is null) return NotFound();

        exercise.Notes = Normalize(request.Notes);

        foreach (var setInput in request.Sets)
        {
            var set = exercise.Sets.FirstOrDefault(x => x.Id == setInput.Id);
            if (set is null) continue;
            if (!Enum.TryParse<WorkoutSetStatus>(setInput.Status, true, out var status)) continue;

            set.Reps = setInput.Reps;
            set.Load = setInput.Load;
            set.Status = status;
            set.Notes = Normalize(setInput.Notes);
        }

        await _db.SaveChangesAsync();
        return Ok(ToDetailDto((await LoadOwnedSession(id))!));
    }

    [HttpPost("{id:guid}/finish")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> Finish(Guid id, FinishWorkoutSessionRequest request)
    {
        var session = await _db.WorkoutSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (session is null) return NotFound();
        if (session.Status != WorkoutSessionStatus.InProgress)
        {
            return BadRequest(new { message = "A sessão já foi finalizada." });
        }

        session.Status = WorkoutSessionStatus.Completed;
        session.FinishedAt = DateTime.UtcNow;
        session.DurationSeconds = Math.Max(0, (int)(session.FinishedAt.Value - session.StartedAt).TotalSeconds);
        session.SessionNotes = Normalize(request.SessionNotes) ?? session.SessionNotes;
        await _db.SaveChangesAsync();

        return Ok(ToDetailDto((await LoadOwnedSession(id))!));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> Cancel(Guid id)
    {
        var session = await _db.WorkoutSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (session is null) return NotFound();
        if (session.Status != WorkoutSessionStatus.InProgress)
        {
            return BadRequest(new { message = "A sessão já foi finalizada." });
        }

        session.Status = WorkoutSessionStatus.Canceled;
        session.FinishedAt = DateTime.UtcNow;
        session.DurationSeconds = Math.Max(0, (int)(session.FinishedAt.Value - session.StartedAt).TotalSeconds);
        await _db.SaveChangesAsync();
        return Ok(ToDetailDto((await LoadOwnedSession(id))!));
    }

    private async Task<WorkoutSession?> LoadOwnedSession(Guid id)
    {
        return await _db.WorkoutSessions
            .AsNoTracking()
            .Include(x => x.Exercises.OrderBy(e => e.Order))
            .ThenInclude(x => x.Sets.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
    }

    private static WorkoutSessionDetailDto ToDetailDto(WorkoutSession session)
    {
        return new WorkoutSessionDetailDto(
            session.Id,
            session.WorkoutPlanId,
            session.WorkoutPlanNameSnapshot,
            session.Status.ToString(),
            session.StartedAt,
            session.FinishedAt,
            session.DurationSeconds,
            session.SessionNotes,
            session.Exercises.OrderBy(x => x.Order).Select(x => new WorkoutSessionExerciseDto(
                x.Id,
                x.ExerciseId,
                x.ExerciseNameSnapshot,
                x.MuscleGroupSnapshot,
                x.Order,
                x.Notes,
                x.Sets.OrderBy(s => s.Order).Select(s => new WorkoutSetDto(
                    s.Id,
                    s.Order,
                    s.PlannedReps,
                    s.PlannedLoad,
                    s.Reps,
                    s.Load,
                    s.Status.ToString(),
                    s.Notes)).ToList())).ToList());
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
