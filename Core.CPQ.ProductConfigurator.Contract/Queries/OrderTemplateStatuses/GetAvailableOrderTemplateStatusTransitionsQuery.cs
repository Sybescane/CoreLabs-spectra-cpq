using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateStatuses;

public sealed record GetAvailableOrderTemplateStatusTransitionsQuery(
    CompanyContext Company,
    Guid StatusId)
    : IQuery<List<AvailableStatusTransitionsResponse>>;
