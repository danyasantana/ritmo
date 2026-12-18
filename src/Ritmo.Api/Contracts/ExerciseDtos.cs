namespace Ritmo.Api.Contracts;

public record ExerciseDto(Guid Id, string Name, string PrimaryMuscleGroup, string? SecondaryMuscleGroups, string? Equipment, string? Description, string? Instructions, string Source, bool IsArchived);
public record CreateExerciseRequest(string Name, string PrimaryMuscleGroup, string? SecondaryMuscleGroups, string? Equipment, string? Description, string? Instructions);
public record UpdateExerciseRequest(string Name, string PrimaryMuscleGroup, string? SecondaryMuscleGroups, string? Equipment, string? Description, string? Instructions);
public record ExercisePlanUsageDto(Guid WorkoutPlanId, string WorkoutPlanName, int PlannedSets, string? PlannedReps, int? RestSeconds, bool IsArchived, DateTime UpdatedAt);
