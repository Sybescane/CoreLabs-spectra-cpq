using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateFields;

public sealed record DeleteOrderTemplateFieldCommand(
    CompanyContext  Company,
    Guid TemplateId,
    Guid FieldId) : ICommand;
