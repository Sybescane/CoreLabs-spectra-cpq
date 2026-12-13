namespace Core.CPQ.Documents.Contract.Dto;

public sealed record ValidateDocumentTemplateHtmlRequest
{
    public required string HtmlContent { get; init; }
}
