using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplateStatuses;

internal sealed class AddEventTemplateStatusTransitionCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<AddEventTemplateStatusTransitionCommandHandler> logger)
    : ICommandHandler<AddEventTemplateStatusTransitionCommand>
{
    public async Task Handle(
        AddEventTemplateStatusTransitionCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Adding status transition {FromStatusId} -> {TargetStatusId} to event template {TemplateId}",
            command.FromStatusId,
            command.TargetStatusId,
            command.TemplateId);

        var companyId = command.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("Шаблон события не найден");

        var transitionAdded = template.AddTransition(
            command.FromStatusId,
            command.TargetStatusId);

        if (transitionAdded)
        {
            await eventTemplateRepository.AddTransitionAsync(
                command.FromStatusId,
                command.TargetStatusId,
                ct);
        }

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Status transition {FromStatusId} -> {TargetStatusId} added to event template {TemplateId}",
            command.FromStatusId,
            command.TargetStatusId,
            command.TemplateId);
    }
}
