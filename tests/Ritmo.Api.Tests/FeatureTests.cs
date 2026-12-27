using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Ritmo.Api.Tests;

public class FeatureTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public FeatureTests(ApiFactory factory)
    {
        _factory = factory;
        factory.EnsureSeeded();
    }

    [Fact]
    public async Task UserIsolation_PreventsAccessingOtherUsersData()
    {
        using var alice = await CreateAuthenticatedClient();
        using var bob = await CreateAuthenticatedClient();

        var (_, exercise) = await ApiTestHelpers.PostJson(alice, "/api/exercises", new { name = "Exercício da Alice", primaryMuscleGroup = "Peito", equipment = "Barra" });
        var exerciseId = exercise.GetProperty("id").GetGuid();

        var (_, plan) = await ApiTestHelpers.PostJson(alice, "/api/workout-plans", new
        {
            name = "Ficha da Alice",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 1, plannedReps = "10", restSeconds = 60, notes = "" } }
        });
        var planId = plan.GetProperty("id").GetGuid();

        var (_, session) = await ApiTestHelpers.PostJson(alice, "/api/workout-sessions", new { workoutPlanId = planId });
        var sessionId = session.GetProperty("id").GetGuid();

        Assert.Equal(HttpStatusCode.NotFound, (await ApiTestHelpers.GetJson(bob, $"/api/workout-plans/{planId}")).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await ApiTestHelpers.GetJson(bob, $"/api/workout-sessions/{sessionId}")).Status);
        Assert.Equal(HttpStatusCode.NotFound, (await ApiTestHelpers.GetJson(bob, $"/api/exercises/{exerciseId}")).Status);

        var (_, bobPlans) = await ApiTestHelpers.GetJson(bob, "/api/workout-plans");
        Assert.Equal(0, bobPlans.GetArrayLength());

        var (_, bobSessions) = await ApiTestHelpers.GetJson(bob, "/api/workout-sessions");
        Assert.Equal(0, bobSessions.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task SessionSnapshot_RemainsUnchanged_WhenPlanIsEditedOrArchived()
    {
        using var client = await CreateAuthenticatedClient();

        var (_, exercise) = await ApiTestHelpers.PostJson(client, "/api/exercises", new { name = "Supino snapshot", primaryMuscleGroup = "Peito", equipment = "Barra" });
        var exerciseId = exercise.GetProperty("id").GetGuid();
        var (_, plan) = await ApiTestHelpers.PostJson(client, "/api/workout-plans", new
        {
            name = "Ficha original",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 2, plannedReps = "10", restSeconds = 90, notes = "original" } }
        });
        var planId = plan.GetProperty("id").GetGuid();

        var (_, start) = await ApiTestHelpers.PostJson(client, "/api/workout-sessions", new { workoutPlanId = planId });
        Assert.Equal("90", start.GetProperty("exercises")[0].GetProperty("restSeconds").GetInt32().ToString());
        var sessionId = start.GetProperty("id").GetGuid();
        var sessionExerciseId = start.GetProperty("exercises")[0].GetProperty("id").GetGuid();
        var setId = start.GetProperty("exercises")[0].GetProperty("sets")[0].GetProperty("id").GetGuid();

        await ApiTestHelpers.PutJson(client, $"/api/workout-plans/{planId}", new
        {
            name = "Ficha alterada",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 4, plannedReps = "5", restSeconds = 30, notes = "nova" } }
        });
        Assert.Equal(HttpStatusCode.NoContent, (await ApiTestHelpers.PostJson(client, $"/api/workout-plans/{planId}/archive", new { })).Status);

        var (_, session) = await ApiTestHelpers.GetJson(client, $"/api/workout-sessions/{sessionId}");
        Assert.Equal("Ficha original", session.GetProperty("workoutPlanName").GetString());
        var sessionExercise = session.GetProperty("exercises")[0];
        Assert.Equal(2, sessionExercise.GetProperty("sets").GetArrayLength());
        Assert.Equal(90, sessionExercise.GetProperty("restSeconds").GetInt32());
        Assert.Equal("original", sessionExercise.GetProperty("notes").GetString());

        await ApiTestHelpers.PutJson(client, $"/api/workout-sessions/{sessionId}/exercises/{sessionExerciseId}/sets", new
        {
            notes = "",
            sets = new[] { new { id = setId, reps = 10, load = 40.0, status = "Completed", notes = "" } }
        });
        Assert.Equal(HttpStatusCode.OK, (await ApiTestHelpers.PostJson(client, $"/api/workout-sessions/{sessionId}/finish", new { sessionNotes = "" })).Status);

        var (_, history) = await ApiTestHelpers.GetJson(client, $"/api/history?page=1&pageSize=10");
        var historicalSession = history.GetProperty("items")[0];
        Assert.Equal("Ficha original", historicalSession.GetProperty("workoutPlanName").GetString());
        Assert.Equal(400m, historicalSession.GetProperty("totalVolume").GetDecimal());
    }

    [Fact]
    public async Task PlanDuplicate_ArchiveClearsSchedule_AndUnarchiveRestores()
    {
        using var client = await CreateAuthenticatedClient();

        var (_, exercise) = await ApiTestHelpers.PostJson(client, "/api/exercises", new { name = "Remada teste", primaryMuscleGroup = "Costas", equipment = "Barra" });
        var exerciseId = exercise.GetProperty("id").GetGuid();
        var (_, plan) = await ApiTestHelpers.PostJson(client, "/api/workout-plans", new
        {
            name = "Ficha A",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 3, plannedReps = "12", restSeconds = 60, notes = "" } }
        });
        var planId = plan.GetProperty("id").GetGuid();

        await ApiTestHelpers.PutJson(client, "/api/schedule", new { entries = new[] { new { dayOfWeek = 2, workoutPlanId = planId } } });

        var (duplicateStatus, copy) = await ApiTestHelpers.PostJson(client, $"/api/workout-plans/{planId}/duplicate", new { });
        Assert.Equal(HttpStatusCode.Created, duplicateStatus);
        Assert.Equal("Ficha A (cópia)", copy.GetProperty("name").GetString());
        Assert.Equal(1, copy.GetProperty("exercises").GetArrayLength());

        Assert.Equal(HttpStatusCode.NoContent, (await ApiTestHelpers.PostJson(client, $"/api/workout-plans/{planId}/archive", new { })).Status);
        var (_, schedule) = await ApiTestHelpers.GetJson(client, "/api/schedule");
        Assert.Null(schedule[2].GetProperty("workoutPlanId").GetString());

        var (_, archivedPlans) = await ApiTestHelpers.GetJson(client, "/api/workout-plans?includeArchived=true");
        Assert.Contains(archivedPlans.EnumerateArray(), p => p.GetProperty("id").GetGuid() == planId && p.GetProperty("isArchived").GetBoolean());

        Assert.Equal(HttpStatusCode.NoContent, (await ApiTestHelpers.PostJson(client, $"/api/workout-plans/{planId}/unarchive", new { })).Status);
        var (_, activePlans) = await ApiTestHelpers.GetJson(client, "/api/workout-plans");
        Assert.Contains(activePlans.EnumerateArray(), p => p.GetProperty("id").GetGuid() == planId);
    }

    [Fact]
    public async Task ExerciseFilters_AndArchiveUnarchive_Work()
    {
        using var client = await CreateAuthenticatedClient();

        var (_, barra) = await ApiTestHelpers.PostJson(client, "/api/exercises", new { name = "Barra filtro", primaryMuscleGroup = "Peito", equipment = "Barra" });
        var barraId = barra.GetProperty("id").GetGuid();
        var (_, halter) = await ApiTestHelpers.PostJson(client, "/api/exercises", new { name = "Halter filtro", primaryMuscleGroup = "Peito", equipment = "Halter" });
        var halterId = halter.GetProperty("id").GetGuid();

        var (_, byEquipment) = await ApiTestHelpers.GetJson(client, "/api/exercises?equipment=Barra");
        Assert.Contains(byEquipment.EnumerateArray(), e => e.GetProperty("id").GetGuid() == barraId);
        Assert.DoesNotContain(byEquipment.EnumerateArray(), e => e.GetProperty("id").GetGuid() == halterId);

        var (_, byMuscle) = await ApiTestHelpers.GetJson(client, "/api/exercises?muscleGroup=Peito&search=Barra");
        Assert.Contains(byMuscle.EnumerateArray(), e => e.GetProperty("id").GetGuid() == barraId);

        Assert.Equal(HttpStatusCode.NoContent, (await ApiTestHelpers.PostJson(client, $"/api/exercises/{barraId}/archive", new { })).Status);
        var (_, defaultList) = await ApiTestHelpers.GetJson(client, "/api/exercises");
        Assert.DoesNotContain(defaultList.EnumerateArray(), e => e.GetProperty("id").GetGuid() == barraId);

        Assert.Equal(HttpStatusCode.NoContent, (await ApiTestHelpers.PostJson(client, $"/api/exercises/{barraId}/unarchive", new { })).Status);
        var (_, restoredList) = await ApiTestHelpers.GetJson(client, "/api/exercises");
        Assert.Contains(restoredList.EnumerateArray(), e => e.GetProperty("id").GetGuid() == barraId);
    }

    [Fact]
    public async Task PauseResume_LastRecord_AndSessionPagination_Work()
    {
        using var client = await CreateAuthenticatedClient();

        var (_, exercise) = await ApiTestHelpers.PostJson(client, "/api/exercises", new { name = "Agachamento histórico", primaryMuscleGroup = "Pernas" });
        var exerciseId = exercise.GetProperty("id").GetGuid();
        var (_, plan) = await ApiTestHelpers.PostJson(client, "/api/workout-plans", new
        {
            name = "Ficha pernas",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 1, plannedReps = "10", restSeconds = 120, notes = "" } }
        });
        var planId = plan.GetProperty("id").GetGuid();

        var (_, firstStart) = await ApiTestHelpers.PostJson(client, "/api/workout-sessions", new { workoutPlanId = planId });
        var firstExerciseId = firstStart.GetProperty("exercises")[0].GetProperty("id").GetGuid();
        var firstSetId = firstStart.GetProperty("exercises")[0].GetProperty("sets")[0].GetProperty("id").GetGuid();
        var firstSessionId = firstStart.GetProperty("id").GetGuid();

        Assert.Equal(HttpStatusCode.OK, (await ApiTestHelpers.PostJson(client, $"/api/workout-sessions/{firstSessionId}/pause", new { })).Status);
        var (_, activePaused) = await ApiTestHelpers.GetJson(client, "/api/workout-sessions/active");
        Assert.Equal("Paused", activePaused.GetProperty("status").GetString());
        Assert.True(activePaused.GetProperty("pausedAt").GetDateTime() > DateTime.MinValue);

        var (pauseConflict, _) = await ApiTestHelpers.PostJson(client, "/api/workout-sessions", new { workoutPlanId = planId });
        Assert.Equal(HttpStatusCode.Conflict, pauseConflict);

        var (_, resumed) = await ApiTestHelpers.PostJson(client, $"/api/workout-sessions/{firstSessionId}/resume", new { });
        Assert.Equal("InProgress", resumed.GetProperty("status").GetString());
        Assert.True(resumed.GetProperty("elapsedSeconds").GetInt32() >= 0);

        await ApiTestHelpers.PutJson(client, $"/api/workout-sessions/{firstSessionId}/exercises/{firstExerciseId}/sets", new
        {
            notes = "",
            sets = new[] { new { id = firstSetId, reps = 12, load = 50.0, status = "Completed", notes = "" } }
        });
        Assert.Equal(HttpStatusCode.OK, (await ApiTestHelpers.PostJson(client, $"/api/workout-sessions/{firstSessionId}/finish", new { sessionNotes = "" })).Status);

        var (_, secondStart) = await ApiTestHelpers.PostJson(client, "/api/workout-sessions", new { workoutPlanId = planId });
        var secondSessionId = secondStart.GetProperty("id").GetGuid();
        var secondExerciseId = secondStart.GetProperty("exercises")[0].GetProperty("id").GetGuid();

        var (lastStatus, lastRecord) = await ApiTestHelpers.GetJson(client, $"/api/workout-sessions/{secondSessionId}/exercises/{secondExerciseId}/last-record");
        Assert.Equal(HttpStatusCode.OK, lastStatus);
        Assert.Equal(12, lastRecord.GetProperty("sets")[0].GetProperty("reps").GetInt32());
        Assert.Equal(50m, lastRecord.GetProperty("sets")[0].GetProperty("load").GetDecimal());

        Assert.Equal(HttpStatusCode.OK, (await ApiTestHelpers.PostJson(client, $"/api/workout-sessions/{secondSessionId}/cancel", new { })).Status);

        var (_, page) = await ApiTestHelpers.GetJson(client, "/api/workout-sessions?page=1&pageSize=1");
        Assert.Equal(2, page.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, page.GetProperty("totalPages").GetInt32());
        Assert.Equal(1, page.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task SessionValidation_ReturnsBadRequest_ForInvalidInputs()
    {
        using var client = await CreateAuthenticatedClient();

        var (_, exercise) = await ApiTestHelpers.PostJson(client, "/api/exercises", new { name = "Validação", primaryMuscleGroup = "Core" });
        var exerciseId = exercise.GetProperty("id").GetGuid();
        var (_, plan) = await ApiTestHelpers.PostJson(client, "/api/workout-plans", new
        {
            name = "Ficha validação",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 1, plannedReps = "10", restSeconds = 60, notes = "" } }
        });
        var (_, start) = await ApiTestHelpers.PostJson(client, "/api/workout-sessions", new { workoutPlanId = plan.GetProperty("id").GetGuid() });
        var sessionId = start.GetProperty("id").GetGuid();
        var exerciseSessionId = start.GetProperty("exercises")[0].GetProperty("id").GetGuid();
        var setId = start.GetProperty("exercises")[0].GetProperty("sets")[0].GetProperty("id").GetGuid();

        var (badStatus, _) = await ApiTestHelpers.PutJson(client, $"/api/workout-sessions/{sessionId}/exercises/{exerciseSessionId}/sets", new
        {
            notes = "",
            sets = new[] { new { id = setId, reps = 10, load = 10.0, status = "Invalido", notes = "" } }
        });
        Assert.Equal(HttpStatusCode.BadRequest, badStatus);

        var (negativeReps, _) = await ApiTestHelpers.PutJson(client, $"/api/workout-sessions/{sessionId}/exercises/{exerciseSessionId}/sets", new
        {
            notes = "",
            sets = new[] { new { id = setId, reps = -1, load = 10.0, status = "Completed", notes = "" } }
        });
        Assert.Equal(HttpStatusCode.BadRequest, negativeReps);

        var (missingEmail, _) = await ApiTestHelpers.PostJson(client, "/api/auth/login", new { password = "senha123" });
        Assert.Equal(HttpStatusCode.BadRequest, missingEmail);
    }

    [Fact]
    public async Task ChangePassword_AndDeleteAccount_Work()
    {
        using var client = await CreateAuthenticatedClient();
        var (_, me) = await ApiTestHelpers.GetJson(client, "/api/auth/me");
        var email = me.GetProperty("email").GetString()!;

        Assert.Equal(HttpStatusCode.BadRequest, (await ApiTestHelpers.PutJson(client, "/api/auth/password", new { currentPassword = "errada", newPassword = "novasenha123" })).Status);
        Assert.Equal(HttpStatusCode.NoContent, (await ApiTestHelpers.PutJson(client, "/api/auth/password", new { currentPassword = "senha123", newPassword = "novasenha123" })).Status);

        var (_, exercise) = await ApiTestHelpers.PostJson(client, "/api/exercises", new { name = "Exercício para apagar", primaryMuscleGroup = "Core" });
        var exerciseId = exercise.GetProperty("id").GetGuid();
        var (_, plan) = await ApiTestHelpers.PostJson(client, "/api/workout-plans", new
        {
            name = "Ficha para apagar",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 1, plannedReps = "10", restSeconds = 60, notes = "" } }
        });
        var planId = plan.GetProperty("id").GetGuid();
        await ApiTestHelpers.PostJson(client, "/api/workout-sessions", new { workoutPlanId = planId });

        Assert.Equal(HttpStatusCode.BadRequest, (await ApiTestHelpers.DeleteJson(client, "/api/auth/account", new { password = "senha123" })).Status);
        Assert.Equal(HttpStatusCode.NoContent, (await ApiTestHelpers.DeleteJson(client, "/api/auth/account", new { password = "novasenha123" })).Status);

        Assert.Equal(HttpStatusCode.Unauthorized, (await ApiTestHelpers.GetJson(client, "/api/auth/me")).Status);
        using var relogin = _factory.CreateClient();
        var (loginStatus, _) = await ApiTestHelpers.PostJson(relogin, "/api/auth/login", new { email, password = "novasenha123" });
        Assert.Equal(HttpStatusCode.Unauthorized, loginStatus);
    }

    private async Task<HttpClient> CreateAuthenticatedClient()
    {
        var client = _factory.CreateClient();
        var email = $"test_{Guid.NewGuid():N}@ritmo.app";
        var (status, body) = await ApiTestHelpers.PostJson(client, "/api/auth/register", new
        {
            fullName = "Teste Isolado",
            email,
            password = "senha123"
        });
        Assert.Equal(HttpStatusCode.OK, status);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.GetProperty("token").GetString());
        return client;
    }
}

internal static class ApiTestHelpers
{
    public static async Task<(HttpStatusCode Status, JsonElement Body)> GetJson(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        return (response.StatusCode, await ReadBody(response));
    }

    public static async Task<(HttpStatusCode Status, JsonElement Body)> PostJson(HttpClient client, string url, object payload)
    {
        var response = await client.PostAsJsonAsync(url, payload);
        return (response.StatusCode, await ReadBody(response));
    }

    public static async Task<(HttpStatusCode Status, JsonElement Body)> PutJson(HttpClient client, string url, object payload)
    {
        var response = await client.PutAsJsonAsync(url, payload);
        return (response.StatusCode, await ReadBody(response));
    }

    public static async Task<(HttpStatusCode Status, JsonElement Body)> DeleteJson(HttpClient client, string url, object payload)
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, url) { Content = JsonContent.Create(payload) };
        var response = await client.SendAsync(request);
        return (response.StatusCode, await ReadBody(response));
    }

    private static async Task<JsonElement> ReadBody(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(text)) return default;
        using var doc = JsonDocument.Parse(text);
        return doc.RootElement.Clone();
    }
}
