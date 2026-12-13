using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;
using Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplates;

internal sealed class GetAllEventTemplatesShortQueryHandler(
    IEventTemplateRepository eventTemplateRepository,
    ILogger<GetAllEventTemplatesShortQueryHandler> logger)
    : IQueryHandler<GetAllEventTemplatesShortQuery, List<EventTemplateShortResponse>>
{
    /// <inheritdoc />
    public async Task<List<EventTemplateShortResponse>> Handle(
        GetAllEventTemplatesShortQuery query,
        CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;

        logger.LogInformation(
            "Getting event templates for company {CompanyId}",
            companyId);

        var result = await eventTemplateRepository.GetShortListAsync(companyId, ct);

        logger.LogInformation(
            "Found {TemplateCount} event templates for company {CompanyId}",
            result.Count,
            companyId);

        return result;
    }
}
