using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
namespace Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;

/// <summary>
/// Команда изменения основной информации шаблона события.
/// </summary>
/// <param name="Id">Идентификатор шаблона.</param>
/// <param name="Name">Новое название шаблона.</param>
/// <param name="Description">Новое описание шаблона.</param>
public record UpdateEventTemplateCommand(
    RequestContext Context,
    Guid Id,
    string Name,
    string? Description) : ICommand;
