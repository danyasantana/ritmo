namespace Ritmo.Domain.Models;

public class Exercise
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? OwnerUserId { get; set; }
    public User? OwnerUser { get; set; }
    public ExerciseSource Source { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PrimaryMuscleGroup { get; set; } = string.Empty;
    public string? SecondaryMuscleGroups { get; set; }
    public string? Equipment { get; set; }
    public string? Description { get; set; }
    public string? Instructions { get; set; }
    public bool IsArchived { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WorkoutPlanExercise> PlanExercises { get; set; } = new List<WorkoutPlanExercise>();
    public ICollection<WorkoutSessionExercise> SessionExercises { get; set; } = new List<WorkoutSessionExercise>();
}

public enum ExerciseSource
{
    Global = 0,
    User = 1
}
