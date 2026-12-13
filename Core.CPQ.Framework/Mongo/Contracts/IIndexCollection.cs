using Core.CPQ.Framework.Mongo.Repository;
using MongoDB.Driver;

namespace Core.CPQ.Framework.Mongo.Contracts;

public interface IIndexCollection
{
    Task ConfigureIndexesAsync();
}