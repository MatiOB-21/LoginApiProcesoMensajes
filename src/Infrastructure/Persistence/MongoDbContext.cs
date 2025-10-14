using ICCorp.Login.Domain.Entities;
using ICCorp.Login.Infrastructure.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ICCorp.Login.Infrastructure.Persistence;

/// <summary>
/// MongoDB context for database operations
/// </summary>
public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        var mongoSettings = settings.Value;

        var clientSettings = MongoClientSettings.FromConnectionString(mongoSettings.ConnectionString);
        clientSettings.MaxConnectionPoolSize = mongoSettings.MaxConnectionPoolSize;
        clientSettings.ConnectTimeout = TimeSpan.FromSeconds(mongoSettings.ConnectTimeoutSeconds);
        clientSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(mongoSettings.ServerSelectionTimeoutSeconds);

        var client = new MongoClient(clientSettings);
        _database = client.GetDatabase(mongoSettings.DatabaseName);
    }

    public IMongoCollection<T> GetCollection<T>(string? collectionName = null) where T : class
    {
        var name = collectionName ?? GetCollectionName<T>();
        return _database.GetCollection<T>(name);
    }

    private static string GetCollectionName<T>() where T : class
    {
        var attribute = (BsonCollectionAttribute?)Attribute.GetCustomAttribute(
            typeof(T), 
            typeof(BsonCollectionAttribute));

        return attribute?.CollectionName 
            ?? throw new InvalidOperationException($"Type {typeof(T).Name} is missing BsonCollectionAttribute");
    }

    public async Task<bool> PingAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _database.RunCommandAsync<MongoDB.Bson.BsonDocument>(
                new MongoDB.Bson.BsonDocument("ping", 1),
                cancellationToken: cancellationToken);
            return true;
        }
        catch
        {
            return false;
        }
    }
}



