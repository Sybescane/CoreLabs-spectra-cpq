using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductCategories;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.ProductCategories;

public sealed record GetProductCategoryTreeQuery(CompanyContext Company) : IQuery<List<ProductCategoryTreeNode>>;
