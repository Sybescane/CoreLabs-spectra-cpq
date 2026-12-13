using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.RegularExpressions;
using Core.CPQ.Documents.Application.Services;
using Scriban;

namespace Core.CPQ.Documents.Infrastructure.Templates;

internal sealed partial class ScribanDocumentTemplateHtmlAnalyzer : IDocumentTemplateHtmlAnalyzer
{
    private const int MaxHtmlContentLength = 1024 * 1024;

    private static readonly HashSet<string> DangerousTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "applet",
        "base",
        "embed",
        "form",
        "frame",
        "frameset",
        "iframe",
        "input",
        "link",
        "math",
        "meta",
        "object",
        "script",
        "svg"
    };

    private static readonly HashSet<string> UriAttributes = new(StringComparer.OrdinalIgnoreCase)
    {
        "action",
        "formaction",
        "href",
        "poster",
        "src",
        "xlink:href"
    };

    public DocumentTemplateHtmlAnalysis Analyze(string htmlContent)
    {
        if (string.IsNullOrWhiteSpace(htmlContent))
            throw new ValidationException("HTML шаблона не может быть пустым.");

        if (htmlContent.Length > MaxHtmlContentLength)
            throw new ValidationException("HTML шаблона превышает допустимый размер.");

        ValidateHtmlSafety(htmlContent);

        var parsedTemplate = Template.Parse(htmlContent);

        if (parsedTemplate.HasErrors)
        {
            throw new ValidationException(string.Join(Environment.NewLine, parsedTemplate.Messages));
        }

        return new DocumentTemplateHtmlAnalysis(ExtractReferencedVariables(htmlContent));
    }

    private static void ValidateHtmlSafety(string htmlContent)
    {
        foreach (Match tagMatch in HtmlTagRegex().Matches(htmlContent))
        {
            var tagName = tagMatch.Groups["name"].Value;
            if (DangerousTags.Contains(tagName))
            {
                throw new ValidationException($"HTML шаблона содержит запрещенный тег <{tagName}>.");
            }

            var attributes = tagMatch.Groups["attrs"].Value;
            ValidateAttributes(tagName, attributes);
        }

        ValidateStyleContent(htmlContent);
    }

    private static void ValidateAttributes(string tagName, string attributes)
    {
        foreach (Match attributeMatch in HtmlAttributeRegex().Matches(attributes))
        {
            var attributeName = attributeMatch.Groups["name"].Value;
            if (attributeName.StartsWith("on", StringComparison.OrdinalIgnoreCase))
            {
                throw new ValidationException(
                    $"HTML шаблона содержит запрещенный обработчик события '{attributeName}' в теге <{tagName}>.");
            }

            var attributeValue = attributeMatch.Groups["value"].Value;
            if (UriAttributes.Contains(attributeName) && IsDangerousUri(attributeValue))
            {
                throw new ValidationException(
                    $"HTML шаблона содержит небезопасную ссылку в атрибуте '{attributeName}' тега <{tagName}>.");
            }

            if (attributeName.Equals("style", StringComparison.OrdinalIgnoreCase))
            {
                ValidateCss(attributeValue);
            }
        }
    }

    private static void ValidateStyleContent(string htmlContent)
    {
        foreach (Match styleMatch in StyleTagContentRegex().Matches(htmlContent))
        {
            ValidateCss(styleMatch.Groups["css"].Value);
        }
    }

    private static void ValidateCss(string css)
    {
        var normalizedCss = NormalizeForSecurityCheck(css);
        if (normalizedCss.Contains("expression(", StringComparison.Ordinal) ||
            normalizedCss.Contains("javascript:", StringComparison.Ordinal) ||
            normalizedCss.Contains("vbscript:", StringComparison.Ordinal) ||
            normalizedCss.Contains("@import", StringComparison.Ordinal) ||
            normalizedCss.Contains("behavior:", StringComparison.Ordinal) ||
            normalizedCss.Contains("-moz-binding", StringComparison.Ordinal) ||
            normalizedCss.Contains("url(", StringComparison.Ordinal))
        {
            throw new ValidationException("HTML шаблона содержит небезопасный CSS.");
        }
    }

    private static bool IsDangerousUri(string value)
    {
        var normalizedValue = NormalizeForSecurityCheck(value);

        return normalizedValue.StartsWith("javascript:", StringComparison.Ordinal) ||
               normalizedValue.StartsWith("vbscript:", StringComparison.Ordinal) ||
               normalizedValue.StartsWith("file:", StringComparison.Ordinal) ||
               normalizedValue.StartsWith("data:text/html", StringComparison.Ordinal) ||
               normalizedValue.StartsWith("data:image/svg+xml", StringComparison.Ordinal);
    }

    private static string NormalizeForSecurityCheck(string value)
    {
        var decodedValue = WebUtility.HtmlDecode(value).Trim();
        return new string(decodedValue
                .Where(character => !char.IsWhiteSpace(character) && !char.IsControl(character))
                .ToArray())
            .ToLowerInvariant();
    }

    private static IReadOnlyCollection<string> ExtractReferencedVariables(string htmlContent)
    {
        return ScribanVariableRegex()
            .Matches(htmlContent)
            .Select(match => match.Value)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(x => x, StringComparer.Ordinal)
            .ToList();
    }

    [GeneratedRegex(@"\b(?:Company|Order|Forms)(?:\.[A-Za-z_][A-Za-z0-9_]*)+\b")]
    private static partial Regex ScribanVariableRegex();

    [GeneratedRegex(@"<\s*/?\s*(?<name>[a-zA-Z][a-zA-Z0-9:-]*)(?<attrs>[^<>]*)>", RegexOptions.IgnoreCase)]
    private static partial Regex HtmlTagRegex();

    [GeneratedRegex(@"(?<name>[^\s""'<>/=]+)(?:\s*=\s*(?:""(?<value>[^""]*)""|'(?<value>[^']*)'|(?<value>[^\s""'<>`=]+)))?", RegexOptions.IgnoreCase)]
    private static partial Regex HtmlAttributeRegex();

    [GeneratedRegex(@"<\s*style\b[^>]*>(?<css>.*?)<\s*/\s*style\s*>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex StyleTagContentRegex();
}
