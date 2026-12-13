using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;
using Core.CPQ.ProductConfigurator.Contract.Models;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplates;

internal sealed class AddEventTemplateFieldCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    FieldSchemaValidator fieldSchemaValidator,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<AddEventTemplateFieldCommandHandler> logger)
    : ICommandHandler<AddEventTemplateFieldCommand, FieldDefinitionDto>
{
    /// <inheritdoc />
    public async Task<FieldDefinitionDto> Handle(
        AddEventTemplateFieldCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Adding field of type {FieldType} to event template {TemplateId}",
            command.Type,
            command.TemplateId);

        var companyId = command.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("EventTemplate not found");

        var fieldType = command.Type.ToDomainFieldType();
        var templateField = template.AddDefaultField(fieldType, fieldSchemaValidator);

        await eventTemplateRepository.AddFieldAsync(template.Id, templateField, ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Field {FieldId} added to event template {TemplateId}",
            templateField.Id,
            command.TemplateId);

        return templateField.ToContract(template.CompanyId);
    }
}
