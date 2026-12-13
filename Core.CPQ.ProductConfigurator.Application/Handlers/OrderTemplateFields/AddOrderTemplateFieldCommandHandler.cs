using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateFields;
using Core.CPQ.ProductConfigurator.Contract.Errors;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateFields;

internal sealed class AddOrderTemplateFieldCommandHandler(
    IOrderTemplateRepository templateRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : ICommandHandler<AddOrderTemplateFieldCommand, AddOrderTemplateFieldResult>
{
    public async Task<AddOrderTemplateFieldResult> Handle(
        AddOrderTemplateFieldCommand command,
        CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;
        var template = await templateRepository.GetFull(command.TemplateId, companyId, ct);

        if (template is null)
            return new OrderTemplateNotFoundError(command.TemplateId);

        if (!TryMapFieldType(command.Type, out var fieldType))
            return new UnknownOrderTemplateFieldTypeError(command.Type);

        var formField = template.AddDefaultFieldToForm(
            command.FormId,
            fieldType);

        templateRepository.AddFormField(command.FormId, formField);
        await unitOfWork.SaveChangesAsync(ct);

        return formField.ToContract(template.CompanyId);
    }

    private static bool TryMapFieldType(string type, out FieldType fieldType)
    {
        fieldType = type switch
        {
            "Text" => FieldType.Text,
            "Number" => FieldType.Number,
            "Switch" => FieldType.Switch,
            "Select" => FieldType.Select,
            "Date" => FieldType.Date,
            "User" => FieldType.User,
            _ => default
        };

        return Enum.IsDefined(fieldType) &&
               type is "Text" or "Number" or "Switch" or "Select" or "Date" or "User";
    }
}
