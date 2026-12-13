using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplates;

internal sealed class DeleteEventTemplateFieldCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<DeleteEventTemplateFieldCommandHandler> logger)
    : ICommandHandler<DeleteEventTemplateFieldCommand>
{
    public async Task Handle(
        DeleteEventTemplateFieldCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Deleting field {FieldId} from event template {TemplateId}",
            command.FieldId,
            command.TemplateId);

        var companyId = command.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("EventTemplate not found");

        template.RemoveField(command.FieldId);

        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        try
        {
            await eventTemplateRepository.DeleteFieldAsync(
                command.TemplateId,
                command.FieldId,
                ct);

            foreach (var field in template.Fields)
                eventTemplateRepository.UpdateField(template.Id, field);

            await unitOfWork.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            logger.LogInformation(
                "Field {FieldId} deleted from event template {TemplateId}",
                command.FieldId,
                command.TemplateId);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}
