using CoreLabs.Cqrs;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplates;

internal class CreateOrderTemplateCommandHandler(
    IOrderTemplateRepository orderTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<CreateOrderTemplateCommandHandler> logger)
    : ICommandHandler<CreateOrderTemplateCommand, OrderTemplateResponse>
{
    public async Task<OrderTemplateResponse> Handle(
        CreateOrderTemplateCommand command,
        CancellationToken ct = default)
    {
        var companyId = command.Context.CompanyId;
        var membershipId = command.Context.MembershipId;

        logger.LogInformation(
            "CreateOrderTemplate: company={CompanyId}",
            companyId);

        var existingNames = await orderTemplateRepository.GetNamesByPrefix(
            companyId,
            OrderTemplate.DefaultNameSearchPrefix,
            ct);

        var domainTemplate = OrderTemplate.CreateDefault(
            companyId,
            existingNames,
            membershipId);

        await orderTemplateRepository.AddAsync(domainTemplate, ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "CreateOrderTemplate: template {TemplateId} created",
            domainTemplate.Id);

        return OrderTemplateResponseMapper.ToResponse(domainTemplate);
    }
}
