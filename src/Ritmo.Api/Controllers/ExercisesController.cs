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
[Route("api/exercises")]
public class ExercisesController : ControllerBase
{
    private readonly RitmoDbContext _db;

    public ExercisesController(RitmoDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<ExerciseDto>>> List([FromQuery] string? search, [FromQuery] string? muscleGroup, [FromQuery] string? equipment, [FromQuery] bool includeArchived = false)
    {
        var userId = User.GetUserId();
        var query = _db.Exercises.AsNoTracking()
            .Where(x => x.Source == ExerciseSource.Global || x.OwnerUserId == userId);

        if (!includeArchived)
        {
            query = query.Where(x => !x.IsArchived);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(x => x.Name.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(muscleGroup))
        {
            query = query.Where(x => x.PrimaryMuscleGroup == muscleGroup);
        }

        if (!string.IsNullOrWhiteSpace(equipment))
        {
            query = query.Where(x => x.Equipment == equipment);
        }

        var items = await query
            .OrderBy(x => x.Source)
            .ThenBy(x => x.Name)
            .Select(x => ToDto(x))
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExerciseDto>> Get(Guid id)
    {
        var userId = User.GetUserId();
        var exercise = await _db.Exercises.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id && (x.Source == ExerciseSource.Global || x.OwnerUserId == userId));
        if (exercise is null) return NotFound();
        return Ok(ToDto(exercise));
    }

    [HttpGet("{id:guid}/plans")]
    public async Task<ActionResult<List<ExercisePlanUsageDto>>> Plans(Guid id)
    {
        var userId = User.GetUserId();
        var exercise = await _db.Exercises.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && (x.Source == ExerciseSource.Global || x.OwnerUserId == userId));
        if (exercise is null) return NotFound();

        return await _db.WorkoutPlanExercises
            .AsNoTracking()
            .Where(x => x.ExerciseId == id && x.WorkoutPlan.UserId == userId)
            .OrderByDescending(x => x.WorkoutPlan.UpdatedAt)
            .Select(x => new ExercisePlanUsageDto(
                x.WorkoutPlanId,
                x.WorkoutPlan.Name,
                x.PlannedSets,
                x.PlannedReps,
                x.RestSeconds,
                x.WorkoutPlan.IsArchived,
                x.WorkoutPlan.UpdatedAt))
            .ToListAsync();
    }

    [HttpPost]
    public async Task<ActionResult<ExerciseDto>> Create(CreateExerciseRequest request)
    {
        var validation = Validate(request.Name, request.PrimaryMuscleGroup);
        if (validation is not null) return BadRequest(new { message = validation });

        var userId = User.GetUserId();
        var exercise = new Exercise
        {
            OwnerUserId = userId,
            Source = ExerciseSource.User,
            Name = request.Name.Trim(),
            PrimaryMuscleGroup = request.PrimaryMuscleGroup.Trim(),
            SecondaryMuscleGroups = Normalize(request.SecondaryMuscleGroups),
            Equipment = Normalize(request.Equipment),
            Description = Normalize(request.Description),
            Instructions = Normalize(request.Instructions),
            IsArchived = false,
            CreatedAt = DateTime.UtcNow
        };

        _db.Exercises.Add(exercise);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = exercise.Id }, ToDto(exercise));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ExerciseDto>> Update(Guid id, UpdateExerciseRequest request)
    {
        var validation = Validate(request.Name, request.PrimaryMuscleGroup);
        if (validation is not null) return BadRequest(new { message = validation });

        var userId = User.GetUserId();
        var exercise = await _db.Exercises.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId && x.Source == ExerciseSource.User);
        if (exercise is null) return NotFound();

        exercise.Name = request.Name.Trim();
        exercise.PrimaryMuscleGroup = request.PrimaryMuscleGroup.Trim();
        exercise.SecondaryMuscleGroups = Normalize(request.SecondaryMuscleGroups);
        exercise.Equipment = Normalize(request.Equipment);
        exercise.Description = Normalize(request.Description);
        exercise.Instructions = Normalize(request.Instructions);

        await _db.SaveChangesAsync();
        return Ok(ToDto(exercise));
    }

    [HttpPost("{id:guid}/archive")]
    public async Task<IActionResult> Archive(Guid id)
    {
        var userId = User.GetUserId();
        var exercise = await _db.Exercises.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId && x.Source == ExerciseSource.User);
        if (exercise is null) return NotFound();

        exercise.IsArchived = true;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:guid}/unarchive")]
    public async Task<IActionResult> Unarchive(Guid id)
    {
        var userId = User.GetUserId();
        var exercise = await _db.Exercises.FirstOrDefaultAsync(x => x.Id == id && x.OwnerUserId == userId && x.Source == ExerciseSource.User);
        if (exercise is null) return NotFound();

        exercise.IsArchived = false;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static string? Validate(string name, string primaryMuscleGroup)
    {
        if (string.IsNullOrWhiteSpace(name)) return "Nome do exercício é obrigatório.";
        if (string.IsNullOrWhiteSpace(primaryMuscleGroup)) return "Grupo muscular principal é obrigatório.";
        return null;
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static ExerciseDto ToDto(Exercise x) =>
        new(x.Id, x.Name, x.PrimaryMuscleGroup, x.SecondaryMuscleGroups, x.Equipment, x.Description, x.Instructions, x.Source.ToString(), x.IsArchived);
}
