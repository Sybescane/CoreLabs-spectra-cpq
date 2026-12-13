namespace Core.CPQ.Auth.Services;

internal interface IInvitationEmailBuilder
{
    string BuildInvitationEmail(string invitationLink, string userEmail);
    string BuildInvitationSubject();
}