using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Models;

namespace Core.CPQ.ProductConfigurator.Contract.Queries.EventTemplates;

public record GetEventTemplateFieldsQuery(CompanyContext Company, Guid TemplateId) : IQuery<List<FieldDefinitionDto>>;
