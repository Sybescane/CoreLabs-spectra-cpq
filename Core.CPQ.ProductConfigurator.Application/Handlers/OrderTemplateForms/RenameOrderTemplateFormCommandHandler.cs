using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateForms;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateForms;

internal sealed class RenameOrderTemplateFormCommandHandler(
    IOrderTemplateRepository templateRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<RenameOrderTemplateFormCommandHandler> logger)
    : ICommandHandler<RenameOrderTemplateFormCommand>
{
    public async Task Handle(
        RenameOrderTemplateFormCommand command,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "RenameForm: template={TemplateId}, formId={FormId}, newName={NewName}",
            command.TemplateId,
            command.FormId,
            command.Name);

        var companyId = command.Company.CompanyId;
        var template = await templateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("Template not found");

        var form = template.RenameForm(command.FormId, command.Name);

        templateRepository.UpdateForm(form);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "RenameForm: renamed form {FormId} in template {TemplateId}",
            command.FormId,
            command.TemplateId);
    }
}
