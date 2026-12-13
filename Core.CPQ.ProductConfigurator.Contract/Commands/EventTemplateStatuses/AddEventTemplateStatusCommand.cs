using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
namespace Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;

/// <summary>
/// Команда добавления статуса в шаблон события.
/// </summary>
/// <param name="TemplateId">Идентификатор шаблона события.</param>
/// <param name="Name">Название статуса.</param>
/// <param name="Color">Цвет статуса.</param>
/// <param name="IsStarted">Признак начального статуса.</param>
/// <param name="IsFinal">Признак конечного статуса.</param>
public sealed record AddEventTemplateStatusesCommand(
    CompanyContext Company,
    Guid TemplateId,
    string Name,
    string Color,
    bool IsStarted,
    bool IsFinal)
    : ICommand<Guid>;
