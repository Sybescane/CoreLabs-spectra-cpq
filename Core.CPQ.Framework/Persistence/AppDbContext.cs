using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Framework.Persistence;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        ModelConfigurationRegistry.Apply(builder);

        base.OnModelCreating(builder);
    }
}