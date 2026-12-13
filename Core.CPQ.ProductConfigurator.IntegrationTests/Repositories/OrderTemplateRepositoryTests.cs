using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Repositories;

public sealed class OrderTemplateRepositoryTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task Add_and_get_short_list_persists_template_with_workflow_statuses()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        var template = OrderTemplate.Create(companyId, "Base order template", membershipId);

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IOrderTemplateRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

            await repository.AddAsync(template);
            await unitOfWork.SaveChangesAsync();
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IOrderTemplateRepository>();

            var templates = await repository.GetShortList(companyId, CancellationToken.None);

            var persistedTemplate = Assert.Single(templates);
            Assert.Equal(template.Id, persistedTemplate.Id);
            Assert.Equal("Base order template", persistedTemplate.Name);
            Assert.Equal(2, persistedTemplate.Statuses.Count);
            Assert.Contains(persistedTemplate.Statuses, x => x.Name == "Черновик");
            Assert.Contains(persistedTemplate.Statuses, x => x.Name == "Завершён");
        }
    }

    [Fact]
    public async Task GetFull_loads_forms_statuses_and_status_transitions()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        var template = OrderTemplate.Create(companyId, "Template with form", membershipId);
        var form = template.AddForm("Common fields");
        var field = form.AddField(
            "amount",
            "Amount",
            "Order amount",
            isRequired: true,
            new NumberFieldConfig { DefaultValue = 10 });

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IOrderTemplateRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

            await repository.AddAsync(template);
            await unitOfWork.SaveChangesAsync();
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IOrderTemplateRepository>();

            var persistedTemplate = await repository.GetFull(template.Id, companyId, CancellationToken.None);

            Assert.NotNull(persistedTemplate);
            Assert.Equal(template.Id, persistedTemplate.Id);

            var persistedForm = Assert.Single(persistedTemplate.Forms);
            Assert.Equal(form.Id, persistedForm.Id);
            Assert.Equal("Common fields", persistedForm.Name);

            var persistedField = Assert.Single(persistedForm.Fields);
            Assert.Equal(field.Id, persistedField.Id);
            Assert.Equal("amount", persistedField.Key);
            Assert.Equal("Amount", persistedField.Name);
            Assert.Equal("Order amount", persistedField.Description);
            Assert.True(persistedField.IsRequired);
            Assert.Equal(10, Assert.IsType<NumberFieldConfig>(persistedField.Config).DefaultValue);

            var draft = Assert.Single(persistedTemplate.Statuses, x => x.Name == "Черновик");
            var completed = Assert.Single(persistedTemplate.Statuses, x => x.Name == "Завершён");

            Assert.Contains(completed.Id, draft.AllowedTransitionIds);
        }
    }

    [Fact]
    public async Task GetFull_returns_null_for_another_company()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        var template = OrderTemplate.Create(companyId, "Company scoped template", membershipId);

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IOrderTemplateRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

            await repository.AddAsync(template);
            await unitOfWork.SaveChangesAsync();
        }

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var repository = scope.ServiceProvider.GetRequiredService<IOrderTemplateRepository>();

            var persistedTemplate = await repository.GetFull(template.Id, Guid.NewGuid(), CancellationToken.None);

            Assert.Null(persistedTemplate);
        }
    }
}
