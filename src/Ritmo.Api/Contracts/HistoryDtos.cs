namespace Ritmo.Api.Contracts;

public record PagedResult<T>(List<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);

public record HistorySessionDto(
    Guid Id,
    Guid WorkoutPlanId,
    string WorkoutPlanName,
    string Status,
    DateTime StartedAt,
    DateTime? FinishedAt,
    int? DurationSeconds,
    int ExerciseCount,
    int CompletedSets,
    int TotalSets,
    decimal TotalVolume,
    string? SessionNotes);
