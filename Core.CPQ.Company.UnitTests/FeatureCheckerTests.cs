using System.Linq.Expressions;
using Core.CPQ.Company.Contract.Enum;
using Core.CPQ.Company.Contract.Exceptions;
using Core.CPQ.Company.Domain.Repositories;
using Core.CPQ.Company.Services;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Features;
using Core.CPQ.Framework.Persistence;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using CompanyEntity = Core.CPQ.Company.Domain.Entities.Company;

namespace Core.CPQ.Company.UnitTests;

public sealed class FeatureCheckerTests
{
    private const string TestFeatureId = "test_feature";

    [Fact]
    public async Task HasFeatureAsync_UsesCacheUntilCompanyCacheInvalidated()
    {
        var company = CreateCompany([TestFeatureId]);
        var repository = new FakeCompanyRepository(company);
        var cache = new InMemoryFeatureStateCache(new MemoryCache(new MemoryCacheOptions()));
        var checker = new FeatureChecker(repository, CreateFeatureCatalog(), cache);

        var firstResult = await checker.HasFeatureAsync(company.Id, TestFeatureId);
        company.SystemFeatures.Clear();
        var secondResult = await checker.HasFeatureAsync(company.Id, TestFeatureId);

        cache.Invalidate(company.Id);
        var thirdResult = await checker.HasFeatureAsync(company.Id, TestFeatureId);

        Assert.True(firstResult);
        Assert.True(secondResult);
        Assert.False(thirdResult);
        Assert.Equal(2, repository.GetByIdCalls);
    }

    [Fact]
    public async Task UpdateSystemFeatures_AllowsSuperAdminFromAnotherCompanyAndInvalidatesCache()
    {
        var company = CreateCompany([]);
        var repository = new FakeCompanyRepository(company);
        var cache = new RecordingFeatureStateCache();
        var unitOfWork = new FakeCompanyUnitOfWork();
        var service = CreateCompanyService(
            repository,
            cache,
            unitOfWork);

        await service.UpdateSystemFeatures(
            CreateActor(isSuperAdmin: true),
            company.Id,
            [TestFeatureId, TestFeatureId]);

        Assert.Equal([TestFeatureId], company.SystemFeatures);
        Assert.Equal(company.Id, cache.InvalidatedCompanyId);
        Assert.Equal(1, unitOfWork.SaveChangesCalls);
    }

    [Fact]
    public async Task UpdateSystemFeatures_ThrowsWhenCurrentUserIsNotSuperAdmin()
    {
        var company = CreateCompany([]);
        var service = CreateCompanyService(
            new FakeCompanyRepository(company),
            new RecordingFeatureStateCache(),
            new FakeCompanyUnitOfWork());

        await Assert.ThrowsAsync<CompanyAccessDeniedException>(
            () => service.UpdateSystemFeatures(
                CreateActor(isSuperAdmin: false),
                company.Id,
                [TestFeatureId]));
    }

    private static CompanyServices CreateCompanyService(
        ICompanyRepository companyRepository,
        IFeatureStateCache featureStateCache,
        ICompanyUnitOfWork unitOfWork)
    {
        return new CompanyServices(
            companyRepository,
            invitationService: null!,
            orgStructService: null!,
            roleService: null!,
            CreateFeatureCatalog(),
            featureStateCache,
            unitOfWork);
    }

    private static ActorContext CreateActor(bool isSuperAdmin)
    {
        return new ActorContext(
            Guid.NewGuid(),
            "Test User",
            isSuperAdmin,
            new HashSet<string>());
    }

    private static ISystemFeatureCatalog CreateFeatureCatalog()
    {
        return new ServiceCollection()
            .AddSystemFeatureProvider<TestFeatureProvider>()
            .BuildServiceProvider()
            .GetRequiredService<ISystemFeatureCatalog>();
    }

    private static CompanyEntity CreateCompany(IReadOnlyCollection<string> features)
    {
        return new CompanyEntity
        {
            Id = Guid.NewGuid(),
            Name = "Test company",
            Inn = "123",
            Address = "Test address",
            MaxWorkerCount = 10,
            Status = CompanyStatus.Active,
            TariffPlan = CompanyTariffPlan.Base,
            SystemFeatures = features.ToList(),
            AuditInfo = new Audit
            {
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "test",
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = "test"
            }
        };
    }

    private sealed class TestFeatureProvider : ISystemFeatureProvider
    {
        public IReadOnlyCollection<SystemFeatureDefinition> GetFeatures()
        {
            return [new(TestFeatureId, "Tests", "Test feature", "Test feature description")];
        }
    }

    private sealed class RecordingFeatureStateCache : IFeatureStateCache
    {
        public Guid? InvalidatedCompanyId { get; private set; }

        public Task<IReadOnlySet<string>> GetOrAddAsync(
            Guid companyId,
            Func<CancellationToken, Task<IEnumerable<string>>> factory,
            CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public void Invalidate(Guid companyId)
        {
            InvalidatedCompanyId = companyId;
        }
    }

    private sealed class FakeCompanyUnitOfWork : ICompanyUnitOfWork
    {
        public int SaveChangesCalls { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            SaveChangesCalls++;
            return Task.FromResult(1);
        }

        public Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }
    }

    private sealed class FakeCompanyRepository(CompanyEntity company) : ICompanyRepository
    {
        public int GetByIdCalls { get; private set; }

        public Task<CompanyEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            GetByIdCalls++;
            return Task.FromResult(id == company.Id ? company : null);
        }

        public Task<CompanyEntity?> GetByInnAsync(string inn, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(company.Inn == inn ? company : null);
        }

        public void Update(CompanyEntity entity)
        {
        }

        public Task<List<CompanyEntity>> GetAllAsync(CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public Task<List<CompanyEntity>> FindAsync(
            Expression<Func<CompanyEntity, bool>> predicate,
            CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public Task<bool> ExistsAsync(
            Expression<Func<CompanyEntity, bool>> predicate,
            CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public Task<int> CountAsync(CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public Task<int> CountAsync(
            Expression<Func<CompanyEntity, bool>> predicate,
            CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public Task<List<CompanyEntity>> GetByPageAsync(
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public Task AddAsync(CompanyEntity entity, CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public Task AddRangeAsync(CompanyEntity[] entity, CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public void Delete(CompanyEntity entity)
        {
            throw new NotSupportedException();
        }

        public Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public Task<int> DeleteManyAsync(List<Guid> ids, CancellationToken ct)
        {
            throw new NotSupportedException();
        }
    }
}
