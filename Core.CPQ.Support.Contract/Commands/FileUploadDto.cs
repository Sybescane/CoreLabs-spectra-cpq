namespace Core.CPQ.Support.Contract.Commands;

public class FileUploadDto
{
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public Stream Stream { get; set; } = null!;
}