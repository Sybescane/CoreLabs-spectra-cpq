using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateStatuses;

internal sealed class DeleteOrderTemplateStatusesCommandHandler(
    IOrderStatusRepository orderStatusRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : ICommandHandler<DeleteOrderTemplateStatusesCommand>
{
    public async Task Handle(DeleteOrderTemplateStatusesCommand command, CancellationToken ct = default)
    {
        await orderStatusRepository.DeleteByTemplateAsync(
            command.TemplateId,
            command.Company.CompanyId,
            ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
