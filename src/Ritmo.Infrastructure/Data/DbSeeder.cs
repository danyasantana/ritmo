using Microsoft.EntityFrameworkCore;
using Ritmo.Domain.Models;
using Ritmo.Infrastructure.Security;

namespace Ritmo.Infrastructure.Data;

public static class DbSeeder
{
    private static List<Exercise> BuildCatalog() =>
    [
        GlobalExercise("Supino reto com barra", "Peito", "Tríceps, ombros", "Barra", "Exercício básico para força e volume de peitoral.", "Deite no banco, pés firmes no chão, desça a barra com controle até o peito e empurre para cima."),
        GlobalExercise("Supino inclinado com halteres", "Peito", "Tríceps, ombros", "Halteres", "Foco na porção superior do peitoral.", "No banco inclinado, desça os halteres controlando a amplitude e suba contraindo o peitoral."),
        GlobalExercise("Crucifixo máquina", "Peito", "Ombros", "Máquina", "Isolamento de peitoral com trajetória guiada.", "Ajuste o banco, mantenha leve flexão de cotovelos e feche os braços em arco."),
        GlobalExercise("Remada curvada", "Costas", "Bíceps, lombar", "Barra", "Remada para espessura das costas.", "Incline o tronco, mantenha coluna neutra e puxe a barra em direção ao abdômen."),
        GlobalExercise("Puxada na frente", "Costas", "Bíceps", "Polia", "Desenvolve largura das costas.", "Puxe a barra em direção à parte alta do peito controlando a volta."),
        GlobalExercise("Remada unilateral com halter", "Costas", "Bíceps", "Halter", "Trabalho unilateral para dorsais.", "Apoie uma mão no banco, puxe o halter mantendo o cotovelo próximo ao corpo."),
        GlobalExercise("Agachamento livre", "Pernas", "Glúteos, core", "Barra", "Exercício base para membros inferiores.", "Desça com controle mantendo joelhos alinhados e suba estendendo quadris e joelhos."),
        GlobalExercise("Leg press 45°", "Pernas", "Glúteos", "Máquina", "Força de pernas com suporte.", "Posicione os pés na plataforma e empurre sem travar totalmente os joelhos."),
        GlobalExercise("Cadeira extensora", "Pernas", null, "Máquina", "Isolamento de quadríceps.", "Ajuste o apoio, estenda os joelhos até contrair o quadríceps e retorne controlando."),
        GlobalExercise("Mesa flexora", "Posterior", null, "Máquina", "Isolamento de posteriores de coxa.", "Ajuste o apoio, flexione os joelhos e retorne sem perder a tensão."),
        GlobalExercise("Elevação pélvica", "Glúteos", "Posterior", "Barra", "Fortalecimento de glúteos.", "Apoie as escápulas no banco, eleve o quadril contraindo glúteos no topo."),
        GlobalExercise("Desenvolvimento com halteres", "Ombros", "Tríceps", "Halteres", "Força e volume para deltoides.", "Com halteres na linha dos ombros, empurre para cima e desça com controle."),
        GlobalExercise("Elevação lateral", "Ombros", null, "Halteres", "Isolamento de deltoide lateral.", "Eleve os braços lateralmente até a linha dos ombros com controle."),
        GlobalExercise("Rosca direta", "Bíceps", null, "Barra", "Exercício básico para bíceps.", "Flexione os cotovelos mantendo-os próximos ao tronco e desça controlando."),
        GlobalExercise("Tríceps pulley", "Tríceps", null, "Polia", "Isolamento de tríceps.", "Com cotovelos fixos, estenda os braços para baixo e retorne sem perder tensão."),
        GlobalExercise("Prancha", "Core", null, "Peso corporal", "Estabilidade de core.", "Mantenha o corpo alinhado, abdômen contraído e respiração controlada.")
    ];

    public static async Task InitializeAsync(RitmoDbContext db, IPasswordHasher hasher, bool seedDemoUsers)
    {
        if (db.Database.IsRelational())
        {
            await ApplyMigrationsAsync(db);
        }

        await SeedCatalogAsync(db);

        if (seedDemoUsers)
        {
            await SeedDemoUsersAsync(db, hasher);
        }
    }

    public static Task ApplyMigrationsAsync(RitmoDbContext db) => db.Database.MigrateAsync();

    public static async Task SeedCatalogAsync(RitmoDbContext db)
    {
        var existing = await db.Exercises
            .Where(x => x.Source == ExerciseSource.Global)
            .Select(x => x.Name)
            .ToListAsync();

        var missing = BuildCatalog().Where(x => !existing.Contains(x.Name, StringComparer.OrdinalIgnoreCase)).ToList();
        if (missing.Count == 0) return;

        var now = DateTime.UtcNow;
        foreach (var exercise in missing)
        {
            exercise.CreatedAt = now;
        }

        db.Exercises.AddRange(missing);
        await db.SaveChangesAsync();
    }

    public static async Task SeedDemoUsersAsync(RitmoDbContext db, IPasswordHasher hasher)
    {
        if (await db.Users.AnyAsync()) return;

        var now = DateTime.UtcNow;

        var admin = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Admin Ritmo",
            Email = "admin@ritmo.app",
            PasswordHash = hasher.Hash("admin123"),
            CreatedAt = now
        };

        var dev = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Dev Ritmo",
            Email = "dev@ritmo.app",
            PasswordHash = hasher.Hash("dev123"),
            CreatedAt = now
        };

        db.Users.AddRange(admin, dev);

        db.UserProfiles.AddRange(
            new UserProfile { UserId = admin.Id, WeightUnit = WeightUnit.Kg, RestTimerSoundEnabled = true, RestTimerVibrationEnabled = true, UpdatedAt = now },
            new UserProfile { UserId = dev.Id, WeightUnit = WeightUnit.Kg, RestTimerSoundEnabled = true, RestTimerVibrationEnabled = true, UpdatedAt = now }
        );

        await db.SaveChangesAsync();
    }

    private static Exercise GlobalExercise(string name, string primary, string? secondary, string? equipment, string? description, string? instructions)
    {
        return new Exercise
        {
            Id = Guid.NewGuid(),
            OwnerUserId = null,
            Source = ExerciseSource.Global,
            Name = name,
            PrimaryMuscleGroup = primary,
            SecondaryMuscleGroups = secondary,
            Equipment = equipment,
            Description = description,
            Instructions = instructions,
            IsArchived = false,
            CreatedAt = DateTime.UtcNow
        };
    }
}
