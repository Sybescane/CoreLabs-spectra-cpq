namespace Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;

/// <summary>
/// Краткое представление шаблона события.
/// </summary>
/// <param name="Id">Идентификатор шаблона.</param>
/// <param name="Name">Название шаблона.</param>
/// <param name="Description">Описание шаблона.</param>
/// <param name="Created">Дата и время создания шаблона.</param>
/// <param name="Updated">Дата и время последнего изменения шаблона.</param>
/// <param name="Statuses">Статусы рабочего процесса шаблона.</param>
public sealed record EventTemplateShortResponse(
    Guid Id,
    string Name,
    string? Description,
    DateTime Updated,
    List<EventTemplateStatusShortResponse> Statuses);

/// <summary>
/// Краткое представление статуса шаблона события.
/// </summary>
/// <param name="Id">Идентификатор статуса.</param>
/// <param name="Name">Название статуса.</param>
/// <param name="Color">Цвет статуса.</param>
/// <param name="IsStarted">Признак начального статуса.</param>
/// <param name="IsFinal">Признак конечного статуса.</param>
public sealed record EventTemplateStatusShortResponse(
    Guid Id,
    string Name,
    string Color);
