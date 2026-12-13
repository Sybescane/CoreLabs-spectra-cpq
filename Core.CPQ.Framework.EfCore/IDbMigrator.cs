namespace Core.CPQ.Framework.EfCore;

public interface IDbMigrator
{
    Task MigrateAsync(CancellationToken cancellationToken = default);
}
