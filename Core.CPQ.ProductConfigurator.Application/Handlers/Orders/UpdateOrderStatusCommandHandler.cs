using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.Orders;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Orders;

internal sealed class UpdateOrderStatusCommandHandler(
    IProductConfiguratorUnitOfWork unitOfWork,
    IOrderRepository orderRepository,
    IOrderStatusRepository orderStatusRepository)
    : ICommandHandler<UpdateOrderStatusCommand>
{
    public async Task Handle(UpdateOrderStatusCommand command, CancellationToken ct = default)
    {
        var companyId = command.Context.CompanyId;

        var order = await orderRepository.GetWithStatus(command.OrderId, companyId, ct)
            ?? throw new NotFoundException<Order>(command.OrderId);

        var currentStatus = await orderStatusRepository.GetWithTransitionsAsync(order.CurrentStatusId, ct)
            ?? throw new InvalidOperationException("Текущий статус не найден");

        if (!currentStatus.CanTransitionTo(command.TargetStatusId))
            throw new ValidationException("Переход запрещён");

        var targetStatus = await orderStatusRepository.GetByIdAsync(command.TargetStatusId, ct)
            ?? throw new NotFoundException("Target status not found");

        if (targetStatus.CompanyId != companyId || targetStatus.OrderTemplateId != order.TemplateId)
            throw new ValidationException("Переход запрещён");

        order.SetStatus(targetStatus.Id, command.Context.MembershipId);
        orderRepository.Update(order);

        await unitOfWork.SaveChangesAsync(ct);
    }
}
