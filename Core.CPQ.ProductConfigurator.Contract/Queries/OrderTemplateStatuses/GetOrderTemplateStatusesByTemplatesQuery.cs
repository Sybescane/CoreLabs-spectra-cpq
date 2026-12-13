using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateStatuses;

public sealed record GetOrderTemplateStatusesByTemplatesQuery(
    CompanyContext Company,
    Guid[] TemplateIds)
    : IQuery<List<StatusResponse>>;
