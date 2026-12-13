using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateForms;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateForms;

internal sealed class AddOrderTemplateFormCommandHandler(
    IOrderTemplateRepository templateRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : ICommandHandler<AddOrderTemplateFormCommand>
{
    public async Task Handle(
        AddOrderTemplateFormCommand command,
        CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;
        var template = await templateRepository.GetFull(command.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("Template not found");

        var form = template.AddForm(command.Name);

        templateRepository.AddForm(form);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
