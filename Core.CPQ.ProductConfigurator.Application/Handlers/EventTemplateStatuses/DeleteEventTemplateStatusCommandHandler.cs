using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplateStatuses;

internal sealed class DeleteEventTemplateStatusCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<DeleteEventTemplateStatusCommandHandler> logger)
    : ICommandHandler<DeleteEventTemplateStatusCommand>
{
    public async Task Handle(
        DeleteEventTemplateStatusCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Deleting status {StatusId} from event template {TemplateId}",
            command.StatusId,
            command.TemplateId);

        var companyId = command.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("Шаблон события не найден");

        template.DeleteStatus(command.StatusId);

        await eventTemplateRepository.DeleteStatusAsync(
            template.Id,
            command.StatusId,
            ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Status {StatusId} deleted from event template {TemplateId}",
            command.StatusId,
            command.TemplateId);
    }
}
