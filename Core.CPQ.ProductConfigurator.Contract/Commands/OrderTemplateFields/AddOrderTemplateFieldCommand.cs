using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Errors;
using Core.CPQ.ProductConfigurator.Contract.Models;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateFields;

public sealed record AddOrderTemplateFieldCommand(
    CompanyContext Company,
    Guid TemplateId,
    Guid FormId,
    string Type) : ICommand<AddOrderTemplateFieldResult>;

public union AddOrderTemplateFieldResult(
    FieldDefinitionDto,
    OrderTemplateNotFoundError,
    UnknownOrderTemplateFieldTypeError);
