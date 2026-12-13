using Core.CPQ.Documents.Contract.Dto;
using Core.CPQ.Documents.Contract.Responses;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.Documents.Contract.Commands;

public sealed record ValidateDocumentTemplateHtmlCommand(
    CompanyContext Company,
    ValidateDocumentTemplateHtmlRequest Request) : ICommand<DocumentTemplateHtmlValidationResponse>;
