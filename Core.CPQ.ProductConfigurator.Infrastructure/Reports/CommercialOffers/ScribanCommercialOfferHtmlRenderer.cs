using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;
using Scriban;
using Scriban.Runtime;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Reports.CommercialOffers;

internal sealed class ScribanCommercialOfferHtmlRenderer : ICommercialOfferHtmlRenderer
{
    public async Task<string> RenderAsync(
        CommercialOfferTemplateDescriptor template,
        CommercialOfferDocumentModel model,
        CancellationToken ct = default)
    {
        var templatePath = Path.Combine(AppContext.BaseDirectory, template.TemplatePath);

        if (!File.Exists(templatePath))
        {
            throw new FileNotFoundException($"Commercial offer template file was not found: {templatePath}");
        }

        var templateContent = await File.ReadAllTextAsync(templatePath, ct);
        var parsedTemplate = Template.Parse(templateContent, templatePath);

        if (parsedTemplate.HasErrors)
        {
            throw new InvalidOperationException(string.Join(Environment.NewLine, parsedTemplate.Messages));
        }

        var scriptObject = new ScriptObject();
        scriptObject.Import(model, renamer: member => member.Name);

        var context = new TemplateContext();
        context.PushGlobal(scriptObject);

        return await parsedTemplate.RenderAsync(context);
    }
}
