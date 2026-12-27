using System.ComponentModel.DataAnnotations;

namespace Ritmo.Api.Contracts;

public record WorkoutSetDto(Guid Id, int Order, string? PlannedReps, decimal? PlannedLoad, int? Reps, decimal? Load, string Status, string? Notes);
public record WorkoutSessionExerciseDto(Guid Id, Guid? ExerciseId, string ExerciseName, string? MuscleGroup, int Order, int? RestSeconds, string? Notes, List<WorkoutSetDto> Sets);
public record WorkoutSessionSummaryDto(Guid Id, Guid WorkoutPlanId, string WorkoutPlanName, string Status, DateTime StartedAt, DateTime? FinishedAt, int? DurationSeconds, int ExerciseCount);
public record WorkoutSessionDetailDto(Guid Id, Guid WorkoutPlanId, string WorkoutPlanName, string Status, DateTime StartedAt, DateTime? PausedAt, int PausedDurationSeconds, int ElapsedSeconds, DateTime? FinishedAt, int? DurationSeconds, string? SessionNotes, List<WorkoutSessionExerciseDto> Exercises);
public record LastSetRecordDto(int Order, int? Reps, decimal? Load, string Status);
public record LastExerciseRecordDto(DateTime StartedAt, string WorkoutPlanName, List<LastSetRecordDto> Sets);

public record StartWorkoutSessionRequest(Guid WorkoutPlanId);
public record UpdateWorkoutSessionRequest(
    [StringLength(2000, ErrorMessage = "Observação deve ter no máximo 2000 caracteres.")]
    string? SessionNotes);
public record UpdateWorkoutSetRequest(int? Reps, decimal? Load, string Status, string? Notes);
public record UpdateWorkoutSessionExerciseRequest(
    [StringLength(1000, ErrorMessage = "Observação deve ter no máximo 1000 caracteres.")]
    string? Notes,
    [Required(ErrorMessage = "Lista de séries é obrigatória.")]
    List<UpdateWorkoutSetItemRequest>? Sets);
public record UpdateWorkoutSetItemRequest(
    Guid Id,
    int? Reps,
    decimal? Load,
    [StringLength(20, ErrorMessage = "Status inválido.")]
    string Status,
    [StringLength(500, ErrorMessage = "Observação deve ter no máximo 500 caracteres.")]
    string? Notes);
public record FinishWorkoutSessionRequest(
    [StringLength(2000, ErrorMessage = "Observação deve ter no máximo 2000 caracteres.")]
    string? SessionNotes);
