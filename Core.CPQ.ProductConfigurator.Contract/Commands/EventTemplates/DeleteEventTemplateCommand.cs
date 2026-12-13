using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplates;

public record DeleteEventTemplateCommand(CompanyContext Company, Guid Id) : ICommand;
