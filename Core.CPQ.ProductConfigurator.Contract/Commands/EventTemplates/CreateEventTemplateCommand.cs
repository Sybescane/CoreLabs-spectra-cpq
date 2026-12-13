using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;
using Core.CPQ.ProductConfigurator.Contract.Models;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;

/// <summary>
/// Команда создания шаблона события.
/// </summary>
/// <param name="Name">Название шаблона.</param>
/// <param name="Description">Описание шаблона.</param>
/// <param name="Statuses">Определения статусов рабочего процесса.</param>
/// <param name="Fields">Определения полей шаблона.</param>
public record CreateEventTemplateCommand(
    RequestContext Context,
    string Name,
    string? Description,
    IReadOnlyCollection<EventStatusDto> Statuses,
    IReadOnlyCollection<FieldDefinitionDto> Fields) : ICommand<Guid>;
