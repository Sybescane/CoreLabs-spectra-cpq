using Core.CPQ.ProductConfigurator.Infrastructure.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;
using Core.CPQ.ProductConfigurator.Infrastructure.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence.Repositories;

internal class OrderTemplateRepository(ProductConfiguratorDbContext context)
    : ApplicationRepository<OrderTemplateEntity, OrderTemplate>(context), IOrderTemplateRepository
{
    public async Task<OrderTemplate?> GetFull(Guid id, CancellationToken ct)
    {
        var entity = await Set
            .AsNoTracking()
            .Include(x => x.Forms)
            .ThenInclude(f => f.Fields)
            .Include(x => x.Statuses)
            .ThenInclude(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return entity is null ? null : ToModel(entity);
    }

    public async Task<OrderTemplate?> GetFull(Guid id, Guid companyId, CancellationToken ct)
    {
        var entity = await Set
            .AsNoTracking()
            .Include(x => x.Forms)
            .ThenInclude(f => f.Fields)
            .Include(x => x.Statuses)
            .ThenInclude(x => x.TransitionsFrom)
            .ThenInclude(x => x.ToStatus)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        return entity is null ? null : ToModel(entity);
    }

    public async Task<List<OrderTemplate>> GetByIdsAsync(Guid[] ids, CancellationToken ct)
    {
        var entities = await Set
            .AsNoTracking()
            .Include(x => x.Forms)
            .ThenInclude(f => f.Fields)
            .Where(x => ids.Contains(x.Id))
            .ToListAsync(ct);

        return entities.Select(ToModel).ToList();
    }

    public Task<List<OrderTemplateShortResponse>> GetShortList(Guid companyId, CancellationToken ct)
    {
        return Set
            .AsNoTracking()
            .AsSplitQuery()
            .Include(x => x.Statuses)
            .Where(x => x.CompanyId == companyId)
            .Select(x => new OrderTemplateShortResponse(
                x.Id,
                x.Name,
                x.Description ?? string.Empty,
                x.IsDefault,
                x.AuditInfo.UpdatedAt,
                x.Statuses
                    .Select(s => new StatusShortResponse(
                        s.Id,
                        s.Name,
                        s.Color))
                    .ToList()))
            .ToListAsync(ct);
    }
    
    public Task<List<string>> GetNamesByPrefix(
        Guid companyId,
        string prefix,
        CancellationToken ct)
    {
        return Set
            .Where(x =>
                x.CompanyId == companyId &&
                EF.Functions.Like(x.Name, prefix + "%"))
            .Select(x => x.Name)
            .ToListAsync(ct);
    }

    public void AddForm(
        OrderForm form)
    {
        Context.Set<OrderFormEntity>().Add(form.ToEntity());
    }

    public void UpdateForm(
        OrderForm form)
    {
        Context.Set<OrderFormEntity>().Update(form.ToEntity());
    }

    public void DeleteForm(
        OrderForm form)
    {
        Context.Set<OrderFormEntity>().Remove(form.ToEntity());
    }

    public void AddFormField(
        Guid formId,
        FieldDefinition field)
    {
        Context.Set<OrderFormFieldEntity>().Add(field.ToOrderFormFieldEntity(formId));
    }

    public void UpdateFormField(
        Guid formId,
        FieldDefinition field)
    {
        Context.Set<OrderFormFieldEntity>().Update(field.ToOrderFormFieldEntity(formId));
    }

    public void DeleteFormField(
        Guid formId,
        FieldDefinition field)
    {
        Context.Set<OrderFormFieldEntity>().Remove(field.ToOrderFormFieldEntity(formId));
    }

    protected override OrderTemplate ToModel(OrderTemplateEntity entity) => entity.ToModel();

    protected override OrderTemplateEntity ToEntity(OrderTemplate model) => model.ToEntity();
}
