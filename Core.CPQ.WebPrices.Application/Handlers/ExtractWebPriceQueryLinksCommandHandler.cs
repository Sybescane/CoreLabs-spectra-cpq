using System.Text.Json;
using Core.CPQ.Framework.Common.Time;
using CoreLabs.Cqrs;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Application.PriceSearch.Providers;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает команду ExtractWebPriceQueryLinks в пайплайне WebPrices.
/// </summary>
internal sealed class ExtractWebPriceQueryLinksCommandHandler(
    IClock clock,
    IWebPriceJobRepository jobRepository,
    IWebPricesUnitOfWork unitOfWork,
    IWebPagePriceExtractor pagePriceExtractor,
    PriceMeasurementConverterRegistry priceMeasurementConverterRegistry,
    IWebPriceTargetUnitResolver targetUnitResolver,
    IWebPriceSourcePriorityResolver sourcePriorityResolver,
    ILogger<ExtractWebPriceQueryLinksCommandHandler> logger,
    IWebPricesMetrics? metrics = null)
    : ICommandHandler<ExtractWebPriceQueryLinksCommand>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly TimeSpan QueryExtractionTimeout = TimeSpan.FromSeconds(60);
    private const string PriceOnRequestMessage = "Цена по запросу.";

    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task Handle(ExtractWebPriceQueryLinksCommand command, CancellationToken ct = default)
    {
        var job = await jobRepository.GetByIdWithItemsAsync(command.JobId, ct)
                  ?? throw new InvalidOperationException("Web price job not found.");
        if (job.IsTerminal)
            return;

        var queryResult = job.QueryResults.FirstOrDefault(x => x.Id == command.QueryResultId)
                          ?? throw new InvalidOperationException("Web price query result not found.");
        if (queryResult.IsProcessed)
        {
            job.SyncItemsFromQueryResult(queryResult.Id);
            await unitOfWork.SaveChangesAsync(ct);
            return;
        }

        using var extractionCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        extractionCts.CancelAfter(QueryExtractionTimeout);

        try
        {
            await ExtractAsync(job, queryResult, DeserializeLinks(queryResult.LinksJson), extractionCts.Token);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning(
                "Web price query result {QueryResultId} links extraction timed out after {TimeoutSeconds} seconds. JobId={JobId}",
                command.QueryResultId,
                QueryExtractionTimeout.TotalSeconds,
                command.JobId);

            queryResult.MarkNoPriceFound(
                $"Page extraction timed out after {QueryExtractionTimeout.TotalSeconds:0} seconds.",
                clock.UtcNow);
            job.SyncItemsFromQueryResult(queryResult.Id);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
            metrics?.RecordPageExtraction(job.SearchMode, 0, 0, queryResult.Status);
            RecordCompletedItems(job, queryResult.Id);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "Web price query result {QueryResultId} was marked as failed during links extraction. JobId={JobId}",
                command.QueryResultId,
                command.JobId);

            queryResult.MarkSearchFailed(ex.Message, clock.UtcNow);
            job.SyncItemsFromQueryResult(queryResult.Id);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
            metrics?.RecordPageExtraction(job.SearchMode, 0, 0, queryResult.Status);
            RecordCompletedItems(job, queryResult.Id);
        }
    }

    private async Task ExtractAsync(
        WebPriceJob job,
        WebPriceQueryResult queryResult,
        IReadOnlyCollection<WebSearchLink> links,
        CancellationToken ct)
    {
        var now = clock.UtcNow;
        queryResult.StartPageExtraction(now);
        job.SyncItemsFromQueryResult(queryResult.Id);
        await unitOfWork.SaveChangesAsync(ct);

        if (links.Count == 0)
        {
            queryResult.MarkNoLinks(clock.UtcNow);
            job.SyncItemsFromQueryResult(queryResult.Id);
            await unitOfWork.SaveChangesAsync(ct);
            metrics?.RecordPageExtraction(job.SearchMode, links.Count, 0, queryResult.Status);
            RecordCompletedItems(job, queryResult.Id);
            return;
        }

        var extractionResult = await ExtractCandidatesAsync(queryResult, links, ct);
        if (extractionResult.Candidates.Count == 0)
            queryResult.MarkNoPriceFound(extractionResult.NoPriceReason, clock.UtcNow);
        else
            queryResult.MarkFound(extractionResult.Candidates, clock.UtcNow);

        job.SyncItemsFromQueryResult(queryResult.Id);
        await unitOfWork.SaveChangesAsync(ct);
        metrics?.RecordPageExtraction(job.SearchMode, links.Count, extractionResult.Candidates.Count, queryResult.Status);
        RecordCompletedItems(job, queryResult.Id);
    }

    private async Task<CandidateExtractionResult> ExtractCandidatesAsync(
        WebPriceQueryResult queryResult,
        IReadOnlyCollection<WebSearchLink> links,
        CancellationToken ct)
    {
        var candidates = new List<WebPriceJobCandidate>();
        var extractionFailures = 0;
        var invalidPriceCount = 0;
        var priceOnRequestUrls = new List<string>();

        foreach (var link in links)
        {
            ct.ThrowIfCancellationRequested();

            WebPagePriceExtractionResult extraction;
            try
            {
                extraction = await pagePriceExtractor.ExtractAsync(link.Url, ct);
            }
            catch (Exception ex)
            {
                extractionFailures++;
                logger.LogWarning(ex, "Web price page extraction failed for {Url}", link.Url);
                continue;
            }

            if (extraction.Price is null)
            {
                if (extraction.Availability == WebPagePriceAvailability.PriceOnRequest)
                    priceOnRequestUrls.Add(link.Url);

                continue;
            }

            if (extraction.Price <= 0)
            {
                invalidPriceCount++;
                logger.LogWarning(
                    "Web price page extraction returned invalid price {Price} for {Url}",
                    extraction.Price,
                    link.Url);
                continue;
            }

            var sourcePrice = new PriceMeasurement(
                extraction.Price.Value,
                extraction.Currency,
                extraction.Unit);
            var targetUnit = targetUnitResolver.ResolveTargetUnit(queryResult, sourcePrice);
            var conversion = priceMeasurementConverterRegistry.ConvertOrOriginal(sourcePrice, targetUnit);
            var sourcePriority = sourcePriorityResolver.Resolve(link.Domain, link.Url);

            candidates.Add(WebPriceJobCandidate.Create(
                queryResult.Id,
                conversion.Result.Amount,
                GetSourceName(link, extraction),
                link.Domain,
                link.Url,
                link.Title,
                extraction.Name,
                extraction.Method,
                conversion.Result.Currency,
                conversion.Result.Unit,
                conversion.Source.Amount,
                conversion.Source.Currency,
                conversion.Source.Unit,
                conversion.ConversionFactor,
                sourcePriority.Priority,
                sourcePriority.Reason));
        }

        if (candidates.Count > 0)
            return new CandidateExtractionResult(candidates, string.Empty);

        var reason = priceOnRequestUrls.Count > 0
            ? GetPriceOnRequestReason(priceOnRequestUrls)
            : GetNoPriceFoundReason(links.Count, extractionFailures, invalidPriceCount);

        return new CandidateExtractionResult(candidates, reason);
    }

    private void RecordCompletedItems(WebPriceJob job, Guid queryResultId)
    {
        foreach (var item in job.Items.Where(x => x.QueryResultId == queryResultId && x.IsProcessed))
            metrics?.RecordItemCompleted(job.SearchMode, item);
    }

    private static string GetPriceOnRequestReason(IReadOnlyCollection<string> sourceUrls)
    {
        var sources = sourceUrls
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(3)
            .ToArray();

        return sources.Length == 0
            ? PriceOnRequestMessage
            : $"{PriceOnRequestMessage} Источники: {string.Join("; ", sources)}";
    }

    private static string GetNoPriceFoundReason(
        int linksCount,
        int extractionFailures,
        int invalidPriceCount)
    {
        if (extractionFailures == linksCount)
            return $"Price was not found because all {linksCount} result pages failed to load or parse.";

        if (invalidPriceCount > 0)
            return $"Price was not found because {invalidPriceCount} extracted price values were zero or negative.";

        return $"Price was not found on {linksCount} result pages.";
    }

    private static IReadOnlyCollection<WebSearchLink> DeserializeLinks(string linksJson)
    {
        if (string.IsNullOrWhiteSpace(linksJson))
            return [];

        return JsonSerializer.Deserialize<WebSearchLink[]>(linksJson, JsonOptions) ?? [];
    }

    private static string GetSourceName(WebSearchLink link, WebPagePriceExtractionResult extraction)
    {
        if (!string.IsNullOrWhiteSpace(extraction.Name))
            return extraction.Name;

        if (!string.IsNullOrWhiteSpace(link.Title))
            return link.Title;

        return link.Domain;
    }

    private sealed record CandidateExtractionResult(
        IReadOnlyCollection<WebPriceJobCandidate> Candidates,
        string NoPriceReason);
}
