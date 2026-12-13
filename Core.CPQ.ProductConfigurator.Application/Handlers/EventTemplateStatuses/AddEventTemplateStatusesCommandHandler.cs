using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplateStatuses;

internal sealed class AddEventTemplateStatusesCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<AddEventTemplateStatusesCommandHandler> logger)
    : ICommandHandler<AddEventTemplateStatusesCommand, Guid>
{
    /// <inheritdoc />
    public async Task<Guid> Handle(
        AddEventTemplateStatusesCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Adding status {StatusName} to event template {TemplateId}",
            command.Name,
            command.TemplateId);

        var companyId = command.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("Шаблон события не найден");

        var status = template.AddStatus(
            command.Name,
            command.Color,
            command.IsStarted,
            command.IsFinal);

        await eventTemplateRepository.AddStatusAsync(status, ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Status {StatusId} added to event template {TemplateId}",
            status.Id,
            command.TemplateId);

        return status.Id;
    }
}
