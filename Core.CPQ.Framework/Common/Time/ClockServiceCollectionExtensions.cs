using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Core.CPQ.Framework.Common.Time;

public static class ClockServiceCollectionExtensions
{
    public static IServiceCollection AddCoreClock(this IServiceCollection services)
    {
        services.TryAddSingleton<IClock, SystemClock>();
        return services;
    }
}
