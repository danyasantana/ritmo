using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ritmo.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class SessionPauseAndRest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PausedAt",
                table: "workout_sessions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PausedDurationSeconds",
                table: "workout_sessions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RestSeconds",
                table: "workout_session_exercises",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql(
                "CREATE UNIQUE INDEX \"IX_workout_sessions_active_per_user\" ON \"workout_sessions\" (\"UserId\") WHERE \"Status\" IN ('InProgress', 'Paused');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS \"IX_workout_sessions_active_per_user\";");

            migrationBuilder.DropColumn(
                name: "PausedAt",
                table: "workout_sessions");

            migrationBuilder.DropColumn(
                name: "PausedDurationSeconds",
                table: "workout_sessions");

            migrationBuilder.DropColumn(
                name: "RestSeconds",
                table: "workout_session_exercises");
        }
    }
}
