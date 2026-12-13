using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;

namespace Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;

public interface IPdfRenderer
{
    Task<byte[]> RenderAsync(
        string html,
        PdfRenderOptions options,
        CancellationToken ct = default);
}
