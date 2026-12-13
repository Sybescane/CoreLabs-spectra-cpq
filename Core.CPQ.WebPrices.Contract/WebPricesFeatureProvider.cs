using Core.CPQ.Framework.Features;

namespace Core.CPQ.WebPrices.Contract;

/// <summary>
/// Провайдер внешней или доменной возможности WebPrices.
/// </summary>
public sealed class WebPricesFeatureProvider : ISystemFeatureProvider
{
    /// <summary>
    /// Возвращает feature definitions модуля WebPrices.
    /// </summary>
    public IReadOnlyCollection<SystemFeatureDefinition> GetFeatures()
    {
        return
        [
            new(
                WebPricesFeatureIds.WebPriceSearch,
                "WebPrices",
                "Поиск цен в интернете",
                "Загрузка Excel-файла и автоматический подбор цен по интернет-источникам")
        ];
    }
}
