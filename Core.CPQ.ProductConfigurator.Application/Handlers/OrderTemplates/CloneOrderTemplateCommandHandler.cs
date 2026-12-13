using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplates;

internal class CloneOrderTemplateCommandHandler(
    IOrderTemplateRepository orderTemplateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<CloneOrderTemplateCommandHandler> logger)
    : ICommandHandler<CloneOrderTemplateCommand, OrderTemplateResponse>
{
    public async Task<OrderTemplateResponse> Handle(
        CloneOrderTemplateCommand command,
        CancellationToken ct = default)
    {
        var membershipId = command.Context.MembershipId;
        var companyId = command.Context.CompanyId;
        logger.LogInformation(
            "CloneOrderTemplate: sourceId={TemplateId}, company={CompanyId}",
            command.TemplateId,
            companyId);

        var source = await orderTemplateRepository.GetFull(command.TemplateId, companyId, ct);

        if (source is null)
        {
            logger.LogWarning(
                "CloneOrderTemplate: template {TemplateId} not found",
                command.TemplateId);
            throw new NotFoundException();
        }

        var existingNames = await orderTemplateRepository.GetNamesByPrefix(
            source.CompanyId,
            source.CopyNameSearchPrefix,
            ct);

        var clonedTemplate = source.Copy(existingNames, membershipId);

        await orderTemplateRepository.AddAsync(clonedTemplate, ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "CloneOrderTemplate: template {SourceId} cloned to {NewId}",
            command.TemplateId,
            clonedTemplate.Id);

        return OrderTemplateResponseMapper.ToResponse(clonedTemplate);
    }
}
