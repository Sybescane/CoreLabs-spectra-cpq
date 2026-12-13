using Core.CPQ.Documents.Application.Services;
using Core.CPQ.Documents.Contract.Commands;
using Core.CPQ.Documents.Contract.Responses;
using CoreLabs.Cqrs;

namespace Core.CPQ.Documents.Application.Handlers;

internal sealed class ValidateDocumentTemplateHtmlCommandHandler(
    IDocumentTemplateHtmlAnalyzer htmlAnalyzer)
    : ICommandHandler<ValidateDocumentTemplateHtmlCommand, DocumentTemplateHtmlValidationResponse>
{
    public Task<DocumentTemplateHtmlValidationResponse> Handle(
        ValidateDocumentTemplateHtmlCommand command,
        CancellationToken ct = default)
    {
        var htmlAnalysis = htmlAnalyzer.Analyze(command.Request.HtmlContent);

        return Task.FromResult(new DocumentTemplateHtmlValidationResponse
        {
            ReferencedVariables = htmlAnalysis.ReferencedVariables
        });
    }
}
