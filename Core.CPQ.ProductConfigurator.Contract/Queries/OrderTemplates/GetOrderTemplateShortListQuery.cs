using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplates;

public record GetOrderTemplateShortListQuery(CompanyContext Company) : IQuery<List<OrderTemplateShortResponse>>;
