using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
namespace Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;

/// <summary>
/// Команда изменения статуса шаблона события.
/// </summary>
/// <param name="TemplateId">Идентификатор шаблона события.</param>
/// <param name="StatusId">Идентификатор статуса.</param>
/// <param name="Name">Новое название статуса.</param>
/// <param name="Color">Новый цвет статуса.</param>
/// <param name="IsStarted">Признак начального статуса.</param>
/// <param name="IsFinal">Признак конечного статуса.</param>
public sealed record UpdateEventTemplateStatusCommand(
    CompanyContext Company,
    Guid TemplateId,
    Guid StatusId,
    string Name,
    string Color,
    bool IsStarted,
    bool IsFinal)
    : ICommand;
