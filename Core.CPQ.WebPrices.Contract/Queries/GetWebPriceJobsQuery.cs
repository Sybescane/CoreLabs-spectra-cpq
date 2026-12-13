using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.WebPrices.Contract.Responses;

namespace Core.CPQ.WebPrices.Contract.Queries;

/// <summary>
/// CQRS-запрос WebPrices.
/// </summary>
public sealed record GetWebPriceJobsQuery(CompanyContext Company) : IQuery<IReadOnlyCollection<WebPriceJobShortResponse>>;
