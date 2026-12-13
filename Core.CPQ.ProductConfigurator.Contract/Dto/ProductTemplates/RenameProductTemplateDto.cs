using System.ComponentModel.DataAnnotations;

namespace Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;

public sealed class RenameProductTemplateDto
{
    [Required]
    public string Name { get; init; } = null!;
}