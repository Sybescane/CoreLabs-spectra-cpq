namespace Core.CPQ.WebPrices.Application.Jobs;

/// <summary>
/// Константы object storage bucket и content type для файлов WebPrices.
/// </summary>
internal static class WebPricesStorageNames
{
    /// <summary>
    /// Имя bucket-а object storage для файлов WebPrices.
    /// </summary>
    public const string BucketName = "webprices";

    /// <summary>
    /// MIME type Excel-файлов WebPrices.
    /// </summary>
    public const string ExcelContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>
    /// Выполняет операцию Create Source Object Name.
    /// </summary>
    public static string CreateSourceObjectName(Guid jobId, string fileName)
    {
        return $"web-prices/{jobId:N}/source/{Path.GetFileName(fileName)}";
    }

    /// <summary>
    /// Выполняет операцию Create Result File Name.
    /// </summary>
    public static string CreateResultFileName(string originalFileName)
    {
        return $"prices_{Path.GetFileName(originalFileName)}";
    }

    /// <summary>
    /// Выполняет операцию Create Result Object Name.
    /// </summary>
    public static string CreateResultObjectName(Guid jobId, string resultFileName)
    {
        return $"web-prices/{jobId:N}/result/{Path.GetFileName(resultFileName)}";
    }
}
