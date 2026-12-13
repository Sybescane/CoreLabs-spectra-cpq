using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateFields;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.OrderTemplateForms;

public sealed record GetOrderTemplateFormsQuery(
    CompanyContext Company,
    Guid TemplateId)
    : IQuery<List<FormWithFieldsResponse>>;
