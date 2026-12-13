using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;

public record DeleteEventTemplateFieldCommand(CompanyContext Company, Guid TemplateId, Guid FieldId) : ICommand;
