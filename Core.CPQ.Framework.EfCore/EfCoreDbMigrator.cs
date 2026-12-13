using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Framework.EfCore;

internal sealed class EfCoreDbMigrator<TDbContext>(IServiceScopeFactory scopeFactory) : IDbMigrator
    where TDbContext : DbContext
{
    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<TDbContext>();

        await dbContext.Database.MigrateAsync(cancellationToken);
    }
}
