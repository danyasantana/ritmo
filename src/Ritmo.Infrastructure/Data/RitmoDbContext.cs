using Microsoft.EntityFrameworkCore;
using Ritmo.Domain.Models;

namespace Ritmo.Infrastructure.Data;

public class RitmoDbContext : DbContext
{
    public RitmoDbContext(DbContextOptions<RitmoDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<Exercise> Exercises => Set<Exercise>();
    public DbSet<WorkoutPlan> WorkoutPlans => Set<WorkoutPlan>();
    public DbSet<WorkoutPlanExercise> WorkoutPlanExercises => Set<WorkoutPlanExercise>();
    public DbSet<WeeklyScheduleEntry> WeeklyScheduleEntries => Set<WeeklyScheduleEntry>();
    public DbSet<WorkoutSession> WorkoutSessions => Set<WorkoutSession>();
    public DbSet<WorkoutSessionExercise> WorkoutSessionExercises => Set<WorkoutSessionExercise>();
    public DbSet<WorkoutSet> WorkoutSets => Set<WorkoutSet>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).IsRequired().HasMaxLength(120);
            e.Property(x => x.Email).IsRequired().HasMaxLength(254);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.PasswordHash).IsRequired();
            e.Property(x => x.CreatedAt).IsRequired();
        });

        modelBuilder.Entity<UserProfile>(e =>
        {
            e.ToTable("user_profiles");
            e.HasKey(x => x.UserId);
            e.Property(x => x.WeightUnit).HasConversion<string>().HasMaxLength(10);
            e.Property(x => x.UpdatedAt).IsRequired();
            e.HasOne(x => x.User)
                .WithOne(x => x.Profile)
                .HasForeignKey<UserProfile>(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Exercise>(e =>
        {
            e.ToTable("exercises");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(120);
            e.Property(x => x.Source).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.PrimaryMuscleGroup).IsRequired().HasMaxLength(60);
            e.Property(x => x.SecondaryMuscleGroups).HasMaxLength(200);
            e.Property(x => x.Equipment).HasMaxLength(80);
            e.Property(x => x.Description).HasMaxLength(1000);
            e.Property(x => x.Instructions).HasMaxLength(2000);
            e.Property(x => x.CreatedAt).IsRequired();
            e.HasIndex(x => new { x.OwnerUserId, x.Name });
            e.HasIndex(x => x.Source);
            e.HasOne(x => x.OwnerUser)
                .WithMany(x => x.Exercises)
                .HasForeignKey(x => x.OwnerUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkoutPlan>(e =>
        {
            e.ToTable("workout_plans");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).IsRequired().HasMaxLength(120);
            e.Property(x => x.Description).HasMaxLength(1000);
            e.Property(x => x.CreatedAt).IsRequired();
            e.Property(x => x.UpdatedAt).IsRequired();
            e.HasIndex(x => x.UserId);
            e.HasOne(x => x.User)
                .WithMany(x => x.WorkoutPlans)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkoutPlanExercise>(e =>
        {
            e.ToTable("workout_plan_exercises");
            e.HasKey(x => x.Id);
            e.Property(x => x.PlannedReps).HasMaxLength(40);
            e.Property(x => x.Notes).HasMaxLength(500);
            e.HasIndex(x => new { x.WorkoutPlanId, x.Order }).IsUnique();
            e.HasOne(x => x.WorkoutPlan)
                .WithMany(x => x.Exercises)
                .HasForeignKey(x => x.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Exercise)
                .WithMany(x => x.PlanExercises)
                .HasForeignKey(x => x.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WeeklyScheduleEntry>(e =>
        {
            e.ToTable("weekly_schedule_entries");
            e.HasKey(x => x.Id);
            e.Property(x => x.DayOfWeek).HasConversion<int>();
            e.HasIndex(x => new { x.UserId, x.DayOfWeek }).IsUnique();
            e.HasOne(x => x.User)
                .WithMany(x => x.ScheduleEntries)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.WorkoutPlan)
                .WithMany(x => x.ScheduleEntries)
                .HasForeignKey(x => x.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkoutSession>(e =>
        {
            e.ToTable("workout_sessions");
            e.HasKey(x => x.Id);
            e.Property(x => x.WorkoutPlanNameSnapshot).IsRequired().HasMaxLength(120);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.StartedAt).IsRequired();
            e.Property(x => x.SessionNotes).HasMaxLength(2000);
            e.HasIndex(x => new { x.UserId, x.StartedAt });
            e.HasIndex(x => new { x.UserId, x.Status });
            e.HasIndex(x => x.UserId)
                .IsUnique()
                .HasFilter("\"Status\" IN ('InProgress','Paused')")
                .HasDatabaseName("IX_workout_sessions_active_per_user");
            e.HasOne(x => x.User)
                .WithMany(x => x.WorkoutSessions)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.WorkoutPlan)
                .WithMany(x => x.Sessions)
                .HasForeignKey(x => x.WorkoutPlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WorkoutSessionExercise>(e =>
        {
            e.ToTable("workout_session_exercises");
            e.HasKey(x => x.Id);
            e.Property(x => x.ExerciseNameSnapshot).IsRequired().HasMaxLength(120);
            e.Property(x => x.MuscleGroupSnapshot).HasMaxLength(60);
            e.Property(x => x.Notes).HasMaxLength(1000);
            e.HasIndex(x => new { x.WorkoutSessionId, x.Order }).IsUnique();
            e.HasOne(x => x.WorkoutSession)
                .WithMany(x => x.Exercises)
                .HasForeignKey(x => x.WorkoutSessionId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Exercise)
                .WithMany(x => x.SessionExercises)
                .HasForeignKey(x => x.ExerciseId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<WorkoutSet>(e =>
        {
            e.ToTable("workout_sets");
            e.HasKey(x => x.Id);
            e.Property(x => x.PlannedReps).HasMaxLength(40);
            e.Property(x => x.PlannedLoad).HasPrecision(10, 4);
            e.Property(x => x.Load).HasPrecision(10, 4);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Notes).HasMaxLength(500);
            e.HasIndex(x => new { x.WorkoutSessionExerciseId, x.Order }).IsUnique();
            e.HasOne(x => x.WorkoutSessionExercise)
                .WithMany(x => x.Sets)
                .HasForeignKey(x => x.WorkoutSessionExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
