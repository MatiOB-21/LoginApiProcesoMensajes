namespace ICCorp.Login.Domain.Entities;

/// <summary>
/// Attribute to specify MongoDB collection name for domain entities
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class BsonCollectionAttribute : Attribute
{
    public string CollectionName { get; }

    public BsonCollectionAttribute(string collectionName)
    {
        if (string.IsNullOrWhiteSpace(collectionName))
            throw new ArgumentException("Collection name cannot be empty", nameof(collectionName));

        CollectionName = collectionName;
    }
}



