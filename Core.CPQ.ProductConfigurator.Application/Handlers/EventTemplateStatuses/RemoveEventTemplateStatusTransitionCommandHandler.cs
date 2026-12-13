using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplateStatuses;

internal sealed class RemoveEventTemplateStatusTransitionCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<RemoveEventTemplateStatusTransitionCommandHandler> logger)
    : ICommandHandler<RemoveEventTemplateStatusTransitionCommand>
{
    public async Task Handle(
        RemoveEventTemplateStatusTransitionCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Removing status transition {FromStatusId} -> {TargetStatusId} from event template {TemplateId}",
            command.FromStatusId,
            command.TargetStatusId,
            command.TemplateId);

        var companyId = command.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("Шаблон события не найден");

        template.RemoveTransition(
            command.FromStatusId,
            command.TargetStatusId);

        await eventTemplateRepository.DeleteTransitionAsync(
            command.FromStatusId,
            command.TargetStatusId,
            ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Status transition {FromStatusId} -> {TargetStatusId} removed from event template {TemplateId}",
            command.FromStatusId,
            command.TargetStatusId,
            command.TemplateId);
    }
}
