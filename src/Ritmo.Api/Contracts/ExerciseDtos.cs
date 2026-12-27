using System.ComponentModel.DataAnnotations;

namespace Ritmo.Api.Contracts;

public record ExerciseDto(Guid Id, string Name, string PrimaryMuscleGroup, string? SecondaryMuscleGroups, string? Equipment, string? Description, string? Instructions, string Source, bool IsArchived);
public record CreateExerciseRequest(
    [Required(ErrorMessage = "Nome do exercício é obrigatório.")]
    [StringLength(120, ErrorMessage = "Nome deve ter no máximo 120 caracteres.")]
    string Name,
    [Required(ErrorMessage = "Grupo muscular principal é obrigatório.")]
    [StringLength(60, ErrorMessage = "Grupo muscular deve ter no máximo 60 caracteres.")]
    string PrimaryMuscleGroup,
    [StringLength(200, ErrorMessage = "Grupos secundários devem ter no máximo 200 caracteres.")]
    string? SecondaryMuscleGroups,
    [StringLength(80, ErrorMessage = "Equipamento deve ter no máximo 80 caracteres.")]
    string? Equipment,
    [StringLength(1000, ErrorMessage = "Descrição deve ter no máximo 1000 caracteres.")]
    string? Description,
    [StringLength(2000, ErrorMessage = "Instruções devem ter no máximo 2000 caracteres.")]
    string? Instructions);
public record UpdateExerciseRequest(
    [Required(ErrorMessage = "Nome do exercício é obrigatório.")]
    [StringLength(120, ErrorMessage = "Nome deve ter no máximo 120 caracteres.")]
    string Name,
    [Required(ErrorMessage = "Grupo muscular principal é obrigatório.")]
    [StringLength(60, ErrorMessage = "Grupo muscular deve ter no máximo 60 caracteres.")]
    string PrimaryMuscleGroup,
    [StringLength(200, ErrorMessage = "Grupos secundários devem ter no máximo 200 caracteres.")]
    string? SecondaryMuscleGroups,
    [StringLength(80, ErrorMessage = "Equipamento deve ter no máximo 80 caracteres.")]
    string? Equipment,
    [StringLength(1000, ErrorMessage = "Descrição deve ter no máximo 1000 caracteres.")]
    string? Description,
    [StringLength(2000, ErrorMessage = "Instruções devem ter no máximo 2000 caracteres.")]
    string? Instructions);
public record ExercisePlanUsageDto(Guid WorkoutPlanId, string WorkoutPlanName, int PlannedSets, string? PlannedReps, int? RestSeconds, bool IsArchived, DateTime UpdatedAt);
