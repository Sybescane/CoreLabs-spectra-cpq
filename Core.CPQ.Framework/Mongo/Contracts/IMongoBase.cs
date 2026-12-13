using Core.CPQ.Framework.Mongo.Repository;

namespace Core.CPQ.Framework.Mongo.Contracts;

public interface IMongoBase
{
    string Id { get; set; }
    Audit? AuditInfo { get; set; }
}
