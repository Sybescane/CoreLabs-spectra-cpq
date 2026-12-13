using System.ComponentModel.DataAnnotations;
using Core.CPQ.Documents.Infrastructure.Templates;

namespace Core.CPQ.Documents.Infrastructure.UnitTests.Templates;

public sealed class ScribanDocumentTemplateHtmlAnalyzerTests
{
    private readonly ScribanDocumentTemplateHtmlAnalyzer _analyzer = new();

    [Fact]
    public void Analyze_ValidHtml_ReturnsReferencedVariables()
    {
        var result = _analyzer.Analyze("""
            <style>
                body { font-family: Arial; }
                .title { color: #111; }
            </style>
            <h1>{{ Company.Name }}</h1>
            <p>{{ Order.Number }}</p>
            <p>{{ Forms.ClientData.CustomerName }}</p>
            """);

        Assert.Equal(
            [
                "Company.Name",
                "Forms.ClientData.CustomerName",
                "Order.Number"
            ],
            result.ReferencedVariables);
    }

    [Theory]
    [InlineData("<script>alert(1)</script>")]
    [InlineData("<iframe src=\"https://example.com\"></iframe>")]
    [InlineData("<svg onload=\"alert(1)\"></svg>")]
    [InlineData("<object data=\"x\"></object>")]
    [InlineData("<form action=\"/x\"></form>")]
    public void Analyze_DangerousTag_ThrowsValidationException(string html)
    {
        Assert.Throws<ValidationException>(() => _analyzer.Analyze(html));
    }

    [Theory]
    [InlineData("<img src=\"x\" onerror=\"alert(1)\">")]
    [InlineData("<div onclick='alert(1)'>x</div>")]
    [InlineData("<body onload=alert(1)>x</body>")]
    public void Analyze_EventHandlerAttribute_ThrowsValidationException(string html)
    {
        Assert.Throws<ValidationException>(() => _analyzer.Analyze(html));
    }

    [Theory]
    [InlineData("<a href=\"javascript:alert(1)\">x</a>")]
    [InlineData("<a href=\"java&#x73;cript:alert(1)\">x</a>")]
    [InlineData("<img src=\"data:image/svg+xml,<svg></svg>\">")]
    [InlineData("<img src=\"file:///etc/passwd\">")]
    public void Analyze_DangerousUri_ThrowsValidationException(string html)
    {
        Assert.Throws<ValidationException>(() => _analyzer.Analyze(html));
    }

    [Theory]
    [InlineData("<div style=\"background-image: url(https://example.com/a.png)\">x</div>")]
    [InlineData("<div style=\"width: expression(alert(1))\">x</div>")]
    [InlineData("<style>@import url('https://example.com/a.css');</style>")]
    [InlineData("<style>body { background: url(javascript:alert(1)); }</style>")]
    public void Analyze_DangerousCss_ThrowsValidationException(string html)
    {
        Assert.Throws<ValidationException>(() => _analyzer.Analyze(html));
    }

    [Fact]
    public void Analyze_InvalidScriban_ThrowsValidationException()
    {
        Assert.Throws<ValidationException>(() => _analyzer.Analyze("<p>{{ Company.Name </p>"));
    }
}
