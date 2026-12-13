using Core.CPQ.Support.Infrastructure.Repositories.Configuration;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Support.Infrastructure.Persistence;

public sealed class SupportDbContext(DbContextOptions<SupportDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfiguration(new SupportRequestConfiguration());
        builder.ApplyConfiguration(new SupportRequestAttachmentConfiguration());

        base.OnModelCreating(builder);
    }
}
