using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateStatuses;

internal sealed class AddOrderTemplateStatusTransitionCommandHandler(
    IOrderStatusRepository orderStatusRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : ICommandHandler<AddOrderTemplateStatusTransitionCommand>
{
    public async Task Handle(AddOrderTemplateStatusTransitionCommand command, CancellationToken ct = default)
    {
        var fromStatus = await orderStatusRepository.GetByIdAsync(command.FromStatusId, ct)
            ?? throw new NotFoundException($"Статус не найден {command.FromStatusId}");
        var targetStatus = await orderStatusRepository.GetByIdAsync(command.TargetStatusId, ct)
            ?? throw new NotFoundException($"Статус не найден {command.TargetStatusId}");

        EnsureCanManageTransition(command.Company, fromStatus, targetStatus);
        fromStatus.AllowTransitionTo(targetStatus);

        await orderStatusRepository.AddTransitionAsync(command.FromStatusId, command.TargetStatusId, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private static void EnsureCanManageTransition(
        CompanyContext company,
        OrderStatus fromStatus,
        OrderStatus targetStatus)
    {
        if (fromStatus.CompanyId != company.CompanyId || targetStatus.CompanyId != company.CompanyId)
            throw new ForbiddenAccessException("Нет доступа");

        if (fromStatus.OrderTemplateId != targetStatus.OrderTemplateId)
            throw new InvalidOperationException("Статусы принадлежат разным шаблонам");
    }
}
