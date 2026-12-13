namespace Core.CPQ.Documents.Contract.Dto;

public sealed record CreateDocumentTemplateRequest
{
    public required string Name { get; init; }

    public string? Description { get; init; }

    public required string HtmlContent { get; init; }
}
