using Core.CPQ.Auth.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Auth.Infrastructure.Persistence;

public class AuthDbContext(DbContextOptions<AuthDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new AccountConfiguration());
        builder.ApplyConfiguration(new ExternalIdentityConfiguration());
        builder.ApplyConfiguration(new InvitationConfiguration());
        builder.ApplyConfiguration(new PasswordResetAttemptConfiguration());
        builder.ApplyConfiguration(new SessionConfiguration());

        base.OnModelCreating(builder);
    }
}
