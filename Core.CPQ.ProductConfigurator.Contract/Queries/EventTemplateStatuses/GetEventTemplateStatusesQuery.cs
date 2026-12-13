using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplateStatus;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplateStatuses;

public sealed record GetEventTemplateStatusesQuery(CompanyContext Company, Guid TemplateId)
    : IQuery<List<EventStatusResponse>>;
