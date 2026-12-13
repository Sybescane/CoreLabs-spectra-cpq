using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Framework.EfCore;

public static class DbMigratorExtensions
{
    public static IServiceCollection AddDbMigrator<TDbContext>(this IServiceCollection services)
        where TDbContext : DbContext
    {
        services.AddSingleton<IDbMigrator, EfCoreDbMigrator<TDbContext>>();
        return services;
    }

    public static async Task UseDbMigratorsAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();
        var migrators = scope.ServiceProvider.GetServices<IDbMigrator>();

        foreach (var migrator in migrators)
        {
            await migrator.MigrateAsync(cancellationToken);
        }
    }
}
