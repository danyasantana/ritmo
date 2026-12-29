using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Ritmo.Domain.Models;
using Ritmo.Infrastructure.Data;
using Ritmo.Infrastructure.Security;

namespace Ritmo.Api.Tests;

public class SeedingAndLimitsTests
{
    [Fact]
    public async Task CatalogIsSeededWithoutDemoUsers()
    {
        var options = new DbContextOptionsBuilder<RitmoDbContext>()
            .UseInMemoryDatabase("ritmo-catalog-" + Guid.NewGuid())
            .Options;
        await using var db = new RitmoDbContext(options);
        var hasher = new PasswordHasher();

        await DbSeeder.InitializeAsync(db, hasher, false);

        Assert.Equal(16, await db.Exercises.CountAsync(x => x.Source == ExerciseSource.Global));
        Assert.Equal(0, await db.Users.CountAsync());

        await DbSeeder.InitializeAsync(db, hasher, false);
        Assert.Equal(16, await db.Exercises.CountAsync(x => x.Source == ExerciseSource.Global));
    }

    [Fact]
    public async Task LoginIsRateLimited()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();

        for (var i = 0; i < 15; i++)
        {
            var (status, _) = await ApiTestHelpers.PostJson(client, "/api/auth/login", new
            {
                email = "naoexiste@ritmo.app",
                password = "senha123"
            });
            Assert.Equal(HttpStatusCode.Unauthorized, status);
        }

        var (limited, _) = await ApiTestHelpers.PostJson(client, "/api/auth/login", new
        {
            email = "naoexiste@ritmo.app",
            password = "senha123"
        });
        Assert.Equal(HttpStatusCode.TooManyRequests, limited);
    }

    [Fact]
    public void ProductionGuard_RejectsDefaultJwtKey()
    {
        using var factory = new ProductionFactory();

        var ex = Assert.ThrowsAny<Exception>(() => factory.CreateClient());
        Assert.Contains("Jwt:Key padrão", ex.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void Production_RejectsDemoUsersFlag()
    {
        var originalKey = Environment.GetEnvironmentVariable("Jwt__Key");
        var originalSeed = Environment.GetEnvironmentVariable("Seed__DemoUsers");
        var originalOrigins = Environment.GetEnvironmentVariable("Cors__AllowedOrigins__0");
        try
        {
            Environment.SetEnvironmentVariable("Jwt__Key", "chave-segura-de-teste-com-mais-de-32-caracteres-123456");
            Environment.SetEnvironmentVariable("Seed__DemoUsers", "true");
            Environment.SetEnvironmentVariable("Cors__AllowedOrigins__0", "https://exemplo.com");
            using var factory = new ProductionFactory();

            var ex = Assert.ThrowsAny<Exception>(() => factory.CreateClient());
            Assert.Contains("Seed:DemoUsers", ex.ToString(), StringComparison.Ordinal);
        }
        finally
        {
            Environment.SetEnvironmentVariable("Jwt__Key", originalKey);
            Environment.SetEnvironmentVariable("Seed__DemoUsers", originalSeed);
            Environment.SetEnvironmentVariable("Cors__AllowedOrigins__0", originalOrigins);
        }
    }

    [Fact]
    public async Task Production_WithSafeConfig_DoesNotSeedDemoUsers()
    {
        var originalKey = Environment.GetEnvironmentVariable("Jwt__Key");
        var originalSeed = Environment.GetEnvironmentVariable("Seed__DemoUsers");
        var originalOrigins = Environment.GetEnvironmentVariable("Cors__AllowedOrigins__0");
        using var factory = new ProductionFactory();
        try
        {
            Environment.SetEnvironmentVariable("Jwt__Key", "chave-segura-de-teste-com-mais-de-32-caracteres-123456");
            Environment.SetEnvironmentVariable("Seed__DemoUsers", "false");
            Environment.SetEnvironmentVariable("Cors__AllowedOrigins__0", "https://exemplo.com");
            using var client = factory.CreateClient();
        }
        finally
        {
            Environment.SetEnvironmentVariable("Jwt__Key", originalKey);
            Environment.SetEnvironmentVariable("Seed__DemoUsers", originalSeed);
            Environment.SetEnvironmentVariable("Cors__AllowedOrigins__0", originalOrigins);
        }

        var (status, _) = await ApiTestHelpers.PostJson(factory.CreateClient(), "/api/auth/login", new
        {
            email = "admin@ritmo.app",
            password = "admin123"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, status);

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<RitmoDbContext>();
        Assert.Equal(16, await db.Exercises.CountAsync(x => x.Source == ExerciseSource.Global));
        Assert.Equal(0, await db.Users.CountAsync());
    }

    private sealed class ProductionFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbName = "ritmo-prod-guard-" + Guid.NewGuid();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Production");
            builder.ConfigureServices(services =>
            {
                services.RemoveAll(typeof(DbContextOptions<RitmoDbContext>));
                services.RemoveAll(typeof(RitmoDbContext));
                services.AddDbContext<RitmoDbContext>(options =>
                    options.UseInMemoryDatabase(_dbName));
            });
        }
    }
}
