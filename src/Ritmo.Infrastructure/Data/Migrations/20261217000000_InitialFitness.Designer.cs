using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Ritmo.Infrastructure.Data;

#nullable disable

namespace Ritmo.Infrastructure.Data.Migrations
{
    [DbContext(typeof(RitmoDbContext))]
    [Migration("20261217000000_InitialFitness")]
    partial class InitialFitness
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "8.0.31")
                .HasAnnotation("Relational:MaxIdentifierLength", 63);

            NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

            modelBuilder.Entity("Ritmo.Domain.Models.Exercise", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                    b.Property<DateTime>("CreatedAt").HasColumnType("timestamp with time zone");
                    b.Property<string>("Description").HasMaxLength(1000).HasColumnType("character varying(1000)");
                    b.Property<string>("Equipment").HasMaxLength(80).HasColumnType("character varying(80)");
                    b.Property<string>("Instructions").HasMaxLength(2000).HasColumnType("character varying(2000)");
                    b.Property<bool>("IsArchived").HasColumnType("boolean");
                    b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
                    b.Property<Guid?>("OwnerUserId").HasColumnType("uuid");
                    b.Property<string>("PrimaryMuscleGroup").IsRequired().HasMaxLength(60).HasColumnType("character varying(60)");
                    b.Property<string>("SecondaryMuscleGroups").HasMaxLength(200).HasColumnType("character varying(200)");
                    b.Property<string>("Source").IsRequired().HasMaxLength(20).HasColumnType("character varying(20)");
                    b.HasKey("Id");
                    b.HasIndex("OwnerUserId", "Name");
                    b.HasIndex("Source");
                    b.ToTable("exercises", (string)null);
                });

            modelBuilder.Entity("Ritmo.Domain.Models.User", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                    b.Property<DateTime>("CreatedAt").HasColumnType("timestamp with time zone");
                    b.Property<string>("Email").IsRequired().HasMaxLength(254).HasColumnType("character varying(254)");
                    b.Property<string>("FullName").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
                    b.Property<string>("PasswordHash").IsRequired().HasColumnType("text");
                    b.HasKey("Id");
                    b.HasIndex("Email").IsUnique();
                    b.ToTable("users", (string)null);
                });

            modelBuilder.Entity("Ritmo.Domain.Models.UserProfile", b =>
                {
                    b.Property<Guid>("UserId").HasColumnType("uuid");
                    b.Property<bool>("RestTimerSoundEnabled").HasColumnType("boolean");
                    b.Property<bool>("RestTimerVibrationEnabled").HasColumnType("boolean");
                    b.Property<DateTime>("UpdatedAt").HasColumnType("timestamp with time zone");
                    b.Property<string>("WeightUnit").IsRequired().HasMaxLength(10).HasColumnType("character varying(10)");
                    b.HasKey("UserId");
                    b.ToTable("user_profiles", (string)null);
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WeeklyScheduleEntry", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                    b.Property<int>("DayOfWeek").HasColumnType("integer");
                    b.Property<Guid>("UserId").HasColumnType("uuid");
                    b.Property<Guid>("WorkoutPlanId").HasColumnType("uuid");
                    b.HasKey("Id");
                    b.HasIndex("WorkoutPlanId");
                    b.HasIndex("UserId", "DayOfWeek").IsUnique();
                    b.ToTable("weekly_schedule_entries", (string)null);
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutPlan", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                    b.Property<DateTime>("CreatedAt").HasColumnType("timestamp with time zone");
                    b.Property<string>("Description").HasMaxLength(1000).HasColumnType("character varying(1000)");
                    b.Property<bool>("IsArchived").HasColumnType("boolean");
                    b.Property<string>("Name").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
                    b.Property<DateTime>("UpdatedAt").HasColumnType("timestamp with time zone");
                    b.Property<Guid>("UserId").HasColumnType("uuid");
                    b.HasKey("Id");
                    b.HasIndex("UserId");
                    b.ToTable("workout_plans", (string)null);
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutPlanExercise", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                    b.Property<Guid>("ExerciseId").HasColumnType("uuid");
                    b.Property<string>("Notes").HasMaxLength(500).HasColumnType("character varying(500)");
                    b.Property<int>("Order").HasColumnType("integer");
                    b.Property<string>("PlannedReps").HasMaxLength(40).HasColumnType("character varying(40)");
                    b.Property<int>("PlannedSets").HasColumnType("integer");
                    b.Property<int?>("RestSeconds").HasColumnType("integer");
                    b.Property<Guid>("WorkoutPlanId").HasColumnType("uuid");
                    b.HasKey("Id");
                    b.HasIndex("ExerciseId");
                    b.HasIndex("WorkoutPlanId", "Order").IsUnique();
                    b.ToTable("workout_plan_exercises", (string)null);
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutSession", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                    b.Property<int?>("DurationSeconds").HasColumnType("integer");
                    b.Property<DateTime?>("FinishedAt").HasColumnType("timestamp with time zone");
                    b.Property<string>("SessionNotes").HasMaxLength(2000).HasColumnType("character varying(2000)");
                    b.Property<DateTime>("StartedAt").HasColumnType("timestamp with time zone");
                    b.Property<string>("Status").IsRequired().HasMaxLength(20).HasColumnType("character varying(20)");
                    b.Property<Guid>("UserId").HasColumnType("uuid");
                    b.Property<Guid>("WorkoutPlanId").HasColumnType("uuid");
                    b.Property<string>("WorkoutPlanNameSnapshot").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
                    b.HasKey("Id");
                    b.HasIndex("WorkoutPlanId");
                    b.HasIndex("UserId", "StartedAt");
                    b.HasIndex("UserId", "Status");
                    b.ToTable("workout_sessions", (string)null);
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutSessionExercise", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                    b.Property<Guid?>("ExerciseId").HasColumnType("uuid");
                    b.Property<string>("ExerciseNameSnapshot").IsRequired().HasMaxLength(120).HasColumnType("character varying(120)");
                    b.Property<string>("MuscleGroupSnapshot").HasMaxLength(60).HasColumnType("character varying(60)");
                    b.Property<string>("Notes").HasMaxLength(1000).HasColumnType("character varying(1000)");
                    b.Property<int>("Order").HasColumnType("integer");
                    b.Property<Guid>("WorkoutSessionId").HasColumnType("uuid");
                    b.HasKey("Id");
                    b.HasIndex("ExerciseId");
                    b.HasIndex("WorkoutSessionId", "Order").IsUnique();
                    b.ToTable("workout_session_exercises", (string)null);
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutSet", b =>
                {
                    b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uuid");
                    b.Property<decimal?>("Load").HasPrecision(10, 2).HasColumnType("numeric(10,2)");
                    b.Property<string>("Notes").HasMaxLength(500).HasColumnType("character varying(500)");
                    b.Property<int>("Order").HasColumnType("integer");
                    b.Property<decimal?>("PlannedLoad").HasPrecision(10, 2).HasColumnType("numeric(10,2)");
                    b.Property<string>("PlannedReps").HasMaxLength(40).HasColumnType("character varying(40)");
                    b.Property<int?>("Reps").HasColumnType("integer");
                    b.Property<string>("Status").IsRequired().HasMaxLength(20).HasColumnType("character varying(20)");
                    b.Property<Guid>("WorkoutSessionExerciseId").HasColumnType("uuid");
                    b.HasKey("Id");
                    b.HasIndex("WorkoutSessionExerciseId", "Order").IsUnique();
                    b.ToTable("workout_sets", (string)null);
                });

            modelBuilder.Entity("Ritmo.Domain.Models.Exercise", b =>
                {
                    b.HasOne("Ritmo.Domain.Models.User", "OwnerUser").WithMany("Exercises").HasForeignKey("OwnerUserId").OnDelete(DeleteBehavior.Cascade);
                    b.Navigation("OwnerUser");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.UserProfile", b =>
                {
                    b.HasOne("Ritmo.Domain.Models.User", "User").WithOne("Profile").HasForeignKey("Ritmo.Domain.Models.UserProfile", "UserId").OnDelete(DeleteBehavior.Cascade).IsRequired();
                    b.Navigation("User");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WeeklyScheduleEntry", b =>
                {
                    b.HasOne("Ritmo.Domain.Models.User", "User").WithMany("ScheduleEntries").HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade).IsRequired();
                    b.HasOne("Ritmo.Domain.Models.WorkoutPlan", "WorkoutPlan").WithMany("ScheduleEntries").HasForeignKey("WorkoutPlanId").OnDelete(DeleteBehavior.Cascade).IsRequired();
                    b.Navigation("User");
                    b.Navigation("WorkoutPlan");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutPlan", b =>
                {
                    b.HasOne("Ritmo.Domain.Models.User", "User").WithMany("WorkoutPlans").HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade).IsRequired();
                    b.Navigation("User");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutPlanExercise", b =>
                {
                    b.HasOne("Ritmo.Domain.Models.Exercise", "Exercise").WithMany("PlanExercises").HasForeignKey("ExerciseId").OnDelete(DeleteBehavior.Restrict).IsRequired();
                    b.HasOne("Ritmo.Domain.Models.WorkoutPlan", "WorkoutPlan").WithMany("Exercises").HasForeignKey("WorkoutPlanId").OnDelete(DeleteBehavior.Cascade).IsRequired();
                    b.Navigation("Exercise");
                    b.Navigation("WorkoutPlan");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutSession", b =>
                {
                    b.HasOne("Ritmo.Domain.Models.User", "User").WithMany("WorkoutSessions").HasForeignKey("UserId").OnDelete(DeleteBehavior.Cascade).IsRequired();
                    b.HasOne("Ritmo.Domain.Models.WorkoutPlan", "WorkoutPlan").WithMany("Sessions").HasForeignKey("WorkoutPlanId").OnDelete(DeleteBehavior.Restrict).IsRequired();
                    b.Navigation("User");
                    b.Navigation("WorkoutPlan");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutSessionExercise", b =>
                {
                    b.HasOne("Ritmo.Domain.Models.Exercise", "Exercise").WithMany("SessionExercises").HasForeignKey("ExerciseId").OnDelete(DeleteBehavior.SetNull);
                    b.HasOne("Ritmo.Domain.Models.WorkoutSession", "WorkoutSession").WithMany("Exercises").HasForeignKey("WorkoutSessionId").OnDelete(DeleteBehavior.Cascade).IsRequired();
                    b.Navigation("Exercise");
                    b.Navigation("WorkoutSession");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutSet", b =>
                {
                    b.HasOne("Ritmo.Domain.Models.WorkoutSessionExercise", "WorkoutSessionExercise").WithMany("Sets").HasForeignKey("WorkoutSessionExerciseId").OnDelete(DeleteBehavior.Cascade).IsRequired();
                    b.Navigation("WorkoutSessionExercise");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.Exercise", b =>
                {
                    b.Navigation("PlanExercises");
                    b.Navigation("SessionExercises");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.User", b =>
                {
                    b.Navigation("Exercises");
                    b.Navigation("Profile");
                    b.Navigation("ScheduleEntries");
                    b.Navigation("WorkoutPlans");
                    b.Navigation("WorkoutSessions");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutPlan", b =>
                {
                    b.Navigation("Exercises");
                    b.Navigation("ScheduleEntries");
                    b.Navigation("Sessions");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutSession", b =>
                {
                    b.Navigation("Exercises");
                });

            modelBuilder.Entity("Ritmo.Domain.Models.WorkoutSessionExercise", b =>
                {
                    b.Navigation("Sets");
                });
#pragma warning restore 612, 618
        }
    }
}
