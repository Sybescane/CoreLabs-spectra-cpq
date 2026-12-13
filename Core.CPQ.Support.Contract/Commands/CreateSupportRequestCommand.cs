using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.Support.Contract.Commands;

public class CreateSupportRequestCommand : ICommand<Guid>
{
    public required RequestContext Context { get; init; }

    public string Comment { get; set; } = null!;
    public bool IsContactAllowed { get; set; }

    public IReadOnlyList<FileUploadDto> Files { get; set; } = [];
}
