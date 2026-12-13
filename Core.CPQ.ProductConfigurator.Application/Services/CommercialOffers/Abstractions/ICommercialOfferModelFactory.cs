using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;

namespace Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Abstractions;

public interface ICommercialOfferModelFactory
{
    Task<CommercialOfferDocumentModel> CreateAsync(
        CompanyContext company,
        Guid orderId,
        CancellationToken ct = default);
}
