using System.Net;
using System.Net.Http.Headers;

namespace Ritmo.Api.Tests;

public class ValidationTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public ValidationTests(ApiFactory factory)
    {
        _factory = factory;
        factory.EnsureSeeded();
    }

    [Fact]
    public async Task Register_RejectsShortPassword_InvalidEmail_AndLongName()
    {
        using var client = _factory.CreateClient();

        var (shortPassword, _) = await ApiTestHelpers.PostJson(client, "/api/auth/register", new
        {
            fullName = "Usuário",
            email = $"curta_{Guid.NewGuid():N}@ritmo.app",
            password = "a"
        });
        Assert.Equal(HttpStatusCode.BadRequest, shortPassword);

        var (invalidEmail, _) = await ApiTestHelpers.PostJson(client, "/api/auth/register", new
        {
            fullName = "Usuário",
            email = "sem-formato",
            password = "senha123"
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalidEmail);

        var (longName, _) = await ApiTestHelpers.PostJson(client, "/api/auth/register", new
        {
            fullName = new string('A', 121),
            email = $"nome_{Guid.NewGuid():N}@ritmo.app",
            password = "senha123"
        });
        Assert.Equal(HttpStatusCode.BadRequest, longName);
    }

    [Fact]
    public async Task Login_RejectsInvalidEmail_AndOverlongPassword()
    {
        using var client = _factory.CreateClient();

        var (invalidEmail, _) = await ApiTestHelpers.PostJson(client, "/api/auth/login", new
        {
            email = "invalido",
            password = "senha123"
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalidEmail);

        var (longPassword, _) = await ApiTestHelpers.PostJson(client, "/api/auth/login", new
        {
            email = "admin@ritmo.app",
            password = new string('x', 101)
        });
        Assert.Equal(HttpStatusCode.BadRequest, longPassword);
    }

    [Fact]
    public async Task Exercise_AndPlan_RejectOverlongFields()
    {
        using var client = await CreateAuthenticatedClient();

        var (longName, _) = await ApiTestHelpers.PostJson(client, "/api/exercises", new
        {
            name = new string('E', 121),
            primaryMuscleGroup = "Peito"
        });
        Assert.Equal(HttpStatusCode.BadRequest, longName);

        var (longInstructions, _) = await ApiTestHelpers.PostJson(client, "/api/exercises", new
        {
            name = "Exercício válido",
            primaryMuscleGroup = "Peito",
            instructions = new string('I', 2001)
        });
        Assert.Equal(HttpStatusCode.BadRequest, longInstructions);

        var (_, exercise) = await ApiTestHelpers.PostJson(client, "/api/exercises", new
        {
            name = "Exercício base",
            primaryMuscleGroup = "Peito"
        });
        var exerciseId = exercise.GetProperty("id").GetGuid();

        var (longPlanName, _) = await ApiTestHelpers.PostJson(client, "/api/workout-plans", new
        {
            name = new string('P', 121),
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 1, plannedReps = "10", restSeconds = 60, notes = "" } }
        });
        Assert.Equal(HttpStatusCode.BadRequest, longPlanName);

        var (longNotes, _) = await ApiTestHelpers.PostJson(client, "/api/workout-plans", new
        {
            name = "Ficha válida",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 1, plannedReps = "10", restSeconds = 60, notes = new string('N', 501) } }
        });
        Assert.Equal(HttpStatusCode.BadRequest, longNotes);
    }

    [Fact]
    public async Task SessionNotes_AndDuplicate_RespectDatabaseLimits()
    {
        using var client = await CreateAuthenticatedClient();

        var (_, exercise) = await ApiTestHelpers.PostJson(client, "/api/exercises", new
        {
            name = new string('X', 120),
            primaryMuscleGroup = "Peito"
        });
        var exerciseId = exercise.GetProperty("id").GetGuid();

        var (_, plan) = await ApiTestHelpers.PostJson(client, "/api/workout-plans", new
        {
            name = new string('P', 120),
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 1, plannedReps = "10", restSeconds = 60, notes = "" } }
        });
        var planId = plan.GetProperty("id").GetGuid();

        var (duplicateStatus, duplicate) = await ApiTestHelpers.PostJson(client, $"/api/workout-plans/{planId}/duplicate", new { });
        Assert.Equal(HttpStatusCode.Created, duplicateStatus);
        Assert.True(duplicate.GetProperty("name").GetString()!.Length <= 120);

        var (_, start) = await ApiTestHelpers.PostJson(client, "/api/workout-sessions", new { workoutPlanId = planId });
        var sessionId = start.GetProperty("id").GetGuid();

        var (longNotes, _) = await ApiTestHelpers.PutJson(client, $"/api/workout-sessions/{sessionId}", new
        {
            sessionNotes = new string('O', 2001)
        });
        Assert.Equal(HttpStatusCode.BadRequest, longNotes);
    }

    [Fact]
    public async Task LoadIsStoredCanonicalInKg_AndDisplayedInProfileUnit()
    {
        using var client = await CreateAuthenticatedClient();

        var (_, exercise) = await ApiTestHelpers.PostJson(client, "/api/exercises", new
        {
            name = "Supino unidade",
            primaryMuscleGroup = "Peito"
        });
        var exerciseId = exercise.GetProperty("id").GetGuid();
        var (_, plan) = await ApiTestHelpers.PostJson(client, "/api/workout-plans", new
        {
            name = "Ficha unidade",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 1, plannedReps = "10", restSeconds = 60, notes = "" } }
        });
        var planId = plan.GetProperty("id").GetGuid();
        var (_, start) = await ApiTestHelpers.PostJson(client, "/api/workout-sessions", new { workoutPlanId = planId });
        var sessionId = start.GetProperty("id").GetGuid();
        var sessionExerciseId = start.GetProperty("exercises")[0].GetProperty("id").GetGuid();
        var setId = start.GetProperty("exercises")[0].GetProperty("sets")[0].GetProperty("id").GetGuid();

        Assert.Equal(HttpStatusCode.OK, (await ApiTestHelpers.PutJson(client, "/api/profile", new
        {
            fullName = "Validação",
            weightUnit = "lb",
            restTimerSoundEnabled = true,
            restTimerVibrationEnabled = true
        })).Status);

        await ApiTestHelpers.PutJson(client, $"/api/workout-sessions/{sessionId}/exercises/{sessionExerciseId}/sets", new
        {
            notes = "",
            sets = new[] { new { id = setId, reps = 10, load = 100.0, status = "Completed", notes = "" } }
        });
        Assert.Equal(HttpStatusCode.OK, (await ApiTestHelpers.PostJson(client, $"/api/workout-sessions/{sessionId}/finish", new { sessionNotes = "" })).Status);

        var (_, history) = await ApiTestHelpers.GetJson(client, "/api/history");
        var volumeLb = history.GetProperty("items")[0].GetProperty("totalVolume").GetDecimal();
        Assert.Equal(1000m, volumeLb);

        Assert.Equal(HttpStatusCode.OK, (await ApiTestHelpers.PutJson(client, "/api/profile", new
        {
            fullName = "Validação",
            weightUnit = "kg",
            restTimerSoundEnabled = true,
            restTimerVibrationEnabled = true
        })).Status);

        var (_, historyKg) = await ApiTestHelpers.GetJson(client, "/api/history");
        var volumeKg = historyKg.GetProperty("items")[0].GetProperty("totalVolume").GetDecimal();
        Assert.Equal(453.59m, volumeKg);

        var (_, detailKg) = await ApiTestHelpers.GetJson(client, $"/api/workout-sessions/{sessionId}");
        Assert.Equal(45.3592m, detailKg.GetProperty("exercises")[0].GetProperty("sets")[0].GetProperty("load").GetDecimal());
    }

    [Fact]
    public async Task LbRoundTrip_PreservesReportedValues_ThroughApi()
    {
        using var client = await CreateAuthenticatedClient();
        Assert.Equal(HttpStatusCode.OK, (await ApiTestHelpers.PutJson(client, "/api/profile", new
        {
            fullName = "Validação",
            weightUnit = "lb",
            restTimerSoundEnabled = true,
            restTimerVibrationEnabled = true
        })).Status);

        var (_, exercise) = await ApiTestHelpers.PostJson(client, "/api/exercises", new
        {
            name = "Supino lb",
            primaryMuscleGroup = "Peito"
        });
        var exerciseId = exercise.GetProperty("id").GetGuid();
        var (_, plan) = await ApiTestHelpers.PostJson(client, "/api/workout-plans", new
        {
            name = "Ficha lb",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 2, plannedReps = "10", restSeconds = 60, notes = "" } }
        });
        var (_, start) = await ApiTestHelpers.PostJson(client, "/api/workout-sessions", new { workoutPlanId = plan.GetProperty("id").GetGuid() });
        var sessionId = start.GetProperty("id").GetGuid();
        var sessionExerciseId = start.GetProperty("exercises")[0].GetProperty("id").GetGuid();
        var setIds = start.GetProperty("exercises")[0].GetProperty("sets").EnumerateArray().Select(s => s.GetProperty("id").GetGuid()).ToArray();

        await ApiTestHelpers.PutJson(client, $"/api/workout-sessions/{sessionId}/exercises/{sessionExerciseId}/sets", new
        {
            notes = "",
            sets = new[]
            {
                new { id = setIds[0], reps = 10, load = 135.0, status = "Completed", notes = "" },
                new { id = setIds[1], reps = 10, load = 10.0, status = "Completed", notes = "" }
            }
        });
        Assert.Equal(HttpStatusCode.OK, (await ApiTestHelpers.PostJson(client, $"/api/workout-sessions/{sessionId}/finish", new { sessionNotes = "" })).Status);

        var (_, detail) = await ApiTestHelpers.GetJson(client, $"/api/workout-sessions/{sessionId}");
        var loads = detail.GetProperty("exercises")[0].GetProperty("sets").EnumerateArray()
            .Select(s => s.GetProperty("load").GetDecimal()).ToArray();
        Assert.Equal(135m, loads[0]);
        Assert.Equal(10m, loads[1]);

        var (_, history) = await ApiTestHelpers.GetJson(client, "/api/history");
        Assert.Equal(1450m, history.GetProperty("items")[0].GetProperty("totalVolume").GetDecimal());

        var (_, exerciseHistory) = await ApiTestHelpers.GetJson(client, $"/api/progress/exercises/{exerciseId}");
        Assert.Equal(135m, exerciseHistory.GetProperty("bestLoad").GetDecimal());
        Assert.Equal(1450m, exerciseHistory.GetProperty("totalVolume").GetDecimal());
    }

    private async Task<HttpClient> CreateAuthenticatedClient()
    {
        var client = _factory.CreateClient();
        var (status, body) = await ApiTestHelpers.PostJson(client, "/api/auth/register", new
        {
            fullName = "Validação",
            email = $"val_{Guid.NewGuid():N}@ritmo.app",
            password = "senha123"
        });
        Assert.Equal(HttpStatusCode.OK, status);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.GetProperty("token").GetString());
        return client;
    }
}
