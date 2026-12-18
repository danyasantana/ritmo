using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Ritmo.Domain.Models;
using Ritmo.Infrastructure.Data;
using Ritmo.Infrastructure.Security;

namespace Ritmo.Api.Tests;

public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = "ritmo-tests-" + Guid.NewGuid();
    private bool _seeded;
    private readonly object _lock = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll(typeof(DbContextOptions<RitmoDbContext>));
            services.RemoveAll(typeof(RitmoDbContext));

            services.AddDbContext<RitmoDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));
        });
    }

    public void EnsureSeeded()
    {
        lock (_lock)
        {
            if (_seeded) return;
            using var scope = Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<RitmoDbContext>();
            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
            db.Database.EnsureCreated();

            if (!db.Users.Any(u => u.Email == "admin@ritmo.app"))
            {
                var now = DateTime.UtcNow;
                var admin = new User
                {
                    Id = Guid.NewGuid(),
                    FullName = "Admin Ritmo",
                    Email = "admin@ritmo.app",
                    PasswordHash = hasher.Hash("admin123"),
                    CreatedAt = now
                };
                db.Users.Add(admin);
                db.UserProfiles.Add(new UserProfile
                {
                    UserId = admin.Id,
                    WeightUnit = WeightUnit.Kg,
                    RestTimerSoundEnabled = true,
                    RestTimerVibrationEnabled = true,
                    UpdatedAt = now
                });
                db.SaveChanges();
            }

            _seeded = true;
        }
    }
}
