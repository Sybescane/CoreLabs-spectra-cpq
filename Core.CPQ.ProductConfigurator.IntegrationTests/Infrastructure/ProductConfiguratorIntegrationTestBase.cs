using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;

[Collection(ProductConfiguratorIntegrationTestCollection.Name)]
public abstract class ProductConfiguratorIntegrationTestBase(
    ProductConfiguratorIntegrationTestFixture fixture)
    : IAsyncLifetime
{
    protected ProductConfiguratorIntegrationTestFixture Fixture { get; } = fixture;

    public virtual async Task InitializeAsync()
    {
        await Fixture.ResetDatabaseAsync();
        Fixture.Services.GetRequiredService<TestCurrentUserAccessor>().Clear();
        Fixture.Services.GetRequiredService<TestMembershipDirectoryService>().Clear();
    }

    public virtual Task DisposeAsync() => Task.CompletedTask;

    protected void SetCurrentMember(Guid companyId, Guid membershipId)
    {
        Fixture.Services
            .GetRequiredService<TestCurrentUserAccessor>()
            .SetMember(companyId, membershipId);
    }

    protected CompanyContext CurrentCompanyContext
    {
        get
        {
            var user = Fixture.Services.GetRequiredService<TestCurrentUserAccessor>();
            return new CompanyContext(user.CompanyId ?? throw new InvalidOperationException("Current user company is not set."));
        }
    }

    protected RequestContext CurrentRequestContext
    {
        get
        {
            var user = Fixture.Services.GetRequiredService<TestCurrentUserAccessor>();
            return new RequestContext(
                CurrentCompanyContext,
                new ActorContext(
                    user.AccountId ?? throw new InvalidOperationException("Current user account id is not set."),
                    user.Fio,
                    user.IsSuperAdmin,
                    user.Permissions.ToHashSet(),
                    user.MembershipId));
        }
    }

    protected async Task SendAsync(ICommand command, CancellationToken ct = default)
    {
        await using var scope = Fixture.CreateAsyncScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
        await dispatcher.Send(command, ct);
    }

    protected async Task<TResult> SendAsync<TResult>(
        ICommand<TResult> command,
        CancellationToken ct = default)
    {
        await using var scope = Fixture.CreateAsyncScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
        return await dispatcher.Send(command, ct);
    }

    protected async Task<TResult> QueryAsync<TResult>(
        IQuery<TResult> query,
        CancellationToken ct = default)
    {
        await using var scope = Fixture.CreateAsyncScope();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IDispatcher>();
        return await dispatcher.Query(query, ct);
    }
}
