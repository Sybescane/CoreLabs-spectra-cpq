using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.ProductCategories;

public sealed record UpdateProductCategoryCommand(
    CompanyContext Company,
    Guid Id,
    Guid? ParentCategoryId,
    string CategoryName) : ICommand;
