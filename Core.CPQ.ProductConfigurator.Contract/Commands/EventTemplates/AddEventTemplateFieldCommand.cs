using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Models;
using Core.CPQ.ProductConfigurator.Contract.Models.Enums;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;

/// <summary>
/// Команда добавления поля в шаблон события.
/// </summary>
/// <param name="TemplateId">Идентификатор шаблона события.</param>
/// <param name="Type">Тип добавляемого поля.</param>
public record AddEventTemplateFieldCommand(
    CompanyContext Company,
    Guid TemplateId,
    FieldLogicalType Type) : ICommand<FieldDefinitionDto>;
