using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplateStatus;
using Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplateStatuses;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplateStatuses;

internal sealed class GetEventTemplateStatusesQueryHandler(
    IEventTemplateRepository eventTemplateRepository,
    ILogger<GetEventTemplateStatusesQueryHandler> logger)
    : IQueryHandler<GetEventTemplateStatusesQuery, List<EventStatusResponse>>
{
    public async Task<List<EventStatusResponse>> Handle(
        GetEventTemplateStatusesQuery query,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Getting statuses for event template {TemplateId}",
            query.TemplateId);

        var companyId = query.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(query.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("Шаблон события не найден");

        var statuses = template.Statuses
            .Select(x => x.ToResponse())
            .ToList();

        logger.LogInformation(
            "Found {StatusCount} statuses for event template {TemplateId}",
            statuses.Count,
            query.TemplateId);

        return statuses;
    }
}
