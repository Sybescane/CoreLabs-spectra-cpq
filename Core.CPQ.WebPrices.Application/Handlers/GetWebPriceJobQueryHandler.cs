using CoreLabs.Cqrs;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Core.CPQ.WebPrices.Application.Jobs;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Contract.Queries;
using Core.CPQ.WebPrices.Contract.Responses;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает запрос GetWebPriceJob и возвращает данные WebPrices.
/// </summary>
internal sealed class GetWebPriceJobQueryHandler(
    IWebPriceJobRepository repository,
    IMembershipDirectoryService membershipDirectoryService)
    : IQueryHandler<GetWebPriceJobQuery, WebPriceJobResponse>
{
    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task<WebPriceJobResponse> Handle(GetWebPriceJobQuery query, CancellationToken ct = default)
    {
        var job = await repository.GetByIdWithItemsAsync(query.JobId, ct)
                  ?? throw new InvalidOperationException("Web price job not found.");

        var membershipId = job.AuditInfo.CreatedBy;
        var user = await membershipDirectoryService.GetByIdAsync(membershipId, ct);
        var submittedBy = new WebPriceJobSubmittedByResponse
        {
            Id = membershipId,
            Fio = user?.Fio ?? string.Empty,
            Email = user?.Email ?? string.Empty
        };

        return WebPriceJobResponseMapper.ToResponse(job, submittedBy);
    }
}
