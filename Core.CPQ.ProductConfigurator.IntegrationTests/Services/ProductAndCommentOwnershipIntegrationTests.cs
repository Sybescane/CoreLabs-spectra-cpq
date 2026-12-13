using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Services.Products;
using Core.CPQ.ProductConfigurator.Contract.Commands.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderComment;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Core.CPQ.ProductConfigurator.Contract.Services;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Services;

public sealed class ProductAndCommentOwnershipIntegrationTests(
    ProductConfiguratorIntegrationTestFixture fixture)
    : ProductConfiguratorIntegrationTestBase(fixture)
{
    [Fact]
    public async Task AddProduct_rejects_variant_from_another_order()
    {
        var companyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(companyId, membershipId);

        var firstOrder = await CreateOrderAsync(companyId, membershipId);
        var secondOrder = await CreateOrderAsync(companyId, membershipId);
        var productTemplateId = await SeedProductTemplateAsync(companyId);

        await using var scope = Fixture.CreateAsyncScope();
        var productService = scope.ServiceProvider.GetRequiredService<IProductService>();

        await Assert.ThrowsAsync<NotFoundException<OrderVariant>>(() =>
            productService.AddProduct(
                CurrentRequestContext,
                secondOrder.OrderId,
                firstOrder.VariantId,
                new AddProductRequest { ProductTemplateId = productTemplateId }));
    }

    [Fact]
    public async Task GetProductById_for_another_company_is_forbidden()
    {
        var ownerCompanyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(ownerCompanyId, membershipId);

        var order = await CreateOrderAsync(ownerCompanyId, membershipId);
        var productTemplateId = await SeedProductTemplateAsync(ownerCompanyId);

        Guid productId;
        await using (var scope = Fixture.CreateAsyncScope())
        {
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
            productId = await productService.AddProduct(
                CurrentRequestContext,
                order.OrderId,
                order.VariantId,
                new AddProductRequest { ProductTemplateId = productTemplateId });
        }

        SetCurrentMember(Guid.NewGuid(), Guid.NewGuid());

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
            await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
                productService.GetProductById(CurrentCompanyContext, productId));
        }
    }

    [Fact]
    public async Task CreateComment_for_another_company_order_is_forbidden()
    {
        var ownerCompanyId = Guid.NewGuid();
        var membershipId = Guid.NewGuid();
        SetCurrentMember(ownerCompanyId, membershipId);
        var order = await CreateOrderAsync(ownerCompanyId, membershipId);

        SetCurrentMember(Guid.NewGuid(), Guid.NewGuid());

        await using var scope = Fixture.CreateAsyncScope();
        var commentService = scope.ServiceProvider.GetRequiredService<IOrderCommentService>();

        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            commentService.CreateAsync(
                CurrentRequestContext,
                order.OrderId,
                new CreateOrderCommentRequest
                {
                    ContentJson = """{"text":"test"}"""
                }));
    }

    private async Task<(Guid OrderId, Guid VariantId)> CreateOrderAsync(
        Guid companyId,
        Guid membershipId)
    {
        ProductConfiguratorServiceTestData.TemplateSeed seed;

        await using (var scope = Fixture.CreateAsyncScope())
        {
            seed = await ProductConfiguratorServiceTestData.SeedOrderTemplateAsync(
                scope.ServiceProvider,
                companyId,
                membershipId,
                $"Order template {Guid.NewGuid():N}");
        }

        var orderId = await SendAsync(new CreateOrderCommand(
            CurrentRequestContext,
            new CreateOrderRequest(seed.TemplateId)));

        await using (var scope = Fixture.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ProductConfiguratorDbContext>();
            var variantId = await db.Set<OrderVariantEntity>()
                .Where(x => x.OrderId == orderId)
                .Select(x => x.Id)
                .SingleAsync();

            return (orderId, variantId);
        }
    }

    private async Task<Guid> SeedProductTemplateAsync(Guid companyId)
    {
        await using var scope = Fixture.CreateAsyncScope();

        var categoryRepository = scope.ServiceProvider.GetRequiredService<IProductCategoryRepository>();
        var templateRepository = scope.ServiceProvider.GetRequiredService<IProductTemplateRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IProductConfiguratorUnitOfWork>();

        var category = ProductCategory.Create(companyId, $"Category {Guid.NewGuid():N}");
        await categoryRepository.AddAsync(category);

        var template = ProductTemplate.Create(companyId, category.Id, []);
        template.Rename($"Product template {Guid.NewGuid():N}");

        await templateRepository.AddAsync(template);
        await unitOfWork.SaveChangesAsync();

        return template.Id;
    }
}
