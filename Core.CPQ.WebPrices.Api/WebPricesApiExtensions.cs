using Core.CPQ.WebPrices.Api.Endpoints;
using Microsoft.AspNetCore.Routing;

namespace Core.CPQ.WebPrices.Api;

/// <summary>
/// Методы расширения для подключения minimal API endpoints модуля WebPrices.
/// </summary>
public static class WebPricesApiExtensions
{
    /// <summary>
    /// Регистрирует WebPrices endpoints.
    /// </summary>
    public static IEndpointRouteBuilder MapWebPricesApi(this IEndpointRouteBuilder endpoints)
    {
        return endpoints.MapWebPricesApiEndpoints();
    }
}
