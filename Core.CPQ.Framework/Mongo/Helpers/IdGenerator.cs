using MongoDB.Bson;

namespace Core.CPQ.Framework.Mongo.Helpers;

public static class IdGenerator
{
    public static string NewId => ObjectId.GenerateNewId().ToString();

    public static string GetNewId() => ObjectId.GenerateNewId().ToString();
}