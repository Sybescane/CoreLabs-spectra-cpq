using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

public interface IOrderTemplateRepository : IApplicationRepository<OrderTemplate>
{
    Task<OrderTemplate?> GetFull(Guid id, CancellationToken ct);
    Task<OrderTemplate?> GetFull(Guid id, Guid companyId, CancellationToken ct);
    Task<List<OrderTemplate>> GetByIdsAsync(Guid[] ids, CancellationToken ct);
    Task<List<string>> GetNamesByPrefix(Guid companyId, string prefix, CancellationToken ct);
    Task<List<OrderTemplateShortResponse>> GetShortList(Guid companyId, CancellationToken ct);
    void AddForm(OrderForm form);
    void UpdateForm(OrderForm form);
    void DeleteForm(OrderForm form);
    void AddFormField(Guid formId, FieldDefinition field);
    void UpdateFormField(Guid formId, FieldDefinition field);
    void DeleteFormField(Guid formId, FieldDefinition field);
}
