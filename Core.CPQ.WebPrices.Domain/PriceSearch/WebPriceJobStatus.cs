namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Описывает состояние жизненного цикла задачи поиска цен по всему файлу.
/// </summary>
public enum WebPriceJobStatus
{
    /// <summary>
    /// Задача принята и ожидает обработки.
    /// </summary>
    Queued = 0,

    /// <summary>
    /// Задача сейчас обрабатывает строки товаров.
    /// </summary>
    Running = 1,

    /// <summary>
    /// Задача завершилась, и все строки товаров были обработаны успешно.
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Задача завершилась, но одна или несколько строк были обработаны с ошибками или предупреждениями.
    /// </summary>
    CompletedWithErrors = 3,

    /// <summary>
    /// Задача завершилась ошибкой до формирования пригодного результата.
    /// </summary>
    Failed = 4,

    /// <summary>
    /// Задача была отменена до завершения.
    /// </summary>
    Cancelled = 5
}
