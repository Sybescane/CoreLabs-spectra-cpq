using Core.CPQ.Documents.Contract.Dto;
using Core.CPQ.Documents.Contract.Responses;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.Documents.Contract.Commands;

public sealed record CreateDocumentTemplateCommand(
    RequestContext Context,
    CreateDocumentTemplateRequest Request) : ICommand<DocumentTemplateResponse>;
