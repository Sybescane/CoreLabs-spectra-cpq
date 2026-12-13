using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;

public sealed record DeleteOrderTemplateStatusesCommand(
    CompanyContext Company,
    Guid TemplateId)
    : ICommand;
