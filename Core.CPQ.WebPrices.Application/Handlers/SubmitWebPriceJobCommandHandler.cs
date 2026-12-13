using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.Framework.Bus.RabbitMq.Services;
using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Time;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.FileStorage.Interfaces;
using Core.CPQ.WebPrices.Application.Jobs;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Application.Services;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Contract.Messages;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает команду SubmitWebPriceJob в пайплайне WebPrices.
/// </summary>
internal sealed class SubmitWebPriceJobCommandHandler(
    IClock clock,
    IWebPricesFeatureGuard featureGuard,
    IFileStorageService fileStorage,
    IWebPriceSearchModeResolver searchModeResolver,
    IWebPriceJobRepository repository,
    IWebPricesUnitOfWork unitOfWork,
    IWebPricesOutbox outbox,
    IWebPricesMetrics? metrics = null)
    : ICommandHandler<SubmitWebPriceJobCommand, Guid>
{
    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task<Guid> Handle(SubmitWebPriceJobCommand command, CancellationToken ct = default)
    {
        await featureGuard.EnsureAvailableAsync(command.Context, ct);

        var companyId = command.Context.CompanyId;
        var auditInfo = AuditInfo.Create(command.Context.MembershipId, clock.UtcNow);

        if (!Path.GetExtension(command.FileName).Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Загрузите Excel-файл с расширением .xlsx.", nameof(command));

        if (command.MaxLinks <= 0)
            throw new ArgumentException("MaxLinks должен быть больше нуля.", nameof(command));

        await using var sourceExcel = new MemoryStream();
        await command.File.CopyToAsync(sourceExcel, ct);
        sourceExcel.Position = 0;

        var jobId = Guid.NewGuid();
        var sourceObjectName = WebPricesStorageNames.CreateSourceObjectName(jobId, command.FileName);

        await fileStorage.PutObjectAsync(
            WebPricesStorageNames.BucketName,
            sourceObjectName,
            sourceExcel,
            string.IsNullOrWhiteSpace(command.ContentType)
                ? WebPricesStorageNames.ExcelContentType
                : command.ContentType,
            ct);

        var searchMode = searchModeResolver.Resolve();

        var job = WebPriceJob.Create(
            companyId,
            auditInfo,
            Path.GetFileName(command.FileName),
            sourceObjectName,
            command.MaxLinks,
            command.ProductColumn,
            jobId,
            searchMode);

        await repository.AddAsync(job, ct);
        await outbox.AddAsync(
            WebPricesRabbitMqTopology.Exchange,
            WebPricesRabbitMqTopology.JobItemsExtractionRequestedRoutingKey,
            new WebPriceJobItemsExtractionRequested(job.Id, clock.UtcNow) { CorrelationId = job.Id },
            ct: ct);
        await unitOfWork.SaveChangesAsync(ct);
        metrics?.RecordJobSubmitted(searchMode);

        return job.Id;
    }

}
