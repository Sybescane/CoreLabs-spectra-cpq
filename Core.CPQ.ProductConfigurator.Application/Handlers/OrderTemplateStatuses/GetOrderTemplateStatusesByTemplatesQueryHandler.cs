using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateStatuses;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateStatuses;

internal sealed class GetOrderTemplateStatusesByTemplatesQueryHandler(
    IOrderStatusRepository orderStatusRepository)
    : IQueryHandler<GetOrderTemplateStatusesByTemplatesQuery, List<StatusResponse>>
{
    public async Task<List<StatusResponse>> Handle(
        GetOrderTemplateStatusesByTemplatesQuery query,
        CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;
        var statuses = await orderStatusRepository.GetByTemplateIdsAsync(query.TemplateIds, ct);

        return statuses
            .Where(x => x.CompanyId == companyId)
            .Select(OrderTemplateStatusResponseMapper.ToResponse)
            .ToList();
    }
}
