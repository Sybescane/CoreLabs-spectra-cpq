namespace Core.CPQ.Company.Contract.Dto;

public record CompanyPaginationListDto
{
    public required List<CompanyResponse> Companies { get; init; }
    public int PageCount { get; init; }
}