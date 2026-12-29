using Microsoft.EntityFrameworkCore;
using Ritmo.Domain.Models;
using Ritmo.Infrastructure.Data;

namespace Ritmo.Api.Tests;

public class ModelTests
{
    [Fact]
    public void ActiveSessionIndex_IsUniqueAndFiltered()
    {
        var options = new DbContextOptionsBuilder<RitmoDbContext>()
            .UseInMemoryDatabase("ritmo-model-" + Guid.NewGuid())
            .Options;
        using var db = new RitmoDbContext(options);

        var index = db.Model.FindEntityType(typeof(WorkoutSession))!
            .GetIndexes()
            .Single(x => x.GetDatabaseName() == "IX_workout_sessions_active_per_user");

        Assert.True(index.IsUnique);
        Assert.Equal("\"Status\" IN ('InProgress','Paused')", index.GetFilter());
        Assert.Equal(new[] { nameof(WorkoutSession.UserId) }, index.Properties.Select(x => x.Name).ToArray());
    }
}
