using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplates;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplates;

internal class GetOrderTemplateShortListQueryHandler(
    IOrderTemplateRepository orderTemplateRepository)
    : IQueryHandler<GetOrderTemplateShortListQuery, List<OrderTemplateShortResponse>>
{
    public Task<List<OrderTemplateShortResponse>> Handle(
        GetOrderTemplateShortListQuery query,
        CancellationToken ct = default)
    {
        return orderTemplateRepository.GetShortList(query.Company.CompanyId, ct);
    }
}
