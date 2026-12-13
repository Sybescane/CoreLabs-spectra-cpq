namespace Core.CPQ.Documents.Application.Services;

public interface IDocumentTemplateHtmlAnalyzer
{
    DocumentTemplateHtmlAnalysis Analyze(string htmlContent);
}
