using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.Event;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.Event;

/// <summary>
/// Запрос краткого списка событий за период.
/// </summary>
/// <param name="From">Начало периода.</param>
/// <param name="To">Окончание периода.</param>
public sealed record GetEventsShortQuery(
    CompanyContext Company,
    DateTimeOffset From,
    DateTimeOffset To)
    : IQuery<List<EventShortResponse>>;
