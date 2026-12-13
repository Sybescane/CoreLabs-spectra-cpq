using Core.CPQ.Documents.Contract.Responses;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.Documents.Contract.Queries;

public sealed record GetDocumentTemplateQuery(
    CompanyContext Company,
    Guid TemplateId) : IQuery<DocumentTemplateResponse>;
