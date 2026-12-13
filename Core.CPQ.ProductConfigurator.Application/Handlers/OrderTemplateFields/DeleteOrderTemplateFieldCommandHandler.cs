using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateFields;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateFields;

internal sealed class DeleteOrderTemplateFieldCommandHandler(
    IOrderTemplateRepository templateRepository,
    IFieldValueRepository fieldValueRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<DeleteOrderTemplateFieldCommandHandler> logger)
    : ICommandHandler<DeleteOrderTemplateFieldCommand>
{
    public async Task Handle(
        DeleteOrderTemplateFieldCommand command,
        CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;
        logger.LogInformation("DeleteField: template={TemplateId}, fieldId={FieldId}", command.TemplateId, command.FieldId);

        await using var tx = await unitOfWork.BeginTransactionAsync(ct);

        try
        {
            var template = await templateRepository.GetFull(command.TemplateId, companyId, ct)
                           ?? throw new NotFoundException("Template not found");
            var form = template.GetFormContainingField(command.FieldId);

            var field = template.RemoveField(command.FieldId);

            await fieldValueRepository.DeleteByOwnerField(
                FieldValueOwnerType.Order,
                field.Id,
                template.CompanyId,
                ct);

            templateRepository.DeleteFormField(form.Id, field);

            await unitOfWork.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);

            logger.LogInformation(
                "DeleteField: removed field {FieldId} from template {TemplateId}",
                command.FieldId,
                command.TemplateId);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }
}
