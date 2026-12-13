using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplates;

internal class UpdateOrderTemplateInfoCommandHandler(
    IOrderTemplateRepository orderTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<UpdateOrderTemplateInfoCommandHandler> logger)
    : ICommandHandler<UpdateOrderTemplateInfoCommand>
{
    public async Task Handle(
        UpdateOrderTemplateInfoCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "UpdateOrderTemplate: id={Id}, name={Name}, company={CompanyId}",
            command.Id,
            command.Dto.Name,
            command.Context.CompanyId);

        var template = await orderTemplateRepository.GetByIdAsync(command.Id, ct);

        if (template is null)
        {
            throw new NotFoundException($"Шаблон {command.Id} не найден");
        }

        if (template.CompanyId != command.Context.CompanyId)
            throw new ForbiddenAccessException();

        var membershipId = command.Context.MembershipId;

        template.Rename(command.Dto.Name, membershipId);
        template.ChangeDescription(command.Dto.Description, membershipId);

        orderTemplateRepository.Update(template);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("UpdateOrderTemplate: template {Id} updated", command.Id);
    }
}
