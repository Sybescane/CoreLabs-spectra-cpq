using Core.CPQ.Company.Contract.Enum;
using Core.CPQ.Framework.Mongo.Repository;
using Core.CPQ.Framework.Persistence;
using Audit = Core.CPQ.Framework.Persistence.Audit;

namespace Core.CPQ.Company.Domain.Entities;

[CollectionName("Companies")]
public class Company : Entity, IAuditable
{
    public required string Name { get; set; }

    public required string Inn { get; set; }

    public required string Address { get; set; }

    public required int MaxWorkerCount { get; set; }

    public required CompanyStatus Status { get; set; }
    public required CompanyTariffPlan TariffPlan { get; set; }
    public List<string> SystemFeatures { get; set; } = [];
    public required Audit AuditInfo { get; set; }
}
