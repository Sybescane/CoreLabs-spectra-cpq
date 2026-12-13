using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplates;

internal sealed class UpdateEventTemplateFieldCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    FieldSchemaValidator fieldSchemaValidator,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<UpdateEventTemplateFieldCommandHandler> logger)
    : ICommandHandler<UpdateEventTemplateFieldCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        UpdateEventTemplateFieldCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Updating field {FieldId} in event template {TemplateId}",
            command.FieldId,
            command.TemplateId);

        var companyId = command.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("EventTemplate not found");

        template.UpdateField(
            command.FieldId,
            command.Key,
            command.Name,
            command.Description,
            command.IsRequired,
            command.Config.ToDomainConfig(),
            fieldSchemaValidator);

        var templateField = template.GetField(command.FieldId);
        eventTemplateRepository.UpdateField(template.Id, templateField);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Field {FieldId} updated in event template {TemplateId}",
            command.FieldId,
            command.TemplateId);
    }
}
