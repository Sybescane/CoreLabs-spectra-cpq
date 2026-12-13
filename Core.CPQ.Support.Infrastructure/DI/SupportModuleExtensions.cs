using CoreLabs.Cqrs;
using Core.CPQ.Support.Application.Handlers;
using Core.CPQ.Support.Contract.Commands;
using Core.CPQ.Support.Domain.Repositories;
using Core.CPQ.Support.Infrastructure.Persistence;
using Core.CPQ.Support.Infrastructure.Repositories;
using Core.CPQ.Framework.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Support.Infrastructure.DI;

public static class SupportModuleExtensions
{
    public static IServiceCollection AddSupportModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<SupportDbContext>(options =>
        {
            options.UseNpgsql(connectionString,
                b => b.MigrationsAssembly(typeof(SupportDbContext).Assembly.FullName));
        });

        services.AddDbMigrator<SupportDbContext>();
        services.AddScoped<ISupportUnitOfWork, SupportUnitOfWork>();
        services.AddScoped<ISupportRequestRepository, SupportRequestRepository>();
        services.AddCommandHandler<CreateSupportRequestCommand, Guid, CreateSupportRequestHandler>();
        return services;
    }
}
