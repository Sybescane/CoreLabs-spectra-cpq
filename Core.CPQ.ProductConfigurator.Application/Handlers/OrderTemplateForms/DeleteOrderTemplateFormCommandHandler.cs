using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateForms;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateForms;

internal sealed class DeleteOrderTemplateFormCommandHandler(
    IOrderTemplateRepository templateRepository,
    IFieldValueRepository fieldValueRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<DeleteOrderTemplateFormCommandHandler> logger)
    : ICommandHandler<DeleteOrderTemplateFormCommand>
{
    public async Task Handle(
        DeleteOrderTemplateFormCommand command,
        CancellationToken ct = default)
    {

        var companyId = command.Company.CompanyId;
        await using var tx = await unitOfWork.BeginTransactionAsync(ct);

        try
        {
            var template = await templateRepository.GetFull(command.TemplateId, companyId, ct)
                           ?? throw new NotFoundException("Template not found");

            var form = template.RemoveForm(command.FormId);

            //todo надо будет нахуй выпилить а сейчас используется для того чтобы при удалении формы из шаблона удалить все уже сохраненные значения полей в заказах
            await fieldValueRepository.DeleteByOwnerForm(
                FieldValueOwnerType.Order,
                form.Id,
                companyId,
                ct);

            templateRepository.DeleteForm(form);

            await unitOfWork.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }
}
