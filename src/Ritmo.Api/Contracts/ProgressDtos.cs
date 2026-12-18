namespace Ritmo.Api.Contracts;

public record FrequencyPeriodDto(string Key, string Label, int Sessions);

public record ExerciseProgressDto(
    Guid? ExerciseId,
    string ExerciseName,
    int Sessions,
    int TotalSets,
    int CompletedSets,
    long TotalReps,
    decimal TotalVolume,
    decimal? BestLoad,
    int? BestReps,
    DateTime? LastTrainedAt);

public record ProgressComparisonDto(
    int CurrentSessions,
    int PreviousSessions,
    decimal CurrentVolume,
    decimal PreviousVolume,
    int CurrentSets,
    int PreviousSets);

public record ProgressSummaryDto(
    int TotalSessions,
    int TotalSets,
    int CompletedSets,
    long TotalReps,
    decimal TotalVolume,
    int SessionsThisWeek,
    int SessionsThisMonth,
    int? AverageDurationSeconds,
    List<FrequencyPeriodDto> WeeklyFrequency,
    List<FrequencyPeriodDto> MonthlyFrequency,
    List<ExerciseProgressDto> Exercises,
    ProgressComparisonDto Comparison);

public record ExerciseHistoryPointDto(
    Guid SessionId,
    DateTime StartedAt,
    string WorkoutPlanName,
    int CompletedSets,
    long TotalReps,
    decimal TotalVolume,
    decimal? BestLoad,
    int? BestReps);

public record ExerciseHistoryDto(
    Guid ExerciseId,
    string ExerciseName,
    int Sessions,
    int TotalSets,
    int CompletedSets,
    long TotalReps,
    decimal TotalVolume,
    decimal? BestLoad,
    int? BestReps,
    List<ExerciseHistoryPointDto> Points);
