namespace Core.CPQ.ProductConfigurator.Contract.Dto.ProductCategories;

public record class ProductCategoryDto(Guid Id, Guid? ParentCategoryId, string CategoryName);
