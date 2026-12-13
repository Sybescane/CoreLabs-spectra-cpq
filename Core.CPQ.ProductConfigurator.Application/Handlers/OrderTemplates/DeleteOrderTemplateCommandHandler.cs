using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplates;

internal class DeleteOrderTemplateCommandHandler(
    IOrderTemplateRepository orderTemplateRepository,
    ILogger<DeleteOrderTemplateCommandHandler> logger)
    : ICommandHandler<DeleteOrderTemplateCommand>
{
    public async Task Handle(
        DeleteOrderTemplateCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation("DeleteOrderTemplate: id={Id}", command.Id);

        var template = await orderTemplateRepository.GetByIdAsync(command.Id, ct);

        if (template is null)
        {
            throw new NotFoundException($"Шаблон {command.Id} не найден");
        }

        if (template.CompanyId != command.Company.CompanyId)
            throw new ForbiddenAccessException();

        await orderTemplateRepository.DeleteAsync(command.Id, ct);
    }
}
