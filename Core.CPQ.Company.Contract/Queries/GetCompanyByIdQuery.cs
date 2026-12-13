using Core.CPQ.Company.Contract.Dto;
using CoreLabs.Cqrs;

namespace Core.CPQ.Company.Contract.Queries;

public record GetCompanyByIdQuery(Guid CompanyId) : IQuery<CompanyResponse>;