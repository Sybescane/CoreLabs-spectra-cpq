using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.ProductCategories;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.ProductCategories;

internal sealed class DeleteProductCategoryCommandHandler(
    IProductCategoryRepository categoryRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : ICommandHandler<DeleteProductCategoryCommand>
{
    public async Task Handle(
        DeleteProductCategoryCommand command,
        CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;

        var category = await categoryRepository.GetByIdAndCompanyAsync(command.CategoryId, companyId, ct);
        if (category is null)
            throw new InvalidOperationException("Category not found.");

        var hasChildren = await categoryRepository.HasChildrenAsync(command.CategoryId, ct);
        if (hasChildren)
            throw new InvalidOperationException(
                "Нельзя удалить категорию, которая содержит подкатегории. Удалите сначала все вложенные элементы.");

        await categoryRepository.DeleteAsync(category.Id, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
