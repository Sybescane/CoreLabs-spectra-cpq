using Core.CPQ.Framework.FileStorage.Interfaces;
using Core.CPQ.Framework.FileStorage.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Minio;

namespace Core.CPQ.Framework.FileStorage;

public static class FileStorageExtension
{
    // Основной метод - принимает готовые настройки (рекомендуемый)
    public static IServiceCollection AddCoreFileStorage(this IServiceCollection services, MinioStorageSettings settings)
    {
        // Регистрируем настройки как singleton
        services.AddSingleton(settings);
        services.AddSingleton<IOptions<MinioStorageSettings>>(Options.Create(settings));
        
        return services.AddCoreFileStorageInternal();
    }

    // Перегрузка - принимает Action для конфигурации (альтернативный вариант)
    public static IServiceCollection AddCoreFileStorage(this IServiceCollection services, Action<MinioStorageSettings> configureOptions)
    {
        // Регистрируем через стандартный Options pattern
        services.Configure(configureOptions);
        
        return services.AddCoreFileStorageInternal();
    }

    // Внутренний метод с общей логикой регистрации
    private static IServiceCollection AddCoreFileStorageInternal(this IServiceCollection services)
    {
        // Регистрируем MinIO клиент
        services.AddSingleton<IMinioClient>(sp =>
        {
            // Пытаемся получить настройки разными способами
            var settings = sp.GetService<MinioStorageSettings>();
            if (settings != null)
            {
                return CreateMinioClient(settings);
            }
            
            var options = sp.GetService<IOptions<MinioStorageSettings>>();
            if (options?.Value != null)
            {
                return CreateMinioClient(options.Value);
            }
            
            throw new InvalidOperationException("MinioStorageSettings not registered. Call AddCoreFileStorage with valid settings.");
        });
        
        services.AddScoped<IFileStorageService, MinioFileStorageService>();
        services.AddScoped<BucketInitializer>();
        
        return services;
    }

    private static IMinioClient CreateMinioClient(MinioStorageSettings config)
    {
        return new MinioClient()
            .WithEndpoint(config.Endpoint)
            .WithCredentials(config.AccessKey, config.SecretKey)
            .WithSSL(config.UseSSL)
            .Build();
    }
    
    public static async ValueTask InitBucketsAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var bucketInitializer = scope.ServiceProvider.GetRequiredService<BucketInitializer>();
        await bucketInitializer.Initialize();
    }
}
