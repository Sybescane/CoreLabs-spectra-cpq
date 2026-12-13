using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;

public sealed record AddOrderTemplateStatusTransitionCommand(
    CompanyContext Company,
    Guid FromStatusId,
    Guid TargetStatusId)
    : ICommand;
