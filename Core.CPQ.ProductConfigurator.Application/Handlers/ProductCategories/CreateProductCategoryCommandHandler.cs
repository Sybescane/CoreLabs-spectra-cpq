using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.ProductCategories;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.ProductCategories;

internal sealed class CreateProductCategoryCommandHandler(
    IProductCategoryRepository categoryRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : ICommandHandler<CreateProductCategoryCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateProductCategoryCommand command,
        CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;

        if (command.ParentId.HasValue)
        {
            var parent = await categoryRepository.GetByIdAndCompanyAsync(command.ParentId.Value, companyId, ct);
            if (parent is null)
                throw new InvalidOperationException("Родительская категория не найдена.");
        }

        var exists = await categoryRepository.ExistsByNameInParentAsync(
            companyId,
            command.ParentId,
            command.Name,
            ct);
        if (exists)
            throw new InvalidDataException(
                $"Папка с {command.Name} уже существует. Имя должно быть уникально среди данной вложенности");

        var category = ProductCategory.Create(companyId, command.Name, command.ParentId);

        await categoryRepository.AddAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return category.Id;
    }
}
