using Core.CPQ.Documents.Contract.Responses.Enums;

namespace Core.CPQ.Documents.Contract.Responses;

public sealed record DocumentTemplateVersionResponse
{
    public required Guid Id { get; init; }

    public required int Number { get; init; }

    public required DocumentTemplateVersionStatusDto Status { get; init; }

    public required string HtmlContent { get; init; }

    public required IReadOnlyCollection<string> ReferencedVariables { get; init; }

    public required DateTime CreatedAt { get; init; }

    public required Guid CreatedBy { get; init; }

    public required Guid ConcurrencyToken { get; init; }
}
