using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Ritmo.Api.Contracts;
using Ritmo.Api.Extensions;
using Ritmo.Api.Services;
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
    public async Task<ActionResult<PagedResult<WorkoutSessionSummaryDto>>> List(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var userId = User.GetUserId();
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = _db.WorkoutSessions.AsNoTracking().Where(x => x.UserId == userId);
        if (from.HasValue) query = query.Where(x => x.StartedAt >= from.Value);
        if (to.HasValue) query = query.Where(x => x.StartedAt <= to.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(x => x.StartedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new WorkoutSessionSummaryDto(x.Id, x.WorkoutPlanId, x.WorkoutPlanNameSnapshot, x.Status.ToString(), x.StartedAt, x.FinishedAt, x.DurationSeconds, x.Exercises.Count))
            .ToListAsync();

        return Ok(new PagedResult<WorkoutSessionSummaryDto>(items, page, pageSize, totalCount, (int)Math.Ceiling(totalCount / (double)pageSize)));
    }

    [HttpGet("active")]
    public async Task<ActionResult<WorkoutSessionDetailDto?>> GetActive()
    {
        var userId = User.GetUserId();
        var session = await _db.WorkoutSessions
            .AsNoTracking()
            .Include(x => x.Exercises.OrderBy(e => e.Order))
            .ThenInclude(x => x.Sets.OrderBy(s => s.Order))
            .Where(x => x.UserId == userId && (x.Status == WorkoutSessionStatus.InProgress || x.Status == WorkoutSessionStatus.Paused))
            .OrderByDescending(x => x.StartedAt)
            .FirstOrDefaultAsync();

        return Ok(session is null ? null : ToDetailDto(session, await GetUserUnit()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> Get(Guid id)
    {
        var session = await LoadOwnedSession(id);
        if (session is null) return NotFound();
        return Ok(ToDetailDto(session, await GetUserUnit()));
    }

    [HttpGet("{id:guid}/exercises/{exerciseId:guid}/last-record")]
    public async Task<ActionResult<LastExerciseRecordDto?>> GetLastRecord(Guid id, Guid exerciseId)
    {
        var userId = User.GetUserId();
        var session = await _db.WorkoutSessions.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
        if (session is null) return NotFound();

        var currentExercise = await _db.WorkoutSessionExercises.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == exerciseId && x.WorkoutSessionId == id);
        if (currentExercise is null) return NotFound();
        if (currentExercise.ExerciseId is null) return Ok(null);

        var previous = await _db.WorkoutSessionExercises.AsNoTracking()
            .Include(x => x.Sets.OrderBy(s => s.Order))
            .Include(x => x.WorkoutSession)
            .Where(x => x.ExerciseId == currentExercise.ExerciseId
                && x.WorkoutSession.UserId == userId
                && x.WorkoutSession.Status == WorkoutSessionStatus.Completed
                && x.WorkoutSessionId != id
                && x.WorkoutSession.StartedAt < session.StartedAt)
            .OrderByDescending(x => x.WorkoutSession.StartedAt)
            .FirstOrDefaultAsync();

        if (previous is null) return Ok(null);

        var unit = await GetUserUnit();
        return Ok(new LastExerciseRecordDto(
            previous.WorkoutSession.StartedAt,
            previous.WorkoutSession.WorkoutPlanNameSnapshot,
            previous.Sets.Select(s => new LastSetRecordDto(s.Order, s.Reps, UnitConverter.FromCanonicalKg(s.Load, unit), s.Status.ToString())).ToList()));
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutSessionDetailDto>> Start(StartWorkoutSessionRequest request)
    {
        if (request.WorkoutPlanId == Guid.Empty)
        {
            return BadRequest(new { message = "Ficha inválida para iniciar a sessão." });
        }

        var userId = User.GetUserId();
        var activeExists = await _db.WorkoutSessions.AnyAsync(x => x.UserId == userId &&
            (x.Status == WorkoutSessionStatus.InProgress || x.Status == WorkoutSessionStatus.Paused));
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
                RestSeconds = x.RestSeconds,
                Notes = x.Notes,
                Sets = Enumerable.Range(1, x.PlannedSets).Select(setOrder => new WorkoutSet
                {
                    Order = setOrder - 1,
                    PlannedReps = x.PlannedReps,
                    Status = WorkoutSetStatus.Planned
                }).ToList()
            }).ToList()
        };

        try
        {
            _db.WorkoutSessions.Add(session);
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
        {
            return Conflict(new { message = "Você já tem uma sessão em andamento." });
        }

        var created = await LoadOwnedSession(session.Id);
        return CreatedAtAction(nameof(Get), new { id = session.Id }, ToDetailDto(created!, await GetUserUnit()));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> UpdateNotes(Guid id, UpdateWorkoutSessionRequest request)
    {
        var session = await _db.WorkoutSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (session is null) return NotFound();

        session.SessionNotes = Normalize(request.SessionNotes);
        await _db.SaveChangesAsync();
        return Ok(ToDetailDto((await LoadOwnedSession(id))!, await GetUserUnit()));
    }

    [HttpPut("{id:guid}/exercises/{exerciseId:guid}/sets")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> UpdateSets(Guid id, Guid exerciseId, UpdateWorkoutSessionExerciseRequest request)
    {
        if (request.Sets is null) return BadRequest(new { message = "Lista de séries inválida." });
        if (request.Sets.Any(s => s.Reps is < 0 or > 10000))
        {
            return BadRequest(new { message = "Repetições ou carga fora do limite permitido." });
        }

        foreach (var setInput in request.Sets)
        {
            if (!Enum.TryParse<WorkoutSetStatus>(setInput.Status, true, out _))
            {
                return BadRequest(new { message = "Status de série inválido." });
            }
        }

        var unit = await GetUserUnit();
        if (request.Sets.Any(s => !UnitConverter.IsValidLoad(s.Load, unit)))
        {
            return BadRequest(new { message = "Repetições ou carga fora do limite permitido." });
        }

        var session = await _db.WorkoutSessions
            .Include(x => x.Exercises)
            .ThenInclude(x => x.Sets)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (session is null) return NotFound();
        if (session.Status != WorkoutSessionStatus.InProgress)
        {
            return BadRequest(new { message = "A sessão não está em andamento." });
        }

        var exercise = session.Exercises.FirstOrDefault(x => x.Id == exerciseId);
        if (exercise is null) return NotFound();

        exercise.Notes = Normalize(request.Notes);

        foreach (var setInput in request.Sets)
        {
            var set = exercise.Sets.FirstOrDefault(x => x.Id == setInput.Id);
            if (set is null) continue;

            set.Reps = setInput.Reps;
            set.Load = UnitConverter.ToCanonicalKg(setInput.Load, unit);
            set.Status = Enum.Parse<WorkoutSetStatus>(setInput.Status, true);
            set.Notes = Normalize(setInput.Notes);
        }

        await _db.SaveChangesAsync();
        return Ok(ToDetailDto((await LoadOwnedSession(id))!, await GetUserUnit()));
    }

    [HttpPost("{id:guid}/pause")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> Pause(Guid id)
    {
        var session = await _db.WorkoutSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (session is null) return NotFound();
        if (session.Status != WorkoutSessionStatus.InProgress)
        {
            return BadRequest(new { message = "A sessão não está em andamento." });
        }

        session.Status = WorkoutSessionStatus.Paused;
        session.PausedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(ToDetailDto((await LoadOwnedSession(id))!, await GetUserUnit()));
    }

    [HttpPost("{id:guid}/resume")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> Resume(Guid id)
    {
        var session = await _db.WorkoutSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (session is null) return NotFound();
        if (session.Status != WorkoutSessionStatus.Paused)
        {
            return BadRequest(new { message = "A sessão não está pausada." });
        }

        var now = DateTime.UtcNow;
        if (session.PausedAt.HasValue)
        {
            session.PausedDurationSeconds += Math.Max(0, (int)(now - session.PausedAt.Value).TotalSeconds);
        }
        session.PausedAt = null;
        session.Status = WorkoutSessionStatus.InProgress;
        await _db.SaveChangesAsync();
        return Ok(ToDetailDto((await LoadOwnedSession(id))!, await GetUserUnit()));
    }

    [HttpPost("{id:guid}/finish")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> Finish(Guid id, FinishWorkoutSessionRequest request)
    {
        var session = await _db.WorkoutSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (session is null) return NotFound();
        if (session.Status is not (WorkoutSessionStatus.InProgress or WorkoutSessionStatus.Paused))
        {
            return BadRequest(new { message = "A sessão já foi finalizada." });
        }

        session.FinishedAt = DateTime.UtcNow;
        session.DurationSeconds = GetElapsedSeconds(session);
        session.Status = WorkoutSessionStatus.Completed;
        session.PausedAt = null;
        session.SessionNotes = Normalize(request.SessionNotes) ?? session.SessionNotes;
        await _db.SaveChangesAsync();

        return Ok(ToDetailDto((await LoadOwnedSession(id))!, await GetUserUnit()));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<WorkoutSessionDetailDto>> Cancel(Guid id)
    {
        var session = await _db.WorkoutSessions.FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (session is null) return NotFound();
        if (session.Status is not (WorkoutSessionStatus.InProgress or WorkoutSessionStatus.Paused))
        {
            return BadRequest(new { message = "A sessão já foi finalizada." });
        }

        session.FinishedAt = DateTime.UtcNow;
        session.DurationSeconds = GetElapsedSeconds(session);
        session.Status = WorkoutSessionStatus.Canceled;
        session.PausedAt = null;
        await _db.SaveChangesAsync();
        return Ok(ToDetailDto((await LoadOwnedSession(id))!, await GetUserUnit()));
    }

    private async Task<WorkoutSession?> LoadOwnedSession(Guid id)
    {
        return await _db.WorkoutSessions
            .AsNoTracking()
            .Include(x => x.Exercises.OrderBy(e => e.Order))
            .ThenInclude(x => x.Sets.OrderBy(s => s.Order))
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
    }

    private static int GetElapsedSeconds(WorkoutSession session)
    {
        var end = session.FinishedAt ?? DateTime.UtcNow;
        var paused = session.PausedDurationSeconds;
        if (session.Status == WorkoutSessionStatus.Paused && session.PausedAt.HasValue)
        {
            paused += Math.Max(0, (int)(end - session.PausedAt.Value).TotalSeconds);
        }
        return Math.Max(0, (int)(end - session.StartedAt).TotalSeconds - paused);
    }

    private async Task<WeightUnit> GetUserUnit()
    {
        var unit = await _db.UserProfiles.AsNoTracking()
            .Where(x => x.UserId == User.GetUserId())
            .Select(x => x.WeightUnit)
            .FirstOrDefaultAsync();
        return unit;
    }

    private static WorkoutSessionDetailDto ToDetailDto(WorkoutSession session, WeightUnit unit)
    {
        return new WorkoutSessionDetailDto(
            session.Id,
            session.WorkoutPlanId,
            session.WorkoutPlanNameSnapshot,
            session.Status.ToString(),
            session.StartedAt,
            session.PausedAt,
            session.PausedDurationSeconds,
            GetElapsedSeconds(session),
            session.FinishedAt,
            session.DurationSeconds,
            session.SessionNotes,
            session.Exercises.OrderBy(x => x.Order).Select(x => new WorkoutSessionExerciseDto(
                x.Id,
                x.ExerciseId,
                x.ExerciseNameSnapshot,
                x.MuscleGroupSnapshot,
                x.Order,
                x.RestSeconds,
                x.Notes,
                x.Sets.OrderBy(s => s.Order).Select(s => new WorkoutSetDto(
                    s.Id,
                    s.Order,
                    s.PlannedReps,
                    UnitConverter.FromCanonicalKg(s.PlannedLoad, unit),
                    s.Reps,
                    UnitConverter.FromCanonicalKg(s.Load, unit),
                    s.Status.ToString(),
                    s.Notes)).ToList())).ToList());
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
