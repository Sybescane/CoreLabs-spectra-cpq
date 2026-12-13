using Core.CPQ.Documents.Contract.Responses;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.Documents.Contract.Queries;

public sealed record GetDocumentTemplatesQuery(
    CompanyContext Company,
    bool IncludeArchived = false) : IQuery<List<DocumentTemplateListItemResponse>>;
