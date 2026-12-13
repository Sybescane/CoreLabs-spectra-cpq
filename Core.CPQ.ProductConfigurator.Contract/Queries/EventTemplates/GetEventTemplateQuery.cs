using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplates;

public record GetEventTemplateQuery(CompanyContext Company, Guid Id) : IQuery<EventTemplateDto>;
