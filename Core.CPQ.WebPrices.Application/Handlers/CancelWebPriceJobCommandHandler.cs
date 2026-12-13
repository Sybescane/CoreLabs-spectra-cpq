using Core.CPQ.Framework.Common.Time;
using CoreLabs.Cqrs;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Contract.Commands;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает команду CancelWebPriceJob в пайплайне WebPrices.
/// </summary>
internal sealed class CancelWebPriceJobCommandHandler(
    IClock clock,
    IWebPriceJobRepository repository,
    IWebPricesUnitOfWork unitOfWork,
    IWebPricesMetrics? metrics = null)
    : ICommandHandler<CancelWebPriceJobCommand>
{
    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task Handle(CancelWebPriceJobCommand command, CancellationToken ct = default)
    {
        var job = await repository.GetByIdWithItemsAsync(command.JobId, ct)
                  ?? throw new InvalidOperationException("Web price job not found.");

        var wasTerminal = job.IsTerminal;
        job.Cancel(clock.UtcNow);
        repository.Update(job);
        await unitOfWork.SaveChangesAsync(ct);

        if (wasTerminal)
            return;

        metrics?.RecordJobCompleted(job);
        foreach (var item in job.Items.Where(x => x.IsProcessed))
            metrics?.RecordItemCompleted(job.SearchMode, item);
    }
}
