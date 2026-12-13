using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;
using Core.CPQ.ProductConfigurator.Contract.Dto.CommercialOffers;
using Core.CPQ.ProductConfigurator.Contract.Services;

namespace Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers;

internal sealed class CommercialOfferService(
    ICommercialOfferTemplateCatalog templateCatalog,
    ICommercialOfferModelFactory modelFactory,
    ICommercialOfferHtmlRenderer htmlRenderer,
    IPdfRenderer pdfRenderer)
    : ICommercialOfferService
{
    public Task<IReadOnlyCollection<CommercialOfferTemplateResponse>> GetTemplatesAsync(CancellationToken ct = default)
    {
        IReadOnlyCollection<CommercialOfferTemplateResponse> templates = templateCatalog
            .GetAll()
            .Select(template => new CommercialOfferTemplateResponse(
                template.Id,
                template.Name,
                template.Description))
            .ToList();

        return Task.FromResult(templates);
    }

    public async Task<string> GeneratePreviewHtmlAsync(
        CompanyContext company,
        Guid orderId,
        string templateId,
        CancellationToken ct = default)
    {
        var (_, html) = await RenderHtmlAsync(company, orderId, templateId, ct);

        return html;
    }

    public async Task<byte[]> GeneratePdfAsync(
        CompanyContext company,
        Guid orderId,
        string templateId,
        CancellationToken ct = default)
    {
        var (template, html) = await RenderHtmlAsync(company, orderId, templateId, ct);

        return await pdfRenderer.RenderAsync(html, template.PdfOptions, ct);
    }

    private async Task<(CommercialOfferTemplateDescriptor Template, string Html)> RenderHtmlAsync(
        CompanyContext company,
        Guid orderId,
        string templateId,
        CancellationToken ct)
    {
        var template = templateCatalog.GetById(templateId);
        var model = await modelFactory.CreateAsync(company, orderId, ct);
        var html = await htmlRenderer.RenderAsync(template, model, ct);

        return (template, html);
    }
}
