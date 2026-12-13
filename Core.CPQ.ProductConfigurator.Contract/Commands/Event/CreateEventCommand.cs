using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
namespace Core.CPQ.ProductConfigurator.Contract.Commands.Event;

/// <summary>
/// Команда создания события по шаблону.
/// </summary>
/// <param name="EventTemplateId">Идентификатор шаблона события.</param>
/// <param name="StartedAt">Дата и время начала события.</param>
/// <param name="EndsAt">Дата и время окончания события.</param>
/// <param name="EventData">Значения пользовательских полей события.</param>
public sealed record CreateEventCommand(
    RequestContext Context,
    Guid EventTemplateId,
    DateTimeOffset StartedAt,
    DateTimeOffset EndsAt,
    object? EventData)
    : ICommand<Guid>;
