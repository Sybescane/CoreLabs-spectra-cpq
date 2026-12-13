using Core.CPQ.WebPrices.Contract.Responses;
using Core.CPQ.WebPrices.Domain.Jobs;

namespace Core.CPQ.WebPrices.Application.Jobs;

/// <summary>
/// Mapper доменной WebPrices-задачи в DTO ответа API.
/// </summary>
internal static class WebPriceJobResponseMapper
{
    /// <summary>
    /// Выполняет операцию To Short Response в WebPrices.
    /// </summary>
    public static WebPriceJobShortResponse ToShortResponse(WebPriceJob job)
    {
        return new WebPriceJobShortResponse
        {
            Id = job.Id,
            Status = job.Status.ToString(),
            OriginalFileName = job.OriginalFileName,
            TotalItems = job.TotalItems,
            ProcessedItems = job.ProcessedItems,
            SuccessItems = job.SuccessItems,
            FailedItems = job.FailedItems,
            CreatedAt = job.AuditInfo.CreatedAt,
            StartedAt = job.StartedAt,
            FinishedAt = job.FinishedAt
        };
    }

    /// <summary>
    /// Выполняет операцию To Response в WebPrices.
    /// </summary>
    public static WebPriceJobResponse ToResponse(
        WebPriceJob job,
        WebPriceJobSubmittedByResponse submittedBy)
    {
        return new WebPriceJobResponse
        {
            Id = job.Id,
            Status = job.Status.ToString(),
            OriginalFileName = job.OriginalFileName,
            SubmittedBy = submittedBy,
            TotalItems = job.TotalItems,
            ProcessedItems = job.ProcessedItems,
            SuccessItems = job.SuccessItems,
            FailedItems = job.FailedItems,
            LastError = job.LastError,
            CreatedAt = job.AuditInfo.CreatedAt,
            StartedAt = job.StartedAt,
            FinishedAt = job.FinishedAt
        };
    }
}
