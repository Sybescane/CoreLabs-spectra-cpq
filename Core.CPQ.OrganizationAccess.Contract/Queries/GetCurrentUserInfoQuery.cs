using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Results;
using Core.CPQ.OrganizationAccess.Contract.Dto.Profile;

namespace Core.CPQ.OrganizationAccess.Contract.Queries;

public record GetCurrentUserInfoQuery(RequestContext Context) : IQuery<GetCurrentUserInfoResult>;

public union GetCurrentUserInfoResult(CurrentUserInfoResponse, Error);
