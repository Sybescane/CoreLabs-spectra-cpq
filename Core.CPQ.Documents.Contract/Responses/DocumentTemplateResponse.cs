namespace Core.CPQ.Documents.Contract.Responses;

public sealed record DocumentTemplateResponse
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public Guid? PublishedVersionId { get; init; }

    public Guid? DraftVersionId { get; init; }

    public required bool IsArchived { get; init; }

    public DocumentTemplateVersionResponse? DraftVersion { get; init; }
}
