using Core.CPQ.Framework.Common.Time;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.FileStorage.Interfaces;
using Core.CPQ.WebPrices.Application.Jobs;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Domain.Jobs;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает команду FinalizeWebPriceJob в пайплайне WebPrices.
/// </summary>
internal sealed class FinalizeWebPriceJobCommandHandler(
    IClock clock,
    IWebPriceJobRepository repository,
    IWebPricesUnitOfWork unitOfWork,
    IFileStorageService fileStorage,
    IWebPriceResultWriter resultWriter,
    ILogger<FinalizeWebPriceJobCommandHandler> logger,
    IWebPricesMetrics? metrics = null)
    : ICommandHandler<FinalizeWebPriceJobCommand>
{
    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task Handle(FinalizeWebPriceJobCommand command, CancellationToken ct = default)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);

        var job = await repository.GetFinalizableByIdForUpdateAsync(command.JobId, ct);
        if (job is null)
        {
            await transaction.CommitAsync(ct);
            return;
        }

        try
        {
            await FinalizeJobAsync(job, ct);
            await transaction.CommitAsync(ct);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Web price job {JobId} was marked as failed during finalization", job.Id);

            job.Fail(ex.Message, clock.UtcNow);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
            metrics?.RecordJobCompleted(job);
            await transaction.CommitAsync(CancellationToken.None);
        }
    }

    private async Task FinalizeJobAsync(WebPriceJob job, CancellationToken ct)
    {
        if (!job.CanBeCompleted)
            return;

        await using var sourceExcel = await fileStorage.GetObjectAsync(
            WebPricesStorageNames.BucketName,
            job.SourceObjectName,
            ct);

        await using var resultExcel = new MemoryStream();
        var results = await repository.ListItemResultsAsync(job.Id, ct);
        await resultWriter.WriteAsync(
            sourceExcel,
            resultExcel,
            results,
            new WebPriceExcelWriteOptions(),
            ct);

        resultExcel.Position = 0;

        var resultFileName = WebPricesStorageNames.CreateResultFileName(job.OriginalFileName);
        var resultObjectName = WebPricesStorageNames.CreateResultObjectName(job.Id, resultFileName);

        await fileStorage.PutObjectAsync(
            WebPricesStorageNames.BucketName,
            resultObjectName,
            resultExcel,
            WebPricesStorageNames.ExcelContentType,
            ct);

        job.Complete(resultObjectName, clock.UtcNow);
        await unitOfWork.SaveChangesAsync(ct);
        metrics?.RecordJobCompleted(job);
    }
}
