using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Core.CPQ.ProductConfigurator.IntegrationTests.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Repositories;

public sealed class EventTemplateRepositoryTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task DeleteFieldAsync_removes_field_link()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        ProductConfiguratorServiceTestData.EventTemplateSeed seed;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            seed = await ProductConfiguratorServiceTestData.SeedEventTemplateAsync(
                scope.ServiceProvider,
                companyId,
                membershipId,
                "Delete field event template");
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IEventTemplateRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

            await repository.DeleteFieldAsync(
                seed.TemplateId,
                seed.TextFieldId);
            await unitOfWork.SaveChangesAsync();
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();

            var fieldCount = await db.Set<EventTemplateFieldEntity>()
                .CountAsync(x => x.EventTemplateId == seed.TemplateId);

            Assert.Equal(0, fieldCount);
        }
    }
}
