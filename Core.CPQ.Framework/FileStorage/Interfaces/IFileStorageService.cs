namespace Core.CPQ.Framework.FileStorage.Interfaces;

public interface IFileStorageService
{
    /// <summary>
    /// Получение файла в виде потока.
    /// </summary>
    /// <param name="bucketName">Имя бакета.</param>
    /// <param name="objectName">Имя объекта (файла).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Поток с данными файла.</returns>
    Task<Stream> GetObjectAsync(string bucketName, string objectName, CancellationToken cancellationToken);

    /// <summary>
    /// Загрузка файла в хранилище.
    /// </summary>
    /// <param name="bucketName">Имя бакета.</param>
    /// <param name="objectName">Имя объекта (файла).</param>
    /// <param name="fileStream">Поток с данными файла.</param>
    /// <param name="contentType">Тип контента (MIME-type).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Уникальный идентификатор (ETag) загруженного файла.</returns>
    Task<string> PutObjectAsync(string bucketName, string objectName, Stream fileStream, string contentType, CancellationToken cancellationToken);

    /// <summary>
    /// Генерация временной ссылки для скачивания файла.
    /// </summary>
    /// <param name="bucketName">Имя бакета.</param>
    /// <param name="objectName">Имя объекта (файла).</param>
    /// <param name="expirySeconds">Срок действия ссылки в секундах.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>URL для скачивания файла.</returns>
    Task<string> PresignedGetObjectAsync(string bucketName, string objectName, int expirySeconds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Создание бакета, если он не существует.
    /// </summary>
    /// <param name="bucketName">Имя бакета.</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task MakeBucketAsync(string bucketName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаление файла из хранилища.
    /// </summary>
    /// <param name="bucketName">Имя бакета.</param>
    /// <param name="objectName">Имя объекта (файла).</param>
    /// <param name="cancellationToken">Токен отмены.</param>
    Task RemoveObjectAsync(string bucketName, string objectName, CancellationToken cancellationToken = default);
}
