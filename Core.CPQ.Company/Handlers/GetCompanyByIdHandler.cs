using Core.CPQ.Company.Contract.Dto;
using Core.CPQ.Company.Contract.Queries;
using Core.CPQ.Company.Domain.Repositories;
using Core.CPQ.Company.Mappers;
using CoreLabs.Cqrs;

namespace Core.CPQ.Company.Handlers;

public class GetCompanyByIdHandler(
    ICompanyRepository repo)
    : IQueryHandler<GetCompanyByIdQuery, CompanyResponse>
{
    public async Task<CompanyResponse> Handle(GetCompanyByIdQuery query, CancellationToken ct)
    {
        var company = await repo.GetByIdAsync(query.CompanyId, ct);

        if (company is null)
        {
            throw new InvalidOperationException("Компания не найдена");
        }

        return CompanyMapper.ToResponse(company);
    }
}
