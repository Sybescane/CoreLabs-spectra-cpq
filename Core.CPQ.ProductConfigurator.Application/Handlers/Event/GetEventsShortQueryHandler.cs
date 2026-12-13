using System.ComponentModel.DataAnnotations;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.Event;
using Core.CPQ.ProductConfigurator.Contract.Queries.Event;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.Event;

internal sealed class GetEventsShortQueryHandler(
    IEventRepository eventRepository,
    IMembershipDirectoryService membershipDirectoryService,
    ILogger<GetEventsShortQueryHandler> logger)
    : IQueryHandler<GetEventsShortQuery, List<EventShortResponse>>
{
    /// <inheritdoc />
    public async Task<List<EventShortResponse>> Handle(
        GetEventsShortQuery query,
        CancellationToken ct = default)
    {
        logger.LogInformation(
            "Getting calendar events from {From} to {To}",
            query.From,
            query.To);

        var from = query.From.UtcDateTime;
        var to = query.To.UtcDateTime;

        if (from >= to)
            throw new ValidationException("Дата начала периода должна быть меньше даты окончания");

        var companyId = query.Company.CompanyId;

        var events = await eventRepository.GetByPeriodAsync(
            companyId,
            from,
            to,
            ct);

        var executorIds = events
            .Where(x => x.ExecutorId.HasValue)
            .Select(x => x.ExecutorId!.Value)
            .Distinct()
            .ToArray();

        var executorNames = await membershipDirectoryService.GetNamesByIdsAsync(
            query.Company,
            executorIds,
            ct);

        var result = events
            .Select(x => x.ToShortResponse(
                x.ExecutorId is { } executorId && executorNames.TryGetValue(executorId, out var fio)
                    ? fio
                    : null))
            .ToList();

        logger.LogInformation(
            "Found {EventCount} calendar events from {From} to {To}",
            result.Count,
            query.From,
            query.To);

        return result;
    }
}
