namespace ICCorp.Login.Infrastructure.Configuration;

/// <summary>
/// MongoDB configuration settings
/// </summary>
public class MongoDbSettings
{
    public const string SectionName = "MongoDB";

    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public int MaxConnectionPoolSize { get; set; } = 100;
    public int ConnectTimeoutSeconds { get; set; } = 30;
    public int ServerSelectionTimeoutSeconds { get; set; } = 30;
}



