using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderTemplateStatuses;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateStatuses;

internal sealed class AddOrderTemplateStatusCommandHandler(
    IOrderTemplateRepository orderTemplateRepository,
    IOrderStatusRepository orderStatusRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : ICommandHandler<AddOrderTemplateStatusCommand, Guid>
{
    public async Task<Guid> Handle(AddOrderTemplateStatusCommand command, CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;

        var template = await orderTemplateRepository.GetFull(command.TemplateId, companyId, ct)
            ?? throw new NotFoundException("Шаблон типа заказа не найден");

        var status = template.AddStatus(
            command.Dto.Name,
            command.Dto.Color,
            command.Dto.IsStarted,
            command.Dto.IsFinal);

        await orderStatusRepository.AddAsync(status, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return status.Id;
    }
}
