using CoreLabs.Cqrs;
using Core.CPQ.Framework.FileStorage.Interfaces;
using Core.CPQ.WebPrices.Application.Jobs;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Contract.Queries;
using Core.CPQ.WebPrices.Contract.Responses;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает запрос GetWebPriceJobSource и возвращает данные WebPrices.
/// </summary>
internal sealed class GetWebPriceJobSourceQueryHandler(
    IWebPriceJobRepository repository,
    IFileStorageService fileStorage)
    : IQueryHandler<GetWebPriceJobSourceQuery, WebPriceJobSourceResponse>
{
    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task<WebPriceJobSourceResponse> Handle(GetWebPriceJobSourceQuery query, CancellationToken ct = default)
    {
        var job = await repository.GetByIdAsync(query.JobId, ct)
                  ?? throw new InvalidOperationException("Web price job not found.");

        var file = await fileStorage.GetObjectAsync(
            WebPricesStorageNames.BucketName,
            job.SourceObjectName,
            ct);

        return new WebPriceJobSourceResponse
        {
            File = file,
            FileName = job.OriginalFileName,
            ContentType = WebPricesStorageNames.ExcelContentType
        };
    }
}
