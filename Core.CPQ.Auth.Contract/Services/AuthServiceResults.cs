using Core.CPQ.Auth.Contract.Dto;
using Core.CPQ.Auth.Contract.Dto.Auth;
using Core.CPQ.Auth.Contract.Errors;

namespace Core.CPQ.Auth.Contract.Services;

public union LoginResult(
    LoginResponse,
    InvalidCredentialsError,
    PlatformAdminCustomerLoginError,
    NoActiveMembershipsError);

public union LoginPlatformAdminResult(
    TokenPairDto,
    InvalidCredentialsError,
    CustomerPlatformAdminLoginError);

public union SelectMembershipResult(
    TokenPairDto,
    InvalidMembershipSelectionTokenError,
    MembershipUnavailableError);

public union RefreshTokenResult(
    string,
    InvalidCredentialsError,
    MembershipContextRequiredError,
    MembershipContextInvalidError);
