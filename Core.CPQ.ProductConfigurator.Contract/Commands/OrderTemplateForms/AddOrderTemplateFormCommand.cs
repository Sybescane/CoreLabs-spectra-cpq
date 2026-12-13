using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateForms;

public sealed record AddOrderTemplateFormCommand(
    CompanyContext Company,
    Guid TemplateId,
    string Name) : ICommand;
