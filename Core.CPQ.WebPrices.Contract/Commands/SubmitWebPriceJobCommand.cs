using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.WebPrices.Contract.Commands;

/// <summary>
/// CQRS-команда WebPrices.
/// </summary>
public sealed record SubmitWebPriceJobCommand : ICommand<Guid>
{
    /// <summary>
    /// Контекст пользователя и компании, запускающих WebPrices-задачу.
    /// </summary>
    public required RequestContext Context { get; init; }

    /// <summary>
    /// Загружаемый Excel-файл с товарами.
    /// </summary>
    public required Stream File { get; init; }

    /// <summary>
    /// Имя файла для скачивания или сохранения.
    /// </summary>
    public required string FileName { get; init; }

    /// <summary>
    /// MIME type файла.
    /// </summary>
    public required string ContentType { get; init; }

    /// <summary>
    /// Максимальное количество ссылок поисковой выдачи для анализа по одной строке.
    /// </summary>
    public int MaxLinks { get; init; } = 10;

    /// <summary>
    /// Название Excel-колонки, из которой берется товарный поисковый запрос.
    /// </summary>
    public string? ProductColumn { get; init; }
}
