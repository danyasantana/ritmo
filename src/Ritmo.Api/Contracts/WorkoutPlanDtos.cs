using System.ComponentModel.DataAnnotations;

namespace Ritmo.Api.Contracts;

public record WorkoutPlanExerciseInput(
    Guid ExerciseId,
    [Range(1, 30, ErrorMessage = "Cada exercício deve ter entre 1 e 30 séries.")]
    int PlannedSets,
    [StringLength(40, ErrorMessage = "Repetições planejadas devem ter no máximo 40 caracteres.")]
    string? PlannedReps,
    [Range(0, 3600, ErrorMessage = "Descanso deve estar entre 0 e 3600 segundos.")]
    int? RestSeconds,
    [StringLength(500, ErrorMessage = "Observação deve ter no máximo 500 caracteres.")]
    string? Notes);
public record CreateWorkoutPlanRequest(
    [Required(ErrorMessage = "Nome da ficha é obrigatório.")]
    [StringLength(120, ErrorMessage = "Nome deve ter no máximo 120 caracteres.")]
    string Name,
    [StringLength(1000, ErrorMessage = "Descrição deve ter no máximo 1000 caracteres.")]
    string? Description,
    [Required(ErrorMessage = "Lista de exercícios é obrigatória.")]
    List<WorkoutPlanExerciseInput> Exercises);
public record UpdateWorkoutPlanRequest(
    [Required(ErrorMessage = "Nome da ficha é obrigatório.")]
    [StringLength(120, ErrorMessage = "Nome deve ter no máximo 120 caracteres.")]
    string Name,
    [StringLength(1000, ErrorMessage = "Descrição deve ter no máximo 1000 caracteres.")]
    string? Description,
    [Required(ErrorMessage = "Lista de exercícios é obrigatória.")]
    List<WorkoutPlanExerciseInput> Exercises);

public record WorkoutPlanExerciseDto(Guid Id, Guid ExerciseId, string ExerciseName, string PrimaryMuscleGroup, int Order, int PlannedSets, string? PlannedReps, int? RestSeconds, string? Notes);
public record WorkoutPlanSummaryDto(Guid Id, string Name, string? Description, int ExerciseCount, bool IsArchived, DateTime CreatedAt, DateTime UpdatedAt);
public record WorkoutPlanDetailDto(Guid Id, string Name, string? Description, bool IsArchived, DateTime CreatedAt, DateTime UpdatedAt, List<WorkoutPlanExerciseDto> Exercises);
