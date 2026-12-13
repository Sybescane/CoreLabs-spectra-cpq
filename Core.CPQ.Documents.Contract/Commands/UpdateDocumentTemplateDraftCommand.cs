using Core.CPQ.Documents.Contract.Dto;
using Core.CPQ.Documents.Contract.Responses;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.Documents.Contract.Commands;

public sealed record UpdateDocumentTemplateDraftCommand(
    RequestContext Context,
    Guid TemplateId,
    UpdateDocumentTemplateDraftRequest Request) : ICommand<DocumentTemplateVersionResponse>;
