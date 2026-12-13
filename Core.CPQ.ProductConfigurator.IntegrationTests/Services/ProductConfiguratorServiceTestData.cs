using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Services;

internal static class ProductConfiguratorServiceTestData
{
    public sealed record TemplateSeed(
        Guid TemplateId,
        Guid TextFieldId,
        string TextFieldKey,
        Guid DraftStatusId,
        Guid CompletedStatusId,
        Guid FormId);

    public sealed record EventTemplateSeed(
        Guid TemplateId,
        Guid TextFieldId,
        string TextFieldKey,
        Guid DraftStatusId,
        Guid CompletedStatusId);

    public static async Task<TemplateSeed> SeedOrderTemplateAsync(
        IServiceProvider serviceProvider,
        Guid companyId,
        Guid membershipId,
        string templateName = "Installation order")
    {
        var fieldKey = $"customerName_{Guid.NewGuid():N}";

        var template = OrderTemplate.Create(
            companyId,
            templateName,
            membershipId);

        var form = template.AddForm("Common fields");
        var fieldDefinition = form.AddField(
            fieldKey,
            "Customer name",
            description: null,
            isRequired: true,
            new TextFieldConfig
            {
                DefaultValue = "Initial customer",
                MinLength = 2,
                MaxLength = 30,
                Placeholder = "Customer"
            });

        var draft = Assert.Single(template.Statuses, x => x.IsStarted);
        var completed = Assert.Single(template.Statuses, x => x.IsFinal);

        var templateRepository = serviceProvider.GetRequiredService<IOrderTemplateRepository>();
        var unitOfWork = serviceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

        await templateRepository.AddAsync(template);
        await unitOfWork.SaveChangesAsync();

        return new TemplateSeed(
            template.Id,
            fieldDefinition.Id,
            fieldKey,
            draft.Id,
            completed.Id,
            form.Id);
    }

    public static async Task<Guid> AddStatusAsync(
        IServiceProvider serviceProvider,
        Guid templateId,
        Guid companyId,
        string name,
        string color = OrderStatusColors.Blue,
        bool isStarted = false,
        bool isFinal = false)
    {
        var status = OrderStatus.Create(
            templateId,
            companyId,
            name,
            color,
            isStarted,
            isFinal);

        var repository = serviceProvider.GetRequiredService<IOrderStatusRepository>();
        var unitOfWork = serviceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

        await repository.AddAsync(status);
        await unitOfWork.SaveChangesAsync();

        return status.Id;
    }

    public static async Task<EventTemplateSeed> SeedEventTemplateAsync(
        IServiceProvider serviceProvider,
        Guid companyId,
        Guid membershipId,
        string templateName = "Installation event")
    {
        var fieldKey = $"customerName_{Guid.NewGuid():N}";

        var template = EventTemplate.Create(
            companyId,
            templateName,
            membershipId);

        var fieldSchemaValidator = serviceProvider.GetRequiredService<FieldSchemaValidator>();
        var fieldDefinition = template.AddField(
            fieldKey,
            "Customer name",
            description: null,
            isRequired: true,
            new TextFieldConfig
            {
                DefaultValue = "Initial customer",
                MinLength = 2,
                MaxLength = 30,
                Placeholder = "Customer"
            },
            fieldSchemaValidator);
        template.AddDefaultWorkflow();

        var draft = Assert.Single(template.Statuses, x => x.IsStarted);
        var completed = Assert.Single(template.Statuses, x => x.IsFinal);

        var templateRepository = serviceProvider.GetRequiredService<IEventTemplateRepository>();
        var unitOfWork = serviceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

        await templateRepository.AddAsync(template);
        await unitOfWork.SaveChangesAsync();

        return new EventTemplateSeed(
            template.Id,
            fieldDefinition.Id,
            fieldKey,
            draft.Id,
            completed.Id);
    }
}
