using CoreLabs.Cqrs;
using Core.CPQ.Framework.FileStorage.Interfaces;
using Core.CPQ.Support.Contract.Commands;
using Core.CPQ.Support.Domain;
using Core.CPQ.Support.Domain.Repositories;

namespace Core.CPQ.Support.Application.Handlers;

internal class CreateSupportRequestHandler(
    ISupportRequestRepository repository,
    ISupportUnitOfWork unitOfWork,
    IFileStorageService fileStorage)
    : ICommandHandler<CreateSupportRequestCommand, Guid>
{
    public async Task<Guid> Handle(CreateSupportRequestCommand command, CancellationToken ct)
    {
        var membershipId = command.Context.MembershipId;
        var companyId = command.Context.CompanyId;

        var request = SupportRequest.Create(
            companyId: companyId,
            membershipId: membershipId,
            comment: command.Comment,
            isContactAllowed: command.IsContactAllowed);

        foreach (var file in command.Files)
        {
            var objectName = GenerateObjectName(file.FileName);

            await fileStorage.PutObjectAsync(
                SupportStorageBuckets.SupportRequest,
                objectName,
                file.Stream,
                file.ContentType,
                ct);

            request.AddAttachment(file.FileName, objectName);
        }

        await repository.AddAsync(request, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return request.Id;
    }

    private static string GenerateObjectName(string fileName)
    {
        var extension = Path.GetExtension(fileName);
        return $"{Guid.NewGuid()}{extension}";
    }
}
