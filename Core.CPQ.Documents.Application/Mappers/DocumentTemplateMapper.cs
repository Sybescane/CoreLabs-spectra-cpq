using Core.CPQ.Documents.Contract.Responses;
using Core.CPQ.Documents.Contract.Responses.Enums;
using Core.CPQ.Documents.Domain.Documents;

namespace Core.CPQ.Documents.Application.Mappers;

internal static class DocumentTemplateMapper
{
    public static DocumentTemplateResponse ToResponse(
        DocumentTemplate template,
        DocumentTemplateVersion? draftVersion = null)
    {
        return new DocumentTemplateResponse
        {
            Id = template.Id,
            Name = template.Name,
            Description = template.Description,
            PublishedVersionId = template.PublishedVersionId,
            DraftVersionId = template.DraftVersionId,
            IsArchived = template.IsArchived,
            DraftVersion = draftVersion is null ? null : ToVersionResponse(draftVersion)
        };
    }

    public static DocumentTemplateVersionResponse ToVersionResponse(DocumentTemplateVersion version)
    {
        return new DocumentTemplateVersionResponse
        {
            Id = version.Id,
            Number = version.Number,
            Status = ToDto(version.Status),
            HtmlContent = version.HtmlContent,
            ReferencedVariables = version.ReferencedVariables,
            CreatedAt = version.CreatedAt,
            CreatedBy = version.CreatedBy,
            ConcurrencyToken = version.ConcurrencyToken
        };
    }

    private static DocumentTemplateVersionStatusDto ToDto(DocumentTemplateVersionStatus status)
    {
        return status switch
        {
            DocumentTemplateVersionStatus.Draft => DocumentTemplateVersionStatusDto.Draft,
            DocumentTemplateVersionStatus.Published => DocumentTemplateVersionStatusDto.Published,
            DocumentTemplateVersionStatus.Superseded => DocumentTemplateVersionStatusDto.Superseded,
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, null)
        };
    }
}
