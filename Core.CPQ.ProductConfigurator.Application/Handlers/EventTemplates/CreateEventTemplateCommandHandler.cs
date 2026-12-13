using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;
using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Events.ValueObjects;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplates;

internal sealed class CreateEventTemplateCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    FieldSchemaValidator fieldSchemaValidator,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<CreateEventTemplateCommandHandler> logger)
    : ICommandHandler<CreateEventTemplateCommand, Guid>
{
    /// <inheritdoc />
    public async Task<Guid> Handle(
        CreateEventTemplateCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Creating event template {TemplateName}",
            command.Name);

        var companyId = command.Context.CompanyId;
        var membershipId = command.Context.MembershipId;

        var template = EventTemplate.Create(
            companyId,
            command.Name,
            membershipId,
            command.Description);

        var applicationFields = command.Fields.ToApplication();

        foreach (var field in applicationFields)
        {
            template.AddField(
                field.Key,
                field.Name,
                field.Description,
                field.IsRequired,
                field.Config,
                fieldSchemaValidator);
        }

        template.ConfigureWorkflow(command.Statuses
            .Select(x => new EventWorkflowStatusDefinition(
                x.Name,
                x.Color,
                x.IsStarted,
                x.IsFinal,
                x.Transitions))
            .ToArray());

        await using var tx = await unitOfWork.BeginTransactionAsync(ct);

        try
        {
            await eventTemplateRepository.AddAsync(template, ct);

            await unitOfWork.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }

        logger.LogInformation(
            "Event template {TemplateId} created with {FieldCount} fields and {StatusCount} statuses",
            template.Id,
            template.Fields.Count,
            command.Statuses.Count);

        return template.Id;
    }
}
