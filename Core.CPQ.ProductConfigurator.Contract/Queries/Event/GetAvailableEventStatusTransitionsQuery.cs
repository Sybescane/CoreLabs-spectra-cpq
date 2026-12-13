using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.Event;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.Event;

/// <summary>
/// Запрос доступных переходов статуса события.
/// </summary>
/// <param name="EventId">Идентификатор события.</param>
public sealed record GetAvailableEventStatusTransitionsQuery(CompanyContext Company, Guid EventId)
    : IQuery<List<AvailableEventStatusTransitionResponse>>;
