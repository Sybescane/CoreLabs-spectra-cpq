using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplateStatuses;

internal sealed class UpdateEventTemplateStatusCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<UpdateEventTemplateStatusCommandHandler> logger)
    : ICommandHandler<UpdateEventTemplateStatusCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        UpdateEventTemplateStatusCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Updating status {StatusId} in event template {TemplateId}",
            command.StatusId,
            command.TemplateId);

        var companyId = command.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("Шаблон события не найден");

        var status = template.UpdateStatus(
            command.StatusId,
            command.Name,
            command.Color,
            command.IsStarted,
            command.IsFinal);

        await eventTemplateRepository.UpdateStatusAsync(
            status.EventTemplateId,
            status.Id,
            status.Name,
            status.Color,
            status.IsStarted,
            status.IsFinal,
            ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Status {StatusId} updated in event template {TemplateId}",
            command.StatusId,
            command.TemplateId);
    }
}
