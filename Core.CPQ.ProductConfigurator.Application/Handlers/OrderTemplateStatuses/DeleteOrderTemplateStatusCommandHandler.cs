using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateStatuses;

internal sealed class DeleteOrderTemplateStatusCommandHandler(
    IOrderStatusRepository orderStatusRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : ICommandHandler<DeleteOrderTemplateStatusCommand>
{
    public async Task Handle(DeleteOrderTemplateStatusCommand command, CancellationToken ct = default)
    {
        var status = await orderStatusRepository.GetByIdAsync(command.StatusId, ct)
            ?? throw new NotFoundException<OrderStatus>(command.StatusId);

        if (status.CompanyId != command.Company.CompanyId)
            throw new ForbiddenAccessException("Нет доступа");

        if (status.IsStarted)
            throw new InvalidOperationException("Нельзя удалить стартовый статус");

        orderStatusRepository.Delete(status);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
