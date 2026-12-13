namespace Core.CPQ.Framework.Mongo.Repository;

/// <summary>
/// Аттрибут для указания названия коллекции монги.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class CollectionNameAttribute : Attribute
{
    public string CollectionName { get; }
    public CollectionNameAttribute(string collectionName) => CollectionName = collectionName;
}
