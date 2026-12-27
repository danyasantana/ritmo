using System.ComponentModel.DataAnnotations;

namespace Ritmo.Api.Contracts;

public record ScheduleEntryDto(int DayOfWeek, Guid? WorkoutPlanId, string? WorkoutPlanName);
public record UpsertScheduleEntryRequest(
    [Range(0, 6, ErrorMessage = "Dia da semana inválido.")]
    int DayOfWeek,
    Guid? WorkoutPlanId);
public record UpdateScheduleRequest(
    [Required(ErrorMessage = "Lista de dias é obrigatória.")]
    List<UpsertScheduleEntryRequest> Entries);
