namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Extension methods для коллекций товаров, прочитанных из Excel.
/// </summary>
public static class WebPriceProductExtensions
{
    extension(IEnumerable<WebPriceProduct> products)
    {
        /// <summary>
        /// Возвращает товары в порядке строк исходного Excel-файла.
        /// </summary>
        public IReadOnlyCollection<WebPriceProduct> InRowOrder()
        {
            return products
                .OrderBy(x => x.RowNumber)
                .ToArray();
        }
    }
}
