using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Queries.Orders;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Orders;

internal sealed class GetOrdersQueryHandler(
    IOrderRepository orderRepository,
    IFieldValueRepository fieldValueRepository,
    IOrderTemplateRepository orderTemplateRepository,
    ILogger<GetOrdersQueryHandler> logger)
    : IQueryHandler<GetOrdersQuery, List<OrderInfoResponse>>
{
    public async Task<List<OrderInfoResponse>> Handle(GetOrdersQuery query, CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;
        var orders = await orderRepository.GetAllWithStatus(companyId, ct);

        if (orders.Count == 0)
            return [];

        var orderIds = orders.Select(x => x.Id).ToList();
        
        var fields = await fieldValueRepository.GetByOwners(
            FieldValueOwnerType.Order,
            orderIds,
            companyId,
            ct);

        var fieldsByOrder = fields
            .GroupBy(x => x.OwnerId)
            .ToDictionary(x => x.Key, x => (IReadOnlyCollection<FieldValue>)x.ToList());

        var templateIds = orders.Select(x => x.TemplateId).Distinct().ToArray();
        var templates = await orderTemplateRepository.GetByIdsAsync(templateIds, ct);
        var templateDict = templates.ToDictionary(x => x.Id);

        var result = new List<OrderInfoResponse>(orders.Count);

        foreach (var order in orders)
        {
            if (!templateDict.TryGetValue(order.TemplateId, out var template))
                continue;

            result.Add(OrderResponseMapper.ToResponse(
                order,
                template,
                fieldsByOrder.GetValueOrDefault(order.Id) ?? []));
        }

        logger.LogInformation("GetOrders: returned {Count} orders", result.Count);

        return result;
    }
}
