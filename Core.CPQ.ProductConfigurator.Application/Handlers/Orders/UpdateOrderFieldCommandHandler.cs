using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Helpers;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.Orders;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Orders;

internal sealed class UpdateOrderFieldCommandHandler(
    IProductConfiguratorUnitOfWork unitOfWork,
    IOrderRepository orderRepository,
    IFieldValueRepository fieldValueRepository,
    IOrderTemplateRepository orderTemplateRepository,
    FieldConfigValidatorRegistry fieldConfigValidatorRegistry)
    : ICommandHandler<UpdateOrderFieldCommand>
{
    public async Task Handle(UpdateOrderFieldCommand command, CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;

        var order = await orderRepository.GetByIdAsync(command.OrderId, ct)
            ?? throw new NotFoundException<Order>(command.OrderId);

        if (order.CompanyId != companyId)
            throw new ForbiddenAccessException("Нет доступа");

        var template = await orderTemplateRepository.GetFull(order.TemplateId, companyId, ct)
            ?? throw new InvalidOperationException("Template not found");

        var field = template.Forms
            .SelectMany(f => f.Fields)
            .FirstOrDefault(f => f.Id == command.FieldId)
            ?? throw new ValidationException($"Field '{command.FieldId}' not found");

        var value = command.Value.Normalize();

        var validator = fieldConfigValidatorRegistry.GetValue(field.Type);
        var errors = new List<string>();

        await validator.Validate(field, value, field.Key, errors);

        if (errors.Count != 0)
            throw new ValidationException(string.Join(", ", errors));

        var fieldValue = await fieldValueRepository.GetSingle(
            FieldValueOwnerType.Order,
            command.OrderId,
            command.FieldId,
            companyId,
            ct) ?? throw new Exception("FieldValue not found");

        fieldValue.SetValue(value);
        fieldValueRepository.Update(fieldValue);

        await unitOfWork.SaveChangesAsync(ct);
    }
}
