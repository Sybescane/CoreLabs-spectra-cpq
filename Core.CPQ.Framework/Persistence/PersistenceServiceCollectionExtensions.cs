using Core.CPQ.Framework.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Framework.Persistence;

public static class PersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddPostgresPersistence(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString,
                b => b.MigrationsAssembly("Core.CPQ.Framework"));
        });

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddDbMigrator<AppDbContext>();

        return services;
    }
}
