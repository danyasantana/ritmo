namespace Ritmo.Api.Contracts;

public record WorkoutPlanExerciseInput(Guid ExerciseId, int PlannedSets, string? PlannedReps, int? RestSeconds, string? Notes);
public record CreateWorkoutPlanRequest(string Name, string? Description, List<WorkoutPlanExerciseInput> Exercises);
public record UpdateWorkoutPlanRequest(string Name, string? Description, List<WorkoutPlanExerciseInput> Exercises);

public record WorkoutPlanExerciseDto(Guid Id, Guid ExerciseId, string ExerciseName, string PrimaryMuscleGroup, int Order, int PlannedSets, string? PlannedReps, int? RestSeconds, string? Notes);
public record WorkoutPlanSummaryDto(Guid Id, string Name, string? Description, int ExerciseCount, bool IsArchived, DateTime CreatedAt, DateTime UpdatedAt);
public record WorkoutPlanDetailDto(Guid Id, string Name, string? Description, bool IsArchived, DateTime CreatedAt, DateTime UpdatedAt, List<WorkoutPlanExerciseDto> Exercises);
