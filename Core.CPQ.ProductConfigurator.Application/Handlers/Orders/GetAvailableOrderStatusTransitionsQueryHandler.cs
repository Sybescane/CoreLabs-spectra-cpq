using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Queries.Orders;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Orders;

internal sealed class GetAvailableOrderStatusTransitionsQueryHandler(
    IOrderRepository orderRepository,
    IOrderStatusRepository orderStatusRepository)
    : IQueryHandler<GetAvailableOrderStatusTransitionsQuery, List<AvailableStatusTransitionsResponse>>
{
    public async Task<List<AvailableStatusTransitionsResponse>> Handle(
        GetAvailableOrderStatusTransitionsQuery query,
        CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;

        var order = await orderRepository.GetWithStatus(query.OrderId, companyId, ct)
            ?? throw new NotFoundException<Order>(query.OrderId);

        _ = await orderStatusRepository.GetByIdAsync(order.CurrentStatusId, ct)
            ?? throw new NotFoundException("Текущий статус не найден");

        return await orderStatusRepository.GetAvailableTransitionsAsync(order.CurrentStatusId, ct);
    }
}
