using Core.CPQ.Company.Contract.Dto;
using Core.CPQ.Company.Contract.Interfaces;
using Core.CPQ.Framework.Features;

namespace Core.CPQ.Company.Services;

public class SystemFeatureService(ISystemFeatureCatalog featureCatalog) : ISystemFeatureService
{
    public IEnumerable<SystemFeatureDto> GetAll()
    {
        return featureCatalog.GetAll().Select(ToDto);
    }

    private static SystemFeatureDto ToDto(SystemFeatureDefinition feature)
    {
        return new SystemFeatureDto
        {
            Id = feature.Id,
            Name = feature.Name,
            Description = feature.Description
        };
    }
}
