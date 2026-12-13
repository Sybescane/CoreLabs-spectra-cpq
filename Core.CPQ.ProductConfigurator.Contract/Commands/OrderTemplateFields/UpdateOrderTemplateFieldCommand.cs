using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateFields;

public sealed record UpdateOrderTemplateFieldCommand(
    CompanyContext Company,
    Guid TemplateId,
    Guid FieldId,
    string Key,
    string Name,
    string? Description,
    bool IsRequired,
    object? Config) : ICommand;
