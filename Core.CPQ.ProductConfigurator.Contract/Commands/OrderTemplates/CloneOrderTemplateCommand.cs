using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplates;

public record CloneOrderTemplateCommand(RequestContext Context, Guid TemplateId) : ICommand<OrderTemplateResponse>;
