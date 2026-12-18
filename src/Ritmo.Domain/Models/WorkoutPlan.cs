namespace Ritmo.Domain.Models;

public class WorkoutPlan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WorkoutPlanExercise> Exercises { get; set; } = new List<WorkoutPlanExercise>();
    public ICollection<WeeklyScheduleEntry> ScheduleEntries { get; set; } = new List<WeeklyScheduleEntry>();
    public ICollection<WorkoutSession> Sessions { get; set; } = new List<WorkoutSession>();
}

public class WorkoutPlanExercise
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid WorkoutPlanId { get; set; }
    public WorkoutPlan WorkoutPlan { get; set; } = null!;
    public Guid ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public int Order { get; set; }
    public int PlannedSets { get; set; }
    public string? PlannedReps { get; set; }
    public int? RestSeconds { get; set; }
    public string? Notes { get; set; }
}
