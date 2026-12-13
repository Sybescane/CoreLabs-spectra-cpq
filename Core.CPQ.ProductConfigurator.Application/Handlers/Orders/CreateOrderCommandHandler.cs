using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Application.Helpers;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Security;
using Core.CPQ.ProductConfigurator.Contract.Commands.Orders;
using Core.CPQ.ProductConfigurator.Contract.Exceptions;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Orders;

internal sealed class CreateOrderCommandHandler(
    IProductConfiguratorUnitOfWork unitOfWork,
    IOrderRepository orderRepository,
    IFieldValueRepository fieldValueRepository,
    IOrderTemplateRepository orderTemplateRepository,
    IOrderStatusRepository orderStatusRepository,
    ILogger<CreateOrderCommandHandler> logger)
    : ICommandHandler<CreateOrderCommand, Guid>
{
    public async Task<Guid> Handle(CreateOrderCommand command, CancellationToken ct = default)
    {
        var companyId = command.Context.CompanyId;
        var membershipId = command.Context.MembershipId;

        var template = await orderTemplateRepository.GetFull(command.Request.TemplateId, ct)
            ?? throw new Exception("Template not found");
        OwnershipGuard.EnsureCompany(template.CompanyId, companyId);

        var defaultStatus = await orderStatusRepository.GetDefaultStatusAsync(command.Request.TemplateId, ct)
            ?? throw new NotFoundException("Default status not found");
        OwnershipGuard.EnsureCompany(defaultStatus.CompanyId, companyId);

        const int maxAttempts = 3;

        for (var attempt = 0; attempt < maxAttempts; attempt++)
        {
            var number = (await orderRepository.GetMaxNumber(companyId, ct) ?? 0) + 1;

            var order = Order.Create(
                companyId,
                number,
                template.Id,
                defaultStatus.Id,
                membershipId);

            var fieldValues = template.Forms
                .SelectMany(form => form.Fields
                    .OrderBy(field => field.Order)
                    .Select(field =>
                    {
                        var fieldValue = FieldValue.Create(
                            order.CompanyId,
                            order.FieldValueOwnerType,
                            order.Id,
                            field.Id,
                            form.Id);

                        fieldValue.SetValue(field.Config.GetDefaultValue());

                        return fieldValue;
                    }))
                .ToArray();

            try
            {
                await orderRepository.AddAsync(order, ct);
                await fieldValueRepository.AddRangeAsync(fieldValues, ct);
                await unitOfWork.SaveChangesAsync(ct);

                return order.Id;
            }
            catch (UniqueConstraintViolationException)
            {
                logger.LogWarning(
                    "Order number conflict for company {CompanyId}, attempt {Attempt}",
                    companyId,
                    attempt + 1);
            }
        }

        throw new OrderNumberConflictException();
    }
}
