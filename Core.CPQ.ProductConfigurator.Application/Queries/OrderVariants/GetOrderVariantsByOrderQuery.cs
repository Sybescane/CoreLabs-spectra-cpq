using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Application.Dto.OrderVariants;

namespace Core.CPQ.ProductConfigurator.Application.Queries.OrderVariants;

public sealed record GetOrderVariantsByOrderQuery(
    CompanyContext Company,
    Guid OrderId)
    : IQuery<List<OrderVariantResponse>>;
