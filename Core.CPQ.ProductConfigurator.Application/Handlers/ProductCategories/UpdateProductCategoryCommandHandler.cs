using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Commands.ProductCategories;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.ProductCategories;

internal sealed class UpdateProductCategoryCommandHandler(
    IProductCategoryRepository categoryRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : ICommandHandler<UpdateProductCategoryCommand>
{
    public async Task Handle(
        UpdateProductCategoryCommand command,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.CategoryName))
            throw new InvalidDataException("Некорректное имя папки");

        var companyId = command.Company.CompanyId;

        var exists = await categoryRepository.ExistsByNameInParentAsync(
            companyId,
            command.ParentCategoryId,
            command.CategoryName,
            ct);
        if (exists)
            throw new InvalidDataException(
                $"Папка с {command.CategoryName} уже существует. Имя должно быть уникально среди данной вложенности");

        var category = await categoryRepository.GetDomainByIdAndCompanyAsync(command.Id, companyId, ct)
                       ?? throw new InvalidOperationException("Категория не найдена");

        category.Rename(command.CategoryName);
        category.MoveToParent(command.ParentCategoryId);

        await categoryRepository.UpdateAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
