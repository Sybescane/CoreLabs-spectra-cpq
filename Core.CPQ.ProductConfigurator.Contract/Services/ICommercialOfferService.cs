using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.CommercialOffers;

namespace Core.CPQ.ProductConfigurator.Contract.Services;

public interface ICommercialOfferService
{
    Task<IReadOnlyCollection<CommercialOfferTemplateResponse>> GetTemplatesAsync(CancellationToken ct = default);

    Task<string> GeneratePreviewHtmlAsync(
        CompanyContext company,
        Guid orderId,
        string templateId,
        CancellationToken ct = default);

    Task<byte[]> GeneratePdfAsync(
        CompanyContext company,
        Guid orderId,
        string templateId,
        CancellationToken ct = default);
}
