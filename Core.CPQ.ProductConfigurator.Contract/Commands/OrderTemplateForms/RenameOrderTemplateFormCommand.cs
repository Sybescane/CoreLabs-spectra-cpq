using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateForms;

public sealed record RenameOrderTemplateFormCommand(
    CompanyContext Company,
    Guid TemplateId,
    Guid FormId,
    string Name) : ICommand;
