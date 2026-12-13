namespace Core.CPQ.Documents.Application.Services;

public sealed record DocumentTemplateHtmlAnalysis(
    IReadOnlyCollection<string> ReferencedVariables);
