using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.Orders;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Orders;

internal sealed class DeleteOrderCommandHandler(
    IProductConfiguratorUnitOfWork unitOfWork,
    IOrderRepository orderRepository,
    IFieldValueRepository fieldValueRepository)
    : ICommandHandler<DeleteOrderCommand>
{
    public async Task Handle(DeleteOrderCommand command, CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;

        var order = await orderRepository.GetByIdAsync(command.OrderId, ct)
            ?? throw new NotFoundException<Order>(command.OrderId);

        if (order.CompanyId != companyId)
            throw new ForbiddenAccessException("Нет доступа");

        await fieldValueRepository.DeleteByOwner(
            FieldValueOwnerType.Order,
            command.OrderId,
            companyId,
            ct);

        orderRepository.Delete(order);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
