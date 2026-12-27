namespace Ritmo.Domain.Models;

public class WorkoutSession
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid WorkoutPlanId { get; set; }
    public WorkoutPlan WorkoutPlan { get; set; } = null!;
    public string WorkoutPlanNameSnapshot { get; set; } = string.Empty;
    public WorkoutSessionStatus Status { get; set; } = WorkoutSessionStatus.InProgress;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PausedAt { get; set; }
    public int PausedDurationSeconds { get; set; }
    public DateTime? FinishedAt { get; set; }
    public int? DurationSeconds { get; set; }
    public string? SessionNotes { get; set; }

    public ICollection<WorkoutSessionExercise> Exercises { get; set; } = new List<WorkoutSessionExercise>();
}

public class WorkoutSessionExercise
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WorkoutSessionId { get; set; }
    public WorkoutSession WorkoutSession { get; set; } = null!;
    public Guid? ExerciseId { get; set; }
    public Exercise? Exercise { get; set; }
    public string ExerciseNameSnapshot { get; set; } = string.Empty;
    public string? MuscleGroupSnapshot { get; set; }
    public int Order { get; set; }
    public int? RestSeconds { get; set; }
    public string? Notes { get; set; }

    public ICollection<WorkoutSet> Sets { get; set; } = new List<WorkoutSet>();
}

public class WorkoutSet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WorkoutSessionExerciseId { get; set; }
    public WorkoutSessionExercise WorkoutSessionExercise { get; set; } = null!;
    public int Order { get; set; }
    public string? PlannedReps { get; set; }
    public decimal? PlannedLoad { get; set; }
    public int? Reps { get; set; }
    public decimal? Load { get; set; }
    public WorkoutSetStatus Status { get; set; } = WorkoutSetStatus.Planned;
    public string? Notes { get; set; }
}

public enum WorkoutSessionStatus
{
    InProgress = 0,
    Completed = 1,
    Canceled = 2,
    Paused = 3
}

public enum WorkoutSetStatus
{
    Planned = 0,
    Completed = 1,
    Skipped = 2
}
