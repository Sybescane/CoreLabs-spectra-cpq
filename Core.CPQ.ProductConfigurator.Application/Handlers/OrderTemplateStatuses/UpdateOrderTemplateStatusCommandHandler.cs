using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateStatuses;

internal sealed class UpdateOrderTemplateStatusCommandHandler(
    IOrderTemplateRepository orderTemplateRepository,
    IOrderStatusRepository orderStatusRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : ICommandHandler<UpdateOrderTemplateStatusCommand>
{
    public async Task Handle(UpdateOrderTemplateStatusCommand command, CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;
        var status = await orderStatusRepository.GetByIdAsync(command.StatusId, ct)
            ?? throw new NotFoundException("Статус не найден");

        if (status.CompanyId != companyId)
            throw new ForbiddenAccessException("Нет доступа");

        var template = await orderTemplateRepository.GetFull(status.OrderTemplateId, companyId, ct)
            ?? throw new NotFoundException("Шаблон типа заказа не найден");

        var updatedStatus = template.UpdateStatus(
            command.StatusId,
            command.Dto.Name,
            command.Dto.Color,
            command.Dto.IsStarted,
            command.Dto.IsFinal);

        await orderStatusRepository.UpdateAsync(updatedStatus, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
