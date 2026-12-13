using Core.CPQ.Framework.Mongo.Contracts;

namespace Core.CPQ.Framework.Mongo.Repository;

public class MongoBaseWithCompanyId : MongoBase, IMongoBaseWithCompanyId
{
    public string CompanyId { get; set; } = null!;
}