using CoreLabs.Cqrs;
using Core.CPQ.Framework.FileStorage.Interfaces;
using Core.CPQ.WebPrices.Application.Jobs;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Contract.Queries;
using Core.CPQ.WebPrices.Contract.Responses;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает запрос GetWebPriceJobResult и возвращает данные WebPrices.
/// </summary>
internal sealed class GetWebPriceJobResultQueryHandler(
    IWebPriceJobRepository repository,
    IFileStorageService fileStorage)
    : IQueryHandler<GetWebPriceJobResultQuery, WebPriceJobResultResponse>
{
    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task<WebPriceJobResultResponse> Handle(GetWebPriceJobResultQuery query, CancellationToken ct = default)
    {
        var job = await repository.GetByIdAsync(query.JobId, ct)
                  ?? throw new InvalidOperationException("Web price job not found.");

        var resultObjectName = job.GetReadyResultObjectName();

        var file = await fileStorage.GetObjectAsync(
            WebPricesStorageNames.BucketName,
            resultObjectName,
            ct);

        return new WebPriceJobResultResponse
        {
            File = file,
            FileName = WebPricesStorageNames.CreateResultFileName(job.OriginalFileName),
            ContentType = WebPricesStorageNames.ExcelContentType
        };
    }
}
