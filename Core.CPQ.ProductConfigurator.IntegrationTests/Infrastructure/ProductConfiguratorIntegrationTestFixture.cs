using Core.CPQ.ProductConfigurator.Infrastructure;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.Framework.Auth.Abstractions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application;
using Core.CPQ.ProductConfigurator.Application.Configurator;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Testcontainers.PostgreSql;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;

public sealed class ProductConfiguratorIntegrationTestFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("product_configurator_tests")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    public IServiceProvider Services { get; private set; } = null!;

    public string ConnectionString => _postgres.GetConnectionString();

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();

        var services = new ServiceCollection();

        services.AddLogging(builder => builder.AddDebug());
        services.AddSingleton<TestCurrentUserAccessor>();
        services.AddSingleton<ICurrentUserAccessor>(sp => sp.GetRequiredService<TestCurrentUserAccessor>());
        services.AddSingleton<TestMembershipDirectoryService>();
        services.AddSingleton<IMembershipDirectoryService>(sp => sp.GetRequiredService<TestMembershipDirectoryService>());
        services.AddCqrs();
        services.AddConfigurator();
        services.AddProductConfiguratorService();
        services.AddProductConfiguratorInfrastructure(ConnectionString);

        Services = services.BuildServiceProvider(validateScopes: true);
        Services.ValidateCqrsHandlers();

        await using var scope = CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (Services is IAsyncDisposable asyncDisposable)
            await asyncDisposable.DisposeAsync();
        else if (Services is IDisposable disposable)
            disposable.Dispose();

        await _postgres.DisposeAsync();
    }

    public AsyncServiceScope CreateAsyncScope() => Services.CreateAsyncScope();

    public async Task ResetDatabaseAsync()
    {
        await using var scope = CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();

        await db.Database.ExecuteSqlRawAsync(
            """
            DO $$
            DECLARE
                table_names text;
            BEGIN
                SELECT string_agg(format('%I.%I', schemaname, tablename), ', ')
                INTO table_names
                FROM pg_tables
                WHERE schemaname = 'public'
                  AND tablename <> '__EFMigrationsHistory';

                IF table_names IS NOT NULL THEN
                    EXECUTE 'TRUNCATE TABLE ' || table_names || ' RESTART IDENTITY CASCADE';
                END IF;
            END $$;
            """);
    }
}
