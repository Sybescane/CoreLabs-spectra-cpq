using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Core.CPQ.Company.Infrastructure.Persistence;

internal sealed class CompanyDataMigrator(
    LegacyCompanyDbContext legacyDbContext,
    CompanyDbContext companyDbContext,
    ILogger<CompanyDataMigrator> logger)
{
    public async Task MigrateAsync(CancellationToken cancellationToken = default)
    {
        List<Company.Domain.Entities.Company> legacyCompanies;
        try
        {
            legacyCompanies = await legacyDbContext.Companies
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
        catch (PostgresException ex) when (ex.SqlState is PostgresErrorCodes.UndefinedTable or PostgresErrorCodes.InvalidCatalogName)
        {
            logger.LogInformation("Legacy companies source is not available. Skipping company data migration.");
            return;
        }

        if (legacyCompanies.Count == 0)
        {
            logger.LogInformation("Legacy companies table is empty. Nothing to migrate.");
            return;
        }

        var legacyCompanyIds = legacyCompanies.Select(x => x.Id).ToArray();
        var legacyCompanyInns = legacyCompanies.Select(x => x.Inn).ToArray();
        var existingCompanies = await companyDbContext.Set<Company.Domain.Entities.Company>()
            .Where(x => legacyCompanyIds.Contains(x.Id) || legacyCompanyInns.Contains(x.Inn))
            .Select(x => new { x.Id, x.Inn })
            .ToListAsync(cancellationToken);
        var existingIdSet = existingCompanies.Select(x => x.Id).ToHashSet();
        var existingInnSet = existingCompanies.Select(x => x.Inn).ToHashSet();

        var missingCompanies = legacyCompanies
            .Where(x => !existingIdSet.Contains(x.Id) && !existingInnSet.Contains(x.Inn))
            .ToArray();

        if (missingCompanies.Length == 0)
        {
            logger.LogInformation("Company database already contains all legacy companies.");
            return;
        }

        await companyDbContext.Set<Company.Domain.Entities.Company>()
            .AddRangeAsync(missingCompanies, cancellationToken);
        await companyDbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation("Migrated {Count} companies from legacy database.", missingCompanies.Length);
    }
}
