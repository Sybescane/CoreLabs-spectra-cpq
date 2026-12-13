using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;
using Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplates;

internal sealed class GetEventTemplateQueryHandler(
    IEventTemplateRepository eventTemplateRepository,
    ILogger<GetEventTemplateQueryHandler> logger)
    : IQueryHandler<GetEventTemplateQuery, EventTemplateDto>
{
    public async Task<EventTemplateDto> Handle(
        GetEventTemplateQuery query,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Getting event template {TemplateId}",
            query.Id);

        var companyId = query.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(query.Id, companyId, ct)
                       ?? throw new NotFoundException("EventTemplate not found");

        logger.LogInformation(
            "Event template {TemplateId} found",
            query.Id);

        return template.ToContract();
    }
}
