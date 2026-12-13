namespace Core.CPQ.Company.Contract;

public interface IAdminCompanyInitializer
{
    Task<Guid> Initialize();
}