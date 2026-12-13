using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class ProductRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<ProductEntity, Product>(context), IProductRepository
{
    public override Task AddAsync(Product product, CancellationToken ct = default)
    {
        return Set.AddAsync(new ProductEntity
        {
            Id = product.Id,
            CompanyId = product.CompanyId,
            OrderId = product.OrderId,
            VariantId = product.VariantId,
            ProductTemplateId = product.ProductTemplateId,
            Quantity = product.Quantity,
            AuditInfo = product.AuditInfo.ToEntity()
        }, ct).AsTask();
    }

    public async Task<Product?> GetDomainByIdAsync(Guid id, CancellationToken ct = default)
    {
        var product = await GetByIdAsync(id, ct);

        return product is null ? null : ToDomain(product);
    }

    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        var entity = await Set.FirstOrDefaultAsync(x => x.Id == product.Id, ct)
            ?? throw new InvalidOperationException("Product not found");

        entity.OrderId = product.OrderId;
        entity.VariantId = product.VariantId;
        entity.ProductTemplateId = product.ProductTemplateId;
        entity.Quantity = product.Quantity;
        entity.AuditInfo = product.AuditInfo.ToEntity();
    }

    public async Task<List<Product>> GetDomainByVariantIdAsync(Guid variantId, CancellationToken ct = default)
    {
        var products = await GetByVariantIdAsync(variantId, ct);

        return products.Select(ToDomain)
            .ToList();
    }

    public async Task<List<Product>> GetByOrderIdAsync(Guid orderId, CancellationToken ct = default)
    {
        var entities = await Set.Where(p => p.OrderId == orderId).ToListAsync(ct);
        return entities.Select(ToModel).ToList();
    }

    public async Task<List<Product>> GetByVariantIdAsync(Guid variantId, CancellationToken ct = default)
    {
        var entities = await Set.Where(p => p.VariantId == variantId).ToListAsync(ct);
        return entities.Select(ToModel).ToList();
    }

    public async Task<List<Product>> GetByOrderAndVariantAsync(Guid orderId, Guid variantId, CancellationToken ct = default)
    {
        var entities = await Set.Where(p => p.OrderId == orderId && p.VariantId == variantId).ToListAsync(ct);
        return entities.Select(ToModel).ToList();
    }

    public async Task DeleteByVariantAsync(Guid variantId, CancellationToken ct = default)
    {
        var products = await Set.Where(p => p.VariantId == variantId).ToListAsync(ct);
        Set.RemoveRange(products);
    }

    protected override Product ToModel(ProductEntity entity) => entity.ToModel();

    protected override ProductEntity ToEntity(Product model) => model.ToEntity();

    private static Product ToDomain(Product product)
    {
        return Product.Restore(
            product.Id,
            product.CompanyId,
            product.OrderId,
            product.VariantId,
            product.ProductTemplateId,
            product.Quantity,
            product.AuditInfo);
    }
}
