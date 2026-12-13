using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;

public sealed record AddOrderTemplateStatusCommand(
    CompanyContext Company,
    Guid TemplateId,
    CreateOrderTemplateStatusDto Dto)
    : ICommand<Guid>;
