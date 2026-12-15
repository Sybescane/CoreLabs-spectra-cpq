using Core.CPQ.Framework.FileStorage.Interfaces;
using Microsoft.Extensions.Logging;
using Minio;
using Minio.DataModel.Args;
using Microsoft.Extensions.Options;

namespace Core.CPQ.Framework.FileStorage.Services;

public class MinioFileStorageService(
    IMinioClient minioClient,
    ILogger<MinioFileStorageService> logger,
    IOptions<MinioStorageSettings> minioStorageSettings)
    : IFileStorageService
{
    private readonly MinioStorageSettings _minioStorageSettings = minioStorageSettings.Value;

    public async Task MakeBucketAsync(string bucketName, CancellationToken cancellationToken)
    {
        bucketName = NormalizeBucketName(bucketName);

        try
        {
            var argsToExists = new BucketExistsArgs().WithBucket(bucketName);
            bool found = await minioClient.BucketExistsAsync(argsToExists, cancellationToken);

            if (!found)
            {
                var argsToMake = new MakeBucketArgs().WithBucket(bucketName);
                await minioClient.MakeBucketAsync(argsToMake, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при создании/проверке bucket {BucketName}", bucketName);
            throw;
        }
    }

    public async Task<string> PutObjectAsync(string bucketName, string objectName, Stream fileStream, string contentType, CancellationToken cancellationToken)
    {
        bucketName = NormalizeBucketName(bucketName);

        try
        {
            var putArgs = new PutObjectArgs()
                .WithBucket(bucketName)
                .WithObject(objectName)
                .WithStreamData(fileStream)
                .WithObjectSize(fileStream.Length)
                .WithContentType(contentType);

            var response = await minioClient.PutObjectAsync(putArgs, cancellationToken);
            return response.Etag;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при загрузке объекта {ObjectName} в bucket {BucketName}", objectName, bucketName);
            throw;
        }
    }

    public async Task<Stream> GetObjectAsync(string bucketName, string objectName, CancellationToken cancellationToken)
    {
        bucketName = NormalizeBucketName(bucketName);

        try
        {
            var statArgs = new StatObjectArgs()
                .WithBucket(bucketName)
                .WithObject(objectName);
            var stat = await minioClient.StatObjectAsync(statArgs, cancellationToken);

            // Minio отдаёт данные только внутри callback, поэтому файл всё равно буферизуется;
            // для полного решения нужен Microsoft.IO.RecyclableMemoryStream.
            var memoryStream = new MemoryStream((int)Math.Min(stat.Size, int.MaxValue));

            var getObjectArgs = new GetObjectArgs()
                .WithBucket(bucketName)
                .WithObject(objectName)
                .WithCallbackStream(async (stream, ct) => await stream.CopyToAsync(memoryStream, ct));

            await minioClient.GetObjectAsync(getObjectArgs, cancellationToken);
            memoryStream.Seek(0, SeekOrigin.Begin);

            return memoryStream;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при получении объекта {ObjectName} из bucket {BucketName}", objectName, bucketName);
            throw;
        }
    }

    public async Task<string> PresignedGetObjectAsync(string bucketName, string objectName, int expirySeconds, CancellationToken cancellationToken)
    {
        bucketName = NormalizeBucketName(bucketName);

        try
        {
            var statArgs = new StatObjectArgs()
                .WithBucket(bucketName)
                .WithObject(objectName);
            await minioClient.StatObjectAsync(statArgs, cancellationToken);

            var presignedArgs = new PresignedGetObjectArgs()
                .WithBucket(bucketName)
                .WithObject(objectName)
                .WithExpiry(expirySeconds)
                .WithHeaders(new Dictionary<string, string> { { "Host", _minioStorageSettings.Endpoint } });

            string url = await minioClient.PresignedGetObjectAsync(presignedArgs);
            url = url.Replace(_minioStorageSettings.Endpoint, _minioStorageSettings.PublicEndpoint);
            return url;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при генерации ссылки на скачивание объекта {ObjectName} из bucket {BucketName}", objectName, bucketName);
            throw;
        }
    }

    public async Task RemoveObjectAsync(string bucketName, string objectName, CancellationToken cancellationToken)
    {
        bucketName = NormalizeBucketName(bucketName);

        try
        {
            var argsToRemove = new RemoveObjectArgs()
                .WithBucket(bucketName)
                .WithObject(objectName);

            await minioClient.RemoveObjectAsync(argsToRemove, cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при удалении объекта {ObjectName} из bucket {BucketName}", objectName, bucketName);
            throw;
        }
    }

    private static string NormalizeBucketName(string bucketName)
    {
        if (string.IsNullOrWhiteSpace(bucketName))
            throw new ArgumentException("Bucket name is required.", nameof(bucketName));

        return bucketName.Trim().ToLowerInvariant();
    }
}
