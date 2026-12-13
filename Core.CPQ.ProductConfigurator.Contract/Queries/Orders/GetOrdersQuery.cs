using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.Orders;

public sealed record GetOrdersQuery(CompanyContext Company)
    : IQuery<List<OrderInfoResponse>>;
