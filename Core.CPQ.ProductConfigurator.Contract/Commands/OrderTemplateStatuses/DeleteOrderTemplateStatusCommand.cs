using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;

public sealed record DeleteOrderTemplateStatusCommand(
    CompanyContext Company,
    Guid StatusId)
    : ICommand;
