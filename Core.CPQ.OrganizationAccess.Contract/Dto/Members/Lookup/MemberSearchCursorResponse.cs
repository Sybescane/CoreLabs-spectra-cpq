namespace Core.CPQ.OrganizationAccess.Contract.Dto.Members.Lookup;

public class MemberSearchCursorResponse
{
    public List<MemberLookupDto> Items { get; init; } = [];
    public bool HasMore { get; init; }
    public string? NextLastFio { get; init; }
    public Guid? NextLastMembershipId { get; init; }
}
