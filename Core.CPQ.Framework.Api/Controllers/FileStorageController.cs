using Core.CPQ.Framework.FileStorage.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Minio.Exceptions;

namespace Core.CPQ.Framework.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/storage")]
public class FileStorageController : ControllerBase
{
    private readonly IFileStorageService _fileStorageService;

    public FileStorageController(IFileStorageService fileStorageService)
    {
        _fileStorageService = fileStorageService;
    }

    [HttpPost("upload/{bucketName}/{fileName}")]
    public async Task<IActionResult> UploadFile(string bucketName, string fileName, IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return BadRequest("Требуется файл");

        try
        {
            await using var stream = file.OpenReadStream();
            var fileId = await _fileStorageService.PutObjectAsync(bucketName, fileName, stream, file.ContentType, ct);
            return Ok(new { FileId = fileId });
        }
        catch (Exception)
        {
            return StatusCode(500, "Внутренняя ошибка сервера при загрузке файла.");
        }
    }

    [HttpGet("download/{bucketName}/{fileName}")]
    public async Task<IActionResult> DownloadFile(string bucketName, string fileName, CancellationToken ct)
    {
        try
        {
            var stream = await _fileStorageService.GetObjectAsync(bucketName, fileName, ct);
            return File(stream, "application/octet-stream", fileName);
        }
        catch (ObjectNotFoundException)
        {
            return NotFound($"Файл {fileName} не найден в бакете {bucketName}.");
        }
        catch (Exception)
        {
            return StatusCode(500, "Внутренняя ошибка сервера при скачивании файла.");
        }
    }

    [HttpGet("presigned-url/{bucketName}/{fileName}")]
    [ProducesResponseType(typeof(string), 200)]
    public async Task<IActionResult> GetPresignedUrl(string bucketName, string fileName, CancellationToken ct)
    {
        try
        {
            var url = await _fileStorageService.PresignedGetObjectAsync(bucketName, fileName, 3600, ct);
            return Ok(url);
        }
        catch (ObjectNotFoundException)
        {
            return NotFound($"Файл {fileName} не найден в бакете {bucketName}.");
        }
        catch (Exception)
        {
            return StatusCode(500, "Внутренняя ошибка сервера при генерации ссылки.");
        }
    }

    [HttpDelete("file/{bucketName}/{fileName}")]
    public async Task<IActionResult> DeleteFile(string bucketName, string fileName, CancellationToken ct)
    {
        try
        {
            await _fileStorageService.RemoveObjectAsync(bucketName, fileName, ct);
            return Ok($"Файл {fileName} удален из {bucketName}");
        }
        catch (Exception)
        {
            return StatusCode(500, "Внутренняя ошибка сервера при удалении файла.");
        }
    }
}
