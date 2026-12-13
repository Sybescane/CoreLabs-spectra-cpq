using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplates;

internal sealed class DeleteEventTemplateCommandHandler(
    IEventTemplateRepository eventTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<DeleteEventTemplateCommandHandler> logger)
    : ICommandHandler<DeleteEventTemplateCommand>
{
    public async Task Handle(
        DeleteEventTemplateCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Deleting event template {TemplateId}",
            command.Id);

        var companyId = command.Company.CompanyId;

        _ = await eventTemplateRepository.GetFull(command.Id, companyId, ct)
            ?? throw new NotFoundException("EventTemplate not found");

        await eventTemplateRepository.DeleteAsync(command.Id, ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Event template {TemplateId} deleted",
            command.Id);
    }
}
