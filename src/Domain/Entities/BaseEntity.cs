using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ICCorp.Login.Domain.Entities;

/// <summary>
/// Base entity for all domain entities with MongoDB ID
/// </summary>
public abstract class BaseEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}



