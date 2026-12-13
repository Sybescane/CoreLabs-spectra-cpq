using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateStatuses;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateStatuses;

internal sealed class GetOrderTemplateStatusesQueryHandler(
    IOrderTemplateRepository orderTemplateRepository,
    IOrderStatusRepository orderStatusRepository)
    : IQueryHandler<GetOrderTemplateStatusesQuery, List<StatusResponse>>
{
    public async Task<List<StatusResponse>> Handle(
        GetOrderTemplateStatusesQuery query,
        CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;

        var template = await orderTemplateRepository.GetFull(query.TemplateId, companyId, ct)
            ?? throw new NotFoundException("Шаблон типа заказа не найден");

        // TODO: получать только нужные данные и не маппить
        var statuses = await orderStatusRepository.GetByTemplateIdAsync(query.TemplateId, ct);
        return statuses.Select(OrderTemplateStatusResponseMapper.ToResponse).ToList();
    }
}
