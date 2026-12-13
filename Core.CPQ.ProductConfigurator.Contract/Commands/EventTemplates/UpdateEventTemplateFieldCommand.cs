using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
namespace Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;

/// <summary>
/// Команда изменения поля шаблона события.
/// </summary>
/// <param name="TemplateId">Идентификатор шаблона.</param>
/// <param name="FieldId">Идентификатор поля.</param>
/// <param name="Key">Ключ поля.</param>
/// <param name="Name">Название поля.</param>
/// <param name="Description">Описание поля.</param>
/// <param name="IsRequired">Признак обязательного поля.</param>
/// <param name="Config">Конфигурация поля.</param>
public record UpdateEventTemplateFieldCommand(
    CompanyContext Company,
    Guid TemplateId,
    Guid FieldId,
    string Key,
    string Name,
    string? Description,
    bool IsRequired,
    object? Config) : ICommand;
