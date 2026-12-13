namespace Core.CPQ.Documents.Contract.Responses;

public sealed record DocumentTemplateHtmlValidationResponse
{
    public required IReadOnlyCollection<string> ReferencedVariables { get; init; }
}
