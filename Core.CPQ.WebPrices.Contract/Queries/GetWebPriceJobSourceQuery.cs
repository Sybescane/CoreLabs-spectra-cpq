using CoreLabs.Cqrs;
using Core.CPQ.WebPrices.Contract.Responses;

namespace Core.CPQ.WebPrices.Contract.Queries;

/// <summary>
/// CQRS-запрос WebPrices.
/// </summary>
public sealed record GetWebPriceJobSourceQuery(Guid JobId) : IQuery<WebPriceJobSourceResponse>;
