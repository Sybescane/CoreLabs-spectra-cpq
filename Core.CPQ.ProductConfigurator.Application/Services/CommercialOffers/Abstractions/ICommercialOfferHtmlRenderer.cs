using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;

namespace Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;

public interface ICommercialOfferHtmlRenderer
{
    Task<string> RenderAsync(
        CommercialOfferTemplateDescriptor template,
        CommercialOfferDocumentModel model,
        CancellationToken ct = default);
}
