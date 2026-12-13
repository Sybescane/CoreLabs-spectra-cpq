using Core.CPQ.Framework.FileStorage.Interfaces;
using Core.CPQ.Framework.IoC;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Core.CPQ.Framework.FileStorage;

public class BucketInitializer : IInitializer
{
    private readonly IFileStorageService _fileStorageService;
    private readonly ILogger<BucketInitializer> _logger;
    private readonly MinioStorageSettings _settings;

    public BucketInitializer(
        IFileStorageService fileStorageService,
        ILogger<BucketInitializer> logger,
        IOptions<MinioStorageSettings> settings)
    {
        _fileStorageService = fileStorageService;
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task Initialize()
    {
        _logger.LogInformation("Инициализация бакетов в Minio...");

        foreach (var bucket in _settings.Buckets.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            try
            {
                await _fileStorageService.MakeBucketAsync(bucket);
                _logger.LogInformation($"Бакет {bucket} успешно проверен/создан.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Не удалось создать бакет {bucket}");
            }
        }
    }
}
