using Core.CPQ.Framework.Common.Time;
using CoreLabs.Cqrs;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Contract.Messages;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает команду ResumeWebPriceJob в пайплайне WebPrices.
/// </summary>
internal sealed class ResumeWebPriceJobCommandHandler(
    IClock clock,
    IWebPriceJobRepository repository,
    IWebPricesUnitOfWork unitOfWork,
    IWebPricesOutbox outbox)
    : ICommandHandler<ResumeWebPriceJobCommand>
{
    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task Handle(ResumeWebPriceJobCommand command, CancellationToken ct = default)
    {
        var job = await repository.GetByIdWithItemsAsync(command.JobId, ct)
                  ?? throw new InvalidOperationException("Web price job not found.");

        var now = clock.UtcNow;

        job.Resume(now);
        repository.Update(job);

        foreach (var queryResult in job.QueryResults.Where(x => x.IsIncomplete))
        {
            await outbox.AddAsync(
                WebPricesRabbitMqTopology.Exchange,
                WebPricesRabbitMqTopology.QueryResultProcessingRequestedRoutingKey,
                new WebPriceQueryResultProcessingRequested(job.Id, queryResult.Id, now) { CorrelationId = job.Id },
                ct: ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
    }
}
