using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.Event;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.Event;

/// <summary>
/// Запрос события по идентификатору.
/// </summary>
/// <param name="EventId">Идентификатор события.</param>
public sealed record GetEventQuery(CompanyContext Company, Guid EventId)
    : IQuery<EventResponse>;
