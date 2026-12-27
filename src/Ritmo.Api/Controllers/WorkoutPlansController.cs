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
[Route("api/workout-plans")]
public class WorkoutPlansController : ControllerBase
{
    private readonly RitmoDbContext _db;

    public WorkoutPlansController(RitmoDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<WorkoutPlanSummaryDto>>> List([FromQuery] bool includeArchived = false)
    {
        var userId = User.GetUserId();
        var query = _db.WorkoutPlans.AsNoTracking().Where(x => x.UserId == userId);
        if (!includeArchived) query = query.Where(x => !x.IsArchived);

        var items = await query
            .OrderByDescending(x => x.UpdatedAt)
            .Select(x => new WorkoutPlanSummaryDto(x.Id, x.Name, x.Description, x.Exercises.Count, x.IsArchived, x.CreatedAt, x.UpdatedAt))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WorkoutPlanDetailDto>> Get(Guid id)
    {
        var plan = await LoadOwnedPlan(id);
        if (plan is null) return NotFound();
        return Ok(ToDetailDto(plan));
    }

    [HttpPost]
    public async Task<ActionResult<WorkoutPlanDetailDto>> Create(CreateWorkoutPlanRequest request)
    {
        var validation = await ValidatePlan(request.Name, request.Exercises);
        if (validation is not null) return BadRequest(new { message = validation });

        var userId = User.GetUserId();
        var now = DateTime.UtcNow;
        var plan = new WorkoutPlan
        {
            UserId = userId,
            Name = request.Name.Trim(),
            Description = Normalize(request.Description),
            CreatedAt = now,
            UpdatedAt = now,
            IsArchived = false,
            Exercises = BuildPlanExercises(request.Exercises)
        };

        _db.WorkoutPlans.Add(plan);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = plan.Id }, await GetCreatedDto(plan.Id));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WorkoutPlanDetailDto>> Update(Guid id, UpdateWorkoutPlanRequest request)
    {
        var validation = await ValidatePlan(request.Name, request.Exercises);
        if (validation is not null) return BadRequest(new { message = validation });

        var plan = await _db.WorkoutPlans
            .Include(x => x.Exercises)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (plan is null) return NotFound();

        plan.Name = request.Name.Trim();
        plan.Description = Normalize(request.Description);
        plan.UpdatedAt = DateTime.UtcNow;

        var existing = plan.Exercises.OrderBy(x => x.Order).ToList();
        var incoming = BuildPlanExercises(request.Exercises);
        var shared = Math.Min(existing.Count, incoming.Count);
        for (var i = 0; i < shared; i++)
        {
            existing[i].ExerciseId = incoming[i].ExerciseId;
            existing[i].Order = i;
            existing[i].PlannedSets = incoming[i].PlannedSets;
            existing[i].PlannedReps = incoming[i].PlannedReps;
            existing[i].RestSeconds = incoming[i].RestSeconds;
            existing[i].Notes = incoming[i].Notes;
        }
        if (existing.Count > shared)
        {
            _db.WorkoutPlanExercises.RemoveRange(existing.Skip(shared));
        }
        for (var i = shared; i < incoming.Count; i++)
        {
            incoming[i].WorkoutPlanId = plan.Id;
            plan.Exercises.Add(incoming[i]);
        }

        await _db.SaveChangesAsync();
        return Ok(await GetCreatedDto(plan.Id));
    }

    [HttpPost("{id:guid}/duplicate")]
    public async Task<ActionResult<WorkoutPlanDetailDto>> Duplicate(Guid id)
    {
        var source = await LoadOwnedPlan(id);
        if (source is null) return NotFound();

        var now = DateTime.UtcNow;
        var copyNameBase = source.Name.Length > 112 ? source.Name[..112] : source.Name;
        var copy = new WorkoutPlan
        {
            UserId = User.GetUserId(),
            Name = $"{copyNameBase} (cópia)",
            Description = source.Description,
            IsArchived = false,
            CreatedAt = now,
            UpdatedAt = now,
            Exercises = source.Exercises.OrderBy(x => x.Order).Select(x => new WorkoutPlanExercise
            {
                ExerciseId = x.ExerciseId,
                Order = x.Order,
                PlannedSets = x.PlannedSets,
                PlannedReps = x.PlannedReps,
                RestSeconds = x.RestSeconds,
                Notes = x.Notes
            }).ToList()
        };

        _db.WorkoutPlans.Add(copy);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = copy.Id }, await GetCreatedDto(copy.Id));
    }

    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id)
    {
        var plan = await _db.WorkoutPlans.FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (plan is null) return NotFound();
        plan.IsArchived = true;
        plan.UpdatedAt = DateTime.UtcNow;
        var scheduleEntries = await _db.WeeklyScheduleEntries.Where(x => x.UserId == User.GetUserId() && x.WorkoutPlanId == id).ToListAsync();
        _db.WeeklyScheduleEntries.RemoveRange(scheduleEntries);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:guid}/unarchive")]
    public async Task<IActionResult> Unarchive(Guid id)
    {
        var plan = await _db.WorkoutPlans.FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
        if (plan is null) return NotFound();
        plan.IsArchived = false;
        plan.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<WorkoutPlan?> LoadOwnedPlan(Guid id)
    {
        return await _db.WorkoutPlans
            .AsNoTracking()
            .Include(x => x.Exercises.OrderBy(e => e.Order))
            .ThenInclude(x => x.Exercise)
            .FirstOrDefaultAsync(x => x.Id == id && x.UserId == User.GetUserId());
    }

    private async Task<WorkoutPlanDetailDto> GetCreatedDto(Guid id)
    {
        var plan = await LoadOwnedPlan(id);
        return ToDetailDto(plan!);
    }

    private async Task<string?> ValidatePlan(string name, List<WorkoutPlanExerciseInput> exercises)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Nome da ficha é obrigatório.";
        if (exercises is null) return "Lista de exercícios inválida.";

        var userId = User.GetUserId();
        var exerciseIds = exercises.Select(x => x.ExerciseId).Where(x => x != Guid.Empty).Distinct().ToList();
        var validCount = await _db.Exercises.CountAsync(x => exerciseIds.Contains(x.Id) && (x.Source == ExerciseSource.Global || x.OwnerUserId == userId) && !x.IsArchived);
        if (validCount != exerciseIds.Count) return "Um ou mais exercícios são inválidos.";

        foreach (var item in exercises)
        {
            if (item.ExerciseId == Guid.Empty) return "Exercício inválido.";
            if (item.PlannedSets < 1 || item.PlannedSets > 30) return "Cada exercício deve ter entre 1 e 30 séries.";
            if (item.RestSeconds is < 0 or > 3600) return "Descanso deve estar entre 0 e 3600 segundos.";
        }

        return null;
    }

    private static List<WorkoutPlanExercise> BuildPlanExercises(List<WorkoutPlanExerciseInput> exercises)
    {
        return exercises.Select((x, index) => new WorkoutPlanExercise
        {
            ExerciseId = x.ExerciseId,
            Order = index,
            PlannedSets = x.PlannedSets,
            PlannedReps = Normalize(x.PlannedReps),
            RestSeconds = x.RestSeconds,
            Notes = Normalize(x.Notes)
        }).ToList();
    }

    private static WorkoutPlanDetailDto ToDetailDto(WorkoutPlan plan)
    {
        return new WorkoutPlanDetailDto(
            plan.Id,
            plan.Name,
            plan.Description,
            plan.IsArchived,
            plan.CreatedAt,
            plan.UpdatedAt,
            plan.Exercises.OrderBy(x => x.Order).Select(x => new WorkoutPlanExerciseDto(
                x.Id,
                x.ExerciseId,
                x.Exercise?.Name ?? string.Empty,
                x.Exercise?.PrimaryMuscleGroup ?? string.Empty,
                x.Order,
                x.PlannedSets,
                x.PlannedReps,
                x.RestSeconds,
                x.Notes)).ToList());
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
