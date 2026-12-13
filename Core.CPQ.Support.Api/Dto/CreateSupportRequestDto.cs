using Microsoft.AspNetCore.Http;

namespace Core.CPQ.Support.Api.Dto;

public class CreateSupportRequest
{
    public string Comment { get; set; } = null!;
    public bool IsContactAllowed { get; set; }

    public List<IFormFile> Files { get; set; } = [];
}