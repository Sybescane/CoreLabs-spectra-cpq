using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplates;

public record DeleteOrderTemplateCommand(CompanyContext Company, Guid Id) : ICommand;
