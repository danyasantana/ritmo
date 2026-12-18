using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Ritmo.Api.Tests;

public class WorkoutFlowTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public WorkoutFlowTests(ApiFactory factory)
    {
        _factory = factory;
        factory.EnsureSeeded();
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ReturnsToken_ForSeededAdmin()
    {
        var (status, body) = await PostJson(_client, "/api/auth/login", new { email = "admin@ritmo.app", password = "admin123" });

        Assert.Equal(HttpStatusCode.OK, status);
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("token").GetString()));
        Assert.Equal("admin@ritmo.app", body.GetProperty("user").GetProperty("email").GetString());
    }

    [Fact]
    public async Task Register_Login_ProfileFlow_Works()
    {
        using var client = _factory.CreateClient();
        var email = $"user_{Guid.NewGuid():N}@ritmo.app";

        var (registerStatus, registerBody) = await PostJson(client, "/api/auth/register", new
        {
            fullName = "Usuário Teste",
            email,
            password = "senha123"
        });
        Assert.Equal(HttpStatusCode.OK, registerStatus);
        var token = registerBody.GetProperty("token").GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var (meStatus, me) = await GetJson(client, "/api/auth/me");
        Assert.Equal(HttpStatusCode.OK, meStatus);
        Assert.Equal(email, me.GetProperty("email").GetString());

        var (profileStatus, profile) = await PutJson(client, "/api/profile", new
        {
            fullName = "Usuário Atualizado",
            weightUnit = "lb",
            restTimerSoundEnabled = false,
            restTimerVibrationEnabled = true
        });
        Assert.Equal(HttpStatusCode.OK, profileStatus);
        Assert.Equal("Usuário Atualizado", profile.GetProperty("fullName").GetString());
        Assert.Equal("lb", profile.GetProperty("weightUnit").GetString());
    }

    [Fact]
    public async Task MainWorkoutFlow_Works_EndToEnd()
    {
        using var client = _factory.CreateClient();
        var token = await LoginAsAdmin(client);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var (exStatus, ex) = await PostJson(client, "/api/exercises", new
        {
            name = "Supino teste",
            primaryMuscleGroup = "Peito",
            equipment = "Barra",
            description = "desc",
            instructions = "inst"
        });
        Assert.Equal(HttpStatusCode.Created, exStatus);
        var exerciseId = ex.GetProperty("id").GetGuid();

        var (planStatus, plan) = await PostJson(client, "/api/workout-plans", new
        {
            name = "Ficha teste",
            description = "desc",
            exercises = new[]
            {
                new { exerciseId, plannedSets = 2, plannedReps = "8-10", restSeconds = 60, notes = "ok" }
            }
        });
        Assert.Equal(HttpStatusCode.Created, planStatus);
        var planId = plan.GetProperty("id").GetGuid();

        var (scheduleStatus, schedule) = await PutJson(client, "/api/schedule", new
        {
            entries = new[] { new { dayOfWeek = 1, workoutPlanId = planId } }
        });
        Assert.Equal(HttpStatusCode.OK, scheduleStatus);
        Assert.True(schedule.GetArrayLength() > 0);

        var (startStatus, session) = await PostJson(client, "/api/workout-sessions", new { workoutPlanId = planId });
        Assert.Equal(HttpStatusCode.Created, startStatus);
        var sessionId = session.GetProperty("id").GetGuid();
        var firstExercise = session.GetProperty("exercises")[0];
        var sessionExerciseId = firstExercise.GetProperty("id").GetGuid();
        var firstSetId = firstExercise.GetProperty("sets")[0].GetProperty("id").GetGuid();
        var secondSetId = firstExercise.GetProperty("sets")[1].GetProperty("id").GetGuid();

        var (updateStatus, _) = await PutJson(client, $"/api/workout-sessions/{sessionId}/exercises/{sessionExerciseId}/sets", new
        {
            notes = "ok",
            sets = new[]
            {
                new { id = firstSetId, reps = 10, load = 20.0, status = "Completed", notes = "s1" },
                new { id = secondSetId, reps = 8, load = 22.5, status = "Completed", notes = "s2" }
            }
        });
        Assert.Equal(HttpStatusCode.OK, updateStatus);

        var (finishStatus, finished) = await PostJson(client, $"/api/workout-sessions/{sessionId}/finish", new { sessionNotes = "boa" });
        Assert.Equal(HttpStatusCode.OK, finishStatus);
        Assert.Equal("Completed", finished.GetProperty("status").GetString());

        var (historyStatus, history) = await GetJson(client, "/api/history?page=1&pageSize=10");
        Assert.Equal(HttpStatusCode.OK, historyStatus);
        Assert.True(history.GetProperty("totalCount").GetInt32() >= 1);

        var (progressStatus, progress) = await GetJson(client, "/api/progress/summary");
        Assert.Equal(HttpStatusCode.OK, progressStatus);
        Assert.True(progress.GetProperty("totalSessions").GetInt32() >= 1);
    }

    [Fact]
    public async Task StartSession_WhenAnotherIsActive_ReturnsConflict()
    {
        using var client = _factory.CreateClient();
        var email = $"conflict_{Guid.NewGuid():N}@ritmo.app";

        var (registerStatus, registerBody) = await PostJson(client, "/api/auth/register", new
        {
            fullName = "Conflito",
            email,
            password = "senha123"
        });
        Assert.Equal(HttpStatusCode.OK, registerStatus);
        var token = registerBody.GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var (_, ex) = await PostJson(client, "/api/exercises", new { name = "Agachamento teste", primaryMuscleGroup = "Pernas" });
        var exerciseId = ex.GetProperty("id").GetGuid();
        var (_, plan) = await PostJson(client, "/api/workout-plans", new
        {
            name = "Ficha conflito",
            description = "",
            exercises = new[] { new { exerciseId, plannedSets = 1, plannedReps = "10", restSeconds = 45, notes = "" } }
        });
        var planId = plan.GetProperty("id").GetGuid();

        var (firstStart, _) = await PostJson(client, "/api/workout-sessions", new { workoutPlanId = planId });
        Assert.Equal(HttpStatusCode.Created, firstStart);

        var (secondStart, secondBody) = await PostJson(client, "/api/workout-sessions", new { workoutPlanId = planId });
        Assert.Equal(HttpStatusCode.Conflict, secondStart);
        Assert.Contains("sessão em andamento", secondBody.GetProperty("message").GetString()!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ProtectedEndpoint_ReturnsUnauthorized_WithoutToken()
    {
        using var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/profile");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private static async Task<string> LoginAsAdmin(HttpClient client)
    {
        var (status, body) = await PostJson(client, "/api/auth/login", new { email = "admin@ritmo.app", password = "admin123" });
        Assert.Equal(HttpStatusCode.OK, status);
        return body.GetProperty("token").GetString()!;
    }

    private static async Task<(HttpStatusCode Status, System.Text.Json.JsonElement Body)> GetJson(HttpClient client, string url)
    {
        var response = await client.GetAsync(url);
        var body = await ReadBody(response);
        return (response.StatusCode, body);
    }

    private static async Task<(HttpStatusCode Status, System.Text.Json.JsonElement Body)> PostJson(HttpClient client, string url, object payload)
    {
        var response = await client.PostAsJsonAsync(url, payload);
        var body = await ReadBody(response);
        return (response.StatusCode, body);
    }

    private static async Task<(HttpStatusCode Status, System.Text.Json.JsonElement Body)> PutJson(HttpClient client, string url, object payload)
    {
        var response = await client.PutAsJsonAsync(url, payload);
        var body = await ReadBody(response);
        return (response.StatusCode, body);
    }

    private static async Task<System.Text.Json.JsonElement> ReadBody(HttpResponseMessage response)
    {
        var text = await response.Content.ReadAsStringAsync();
        if (string.IsNullOrWhiteSpace(text)) return default;
        using var doc = System.Text.Json.JsonDocument.Parse(text);
        return doc.RootElement.Clone();
    }
}
