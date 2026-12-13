using Core.CPQ.ProductConfigurator.Domain.Events.Aggregates;

namespace Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;

/// <summary>
/// Репозиторий событий.
/// </summary>
public interface IEventRepository : IApplicationRepository<Event>
{
    /// <summary>Возвращает событие компании по идентификатору.</summary>
    /// <param name="id">Идентификатор события.</param>
    /// <param name="companyId">Идентификатор компании.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Найденное событие либо <see langword="null"/>.</returns>
    Task<Event?> GetByIdAsync(Guid id, Guid companyId, CancellationToken ct = default);
    /// <summary>Возвращает события компании, пересекающие заданный период.</summary>
    /// <param name="companyId">Идентификатор компании.</param>
    /// <param name="from">Начало периода.</param>
    /// <param name="to">Окончание периода.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns>Список событий.</returns>
    Task<List<Event>> GetByPeriodAsync(
        Guid companyId,
        DateTime from,
        DateTime to,
        CancellationToken ct = default);
    /// <summary>Проверяет пересечение события с другими событиями исполнителя.</summary>
    /// <param name="companyId">Идентификатор компании.</param>
    /// <param name="executorId">Идентификатор исполнителя.</param>
    /// <param name="startedAt">Дата и время начала события.</param>
    /// <param name="endsAt">Дата и время окончания события.</param>
    /// <param name="excludedEventId">Идентификатор события, исключаемого из проверки.</param>
    /// <param name="ct">Токен отмены.</param>
    /// <returns><see langword="true"/>, если найдено пересекающееся событие.</returns>
    Task<bool> HasExecutorOverlapAsync(
        Guid companyId,
        Guid executorId,
        DateTime startedAt,
        DateTime endsAt,
        Guid excludedEventId,
        CancellationToken ct = default);
}
