using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplates;

public record UpdateOrderTemplateInfoCommand(
    RequestContext Context,
    Guid Id,
    UpdateOrderTemplateInfoDto Dto) : ICommand;
