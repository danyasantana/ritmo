namespace Ritmo.Api.Contracts;

public record ScheduleEntryDto(int DayOfWeek, Guid? WorkoutPlanId, string? WorkoutPlanName);
public record UpsertScheduleEntryRequest(int DayOfWeek, Guid? WorkoutPlanId);
public record UpdateScheduleRequest(List<UpsertScheduleEntryRequest> Entries);
