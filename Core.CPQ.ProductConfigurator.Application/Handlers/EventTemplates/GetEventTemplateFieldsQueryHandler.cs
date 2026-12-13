using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplates;
using Microsoft.Extensions.Logging;
using ContractFieldDefinitionDto = Core.CPQ.ProductConfigurator.Contract.Models.FieldDefinitionDto;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.EventTemplates;

internal sealed class GetEventTemplateFieldsQueryHandler(
    IEventTemplateRepository eventTemplateRepository,
    ILogger<GetEventTemplateFieldsQueryHandler> logger)
    : IQueryHandler<GetEventTemplateFieldsQuery, List<ContractFieldDefinitionDto>>
{
    public async Task<List<ContractFieldDefinitionDto>> Handle(
        GetEventTemplateFieldsQuery query,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Getting fields for event template {TemplateId}",
            query.TemplateId);

        var companyId = query.Company.CompanyId;

        var template = await eventTemplateRepository.GetFull(query.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("EventTemplate not found");

        var fields = template.Fields
            .OrderBy(x => x.Order)
            .Select(x => x.ToContract(template.CompanyId))
            .ToList();

        logger.LogInformation(
            "Found {FieldCount} fields for event template {TemplateId}",
            fields.Count,
            query.TemplateId);

        return fields;
    }
}
