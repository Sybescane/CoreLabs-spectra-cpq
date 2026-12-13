using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Errors;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplates;

internal class GetOrderTemplateQueryHandler(
    IOrderTemplateRepository orderTemplateRepository,
    ILogger<GetOrderTemplateQueryHandler> logger)
    : IQueryHandler<GetOrderTemplateQuery, GetOrderTemplateResult>
{
    public async Task<GetOrderTemplateResult> Handle(
        GetOrderTemplateQuery query,
        CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;
        logger.LogInformation("GetOrderTemplate: id={TemplateId}, company={CompanyId}", query.TemplateId, companyId);
        var template = await orderTemplateRepository.GetFull(query.TemplateId, ct);

        if (template is null)
        {
            logger.LogWarning("GetOrderTemplate: template {TemplateId} not found (company {CompanyId})", query.TemplateId, companyId);
            return new OrderTemplateNotFoundError(query.TemplateId);
        }

        if (companyId != template.CompanyId)
        {
            logger.LogWarning("GetOrderTemplate: forbidden access to template {TemplateId} for company {CompanyId}", query.TemplateId, companyId);
            return new OrderTemplateAccessForbiddenError(query.TemplateId);
        }

        return OrderTemplateResponseMapper.ToResponse(template);
    }
}
