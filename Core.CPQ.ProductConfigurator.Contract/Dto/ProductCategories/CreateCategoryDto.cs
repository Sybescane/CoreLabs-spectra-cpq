namespace Core.CPQ.ProductConfigurator.Contract.Dto.ProductCategories;

public record class CreateCategoryDto(string Name, Guid? ParentId);
