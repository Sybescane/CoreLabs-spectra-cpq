using Core.CPQ.Company.Contract.Dto;

namespace Core.CPQ.Company.Contract.Interfaces;

public interface ISystemFeatureService
{
    IEnumerable<SystemFeatureDto> GetAll();
}