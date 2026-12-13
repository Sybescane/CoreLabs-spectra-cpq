using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Queries.Orders;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Orders;

internal sealed class GetOrderQueryHandler(
    IOrderRepository orderRepository,
    IFieldValueRepository fieldValueRepository,
    IOrderTemplateRepository orderTemplateRepository)
    : IQueryHandler<GetOrderQuery, OrderInfoResponse>
{
    // TODO: после изменения доменной модели заменить на прямой запрос в бд без маппинга
    public async Task<OrderInfoResponse> Handle(GetOrderQuery query, CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;

        var order = await orderRepository.GetWithStatus(query.OrderId, companyId, ct)
            ?? throw new NotFoundException<Order>(query.OrderId);

        var template = await orderTemplateRepository.GetFull(order.TemplateId, companyId, ct)
            ?? throw new Exception("Template not found");

        var fields = await fieldValueRepository.GetByOwner(
            FieldValueOwnerType.Order,
            query.OrderId,
            companyId,
            ct);

        return OrderResponseMapper.ToResponse(order, template, fields);
    }
}
