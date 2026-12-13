using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplates;

internal sealed class UpdateEventTemplateCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<UpdateEventTemplateCommandHandler> logger)
    : ICommandHandler<UpdateEventTemplateCommand>
{
    /// <inheritdoc />
    public async Task Handle(
        UpdateEventTemplateCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Updating event template {TemplateId}",
            command.Id);

        var membershipId = command.Context.MembershipId;
        var companyId = command.Context.CompanyId;

        var existing = await eventTemplateRepository.GetFull(command.Id, companyId, ct)
                       ?? throw new NotFoundException("EventTemplate not found");

        existing.Rename(command.Name, membershipId);
        existing.ChangeDescription(command.Description, membershipId);

        await eventTemplateRepository.UpdateInfoAsync(
            existing.Id,
            existing.CompanyId,
            existing.Name,
            existing.Description,
            existing.AuditInfo.UpdatedAt,
            existing.AuditInfo.UpdatedBy,
            ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Event template {TemplateId} updated",
            command.Id);
    }
}
