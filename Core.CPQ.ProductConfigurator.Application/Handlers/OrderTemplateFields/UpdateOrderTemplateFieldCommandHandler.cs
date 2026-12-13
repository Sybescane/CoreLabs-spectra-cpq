using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateFields;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateFields;

internal sealed class UpdateOrderTemplateFieldCommandHandler(
    IOrderTemplateRepository templateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<UpdateOrderTemplateFieldCommandHandler> logger)
    : ICommandHandler<UpdateOrderTemplateFieldCommand>
{
    public async Task Handle(
        UpdateOrderTemplateFieldCommand command,
        CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;
        logger.LogInformation("UpdateField: template={TemplateId}, fieldId={FieldId}", command.TemplateId, command.FieldId);

        var template = await templateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("Template not found");
        var form = template.GetFormContainingField(command.FieldId);

        var field = template.UpdateField(
            command.FieldId,
            command.Key,
            command.Name,
            command.Description,
            command.IsRequired,
            command.Config.ToDomainConfig());

        templateRepository.UpdateFormField(form.Id, field);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("UpdateField: updated field {FieldId}", command.FieldId);
    }
}
