using Core.CPQ.Framework.Mongo.Contracts;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Core.CPQ.Framework.Mongo.Repository;

public abstract class MongoBase : IMongoBase
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public string Id { get; set; } = null!;

    public Audit AuditInfo { get; set; } = null!;
}
