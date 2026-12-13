using Core.CPQ.Documents.Contract.Responses.Enums;

namespace Core.CPQ.Documents.Contract.Responses;

public sealed record DocumentTemplateListItemResponse
{
    public required Guid Id { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public Guid? PublishedVersionId { get; init; }

    public Guid? DraftVersionId { get; init; }

    public required bool IsArchived { get; init; }

    public required DateTime UpdatedAt { get; init; }

    public int? DraftVersionNumber { get; init; }

    public DocumentTemplateVersionStatusDto? DraftVersionStatus { get; init; }

    public DateTime? DraftCreatedAt { get; init; }

    public Guid? DraftConcurrencyToken { get; init; }

    public required IReadOnlyCollection<string> ReferencedVariables { get; init; }
}
