using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateStatuses;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateStatuses;

internal sealed class GetAvailableOrderTemplateStatusTransitionsQueryHandler(
    IOrderStatusRepository orderStatusRepository)
    : IQueryHandler<GetAvailableOrderTemplateStatusTransitionsQuery, List<AvailableStatusTransitionsResponse>>
{
    public async Task<List<AvailableStatusTransitionsResponse>> Handle(
        GetAvailableOrderTemplateStatusTransitionsQuery query,
        CancellationToken ct = default)
    {
        var status = await orderStatusRepository.GetByIdAsync(query.StatusId, ct)
            ?? throw new NotFoundException("Текущий статус не найден");

        if (status.CompanyId != query.Company.CompanyId)
            throw new ForbiddenAccessException("Нет доступа");

        return await orderStatusRepository.GetAvailableTransitionsAsync(query.StatusId, ct);
    }
}
