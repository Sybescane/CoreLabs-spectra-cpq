namespace Core.CPQ.Documents.Contract.Dto;

public sealed record UpdateDocumentTemplateDraftRequest
{
    public required string HtmlContent { get; init; }

    public required Guid ConcurrencyToken { get; init; }
}
