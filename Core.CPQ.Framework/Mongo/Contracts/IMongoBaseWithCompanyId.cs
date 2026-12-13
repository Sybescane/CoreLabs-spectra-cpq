using Core.CPQ.Framework.Mongo.Contracts;

namespace Core.CPQ.Framework.Mongo.Contracts;

internal interface IMongoBaseWithCompanyId : IMongoBase
{
    public string CompanyId { get; set; }   
}