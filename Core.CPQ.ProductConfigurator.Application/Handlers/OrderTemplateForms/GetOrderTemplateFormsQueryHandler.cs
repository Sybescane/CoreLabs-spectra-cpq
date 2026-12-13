using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateFields;
using Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateForms;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateForms;

internal sealed class GetOrderTemplateFormsQueryHandler(
    IOrderTemplateRepository templateRepository)
    : IQueryHandler<GetOrderTemplateFormsQuery, List<FormWithFieldsResponse>>
{
    public async Task<List<FormWithFieldsResponse>> Handle(
        GetOrderTemplateFormsQuery query,
        CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;
        var template = await templateRepository.GetFull(query.TemplateId, companyId, ct)
                       ?? throw new NotFoundException("Template not found");

        return template.Forms
            .Select(form => new FormWithFieldsResponse
            {
                Id = form.Id,
                Name = form.Name,
                Order = form.Order,
                Fields = form.Fields.Select(field => new FieldResponse
                {
                    Id = field.Id,
                    Key = field.Key,
                    Name = field.Name,
                    Description = field.Description,
                    IsRequired = field.IsRequired,
                    Config = field.Config
                }).ToList()
            })
            .ToList();
    }
}
