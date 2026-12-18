using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Ritmo.Infrastructure.Data;

public class RitmoDbContextFactory : IDesignTimeDbContextFactory<RitmoDbContext>
{
    public RitmoDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<RitmoDbContext>()
            .UseNpgsql("Host=localhost;Port=5433;Database=ritmo;Username=postgres;Password=postgres")
            .Options;

        return new RitmoDbContext(options);
    }
}