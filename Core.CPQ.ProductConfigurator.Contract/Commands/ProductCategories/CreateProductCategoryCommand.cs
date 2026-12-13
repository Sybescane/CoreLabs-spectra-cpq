using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.ProductCategories;

public sealed record CreateProductCategoryCommand(
    CompanyContext Company,
    string Name,
    Guid? ParentId) : ICommand<Guid>;
