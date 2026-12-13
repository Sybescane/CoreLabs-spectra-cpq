using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.EventTemplateStatuses;

public sealed record DeleteEventTemplateStatusCommand(
    CompanyContext Company,
    Guid TemplateId,
    Guid StatusId)
    : ICommand;
