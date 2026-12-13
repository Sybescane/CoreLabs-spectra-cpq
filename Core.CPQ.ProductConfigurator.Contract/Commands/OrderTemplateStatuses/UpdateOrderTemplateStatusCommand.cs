using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;

public sealed record UpdateOrderTemplateStatusCommand(
    CompanyContext Company,
    Guid StatusId,
    UpdateOrderTemplateStatusDto Dto)
    : ICommand;
