using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Errors;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplates;

public record GetOrderTemplateQuery(CompanyContext Company, Guid TemplateId) : IQuery<GetOrderTemplateResult>;

public union GetOrderTemplateResult(
    OrderTemplateResponse,
    OrderTemplateNotFoundError,
    OrderTemplateAccessForbiddenError);
