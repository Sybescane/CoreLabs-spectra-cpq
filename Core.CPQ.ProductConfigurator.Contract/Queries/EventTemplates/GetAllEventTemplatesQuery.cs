using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplates;

/// <summary>
/// Запрос краткого списка шаблонов событий.
/// </summary>
public record GetAllEventTemplatesShortQuery(CompanyContext Company) : IQuery<List<EventTemplateShortResponse>>;
