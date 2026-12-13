namespace Core.CPQ.Company.Contract.Exceptions;

public class CompanyAccessDeniedException : Exception
{
    public string CompanyId { get; }

    public CompanyAccessDeniedException(string companyId)
        : base($"Доступ к компании {companyId} запрещен")
    {
        CompanyId = companyId;
    }
}
