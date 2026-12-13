namespace Core.CPQ.Framework.Context;

public sealed record RequestContext(
    CompanyContext Company,
    ActorContext Actor)
{
    public Guid CompanyId => Company.CompanyId;

    public Guid MembershipId => Actor.MembershipId
                                ?? throw new InvalidOperationException("Membership context is required.");

    public Guid AccountId => Actor.AccountId;
}
