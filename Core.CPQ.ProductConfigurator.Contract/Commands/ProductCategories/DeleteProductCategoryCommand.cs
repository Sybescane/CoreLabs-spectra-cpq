using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.ProductCategories;

public sealed record DeleteProductCategoryCommand(CompanyContext Company, Guid CategoryId) : ICommand;
