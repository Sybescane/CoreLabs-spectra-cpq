using CoreLabs.Cqrs;
using Core.CPQ.WebPrices.Application.Jobs;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Contract.Queries;
using Core.CPQ.WebPrices.Contract.Responses;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает запрос GetWebPriceJobs и возвращает данные WebPrices.
/// </summary>
internal sealed class GetWebPriceJobsQueryHandler(
    IWebPriceJobRepository repository)
    : IQueryHandler<GetWebPriceJobsQuery, IReadOnlyCollection<WebPriceJobShortResponse>>
{
    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task<IReadOnlyCollection<WebPriceJobShortResponse>> Handle(
        GetWebPriceJobsQuery query,
        CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;

        var jobs = await repository.ListByCompanyAsync(companyId, ct);

        return jobs
            .Select(WebPriceJobResponseMapper.ToShortResponse)
            .ToArray();
    }
}
