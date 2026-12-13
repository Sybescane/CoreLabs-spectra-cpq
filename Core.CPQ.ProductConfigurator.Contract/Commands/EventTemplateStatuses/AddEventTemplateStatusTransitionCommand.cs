using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;

public sealed record AddEventTemplateStatusTransitionCommand(
    CompanyContext Company,
    Guid TemplateId,
    Guid FromStatusId,
    Guid TargetStatusId)
    : ICommand;
