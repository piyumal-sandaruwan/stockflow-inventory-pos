namespace InventoryManager.Infrastructure.Mongo;

public sealed record MongoAtlasOptions(string ConnectionString, string DatabaseName)
{
    public static MongoAtlasOptions? FromEnvironment()
    {
        var connectionString = Environment.GetEnvironmentVariable("MONGODB_URI");
        var databaseName = Environment.GetEnvironmentVariable("MONGODB_DATABASE");
        return string.IsNullOrWhiteSpace(connectionString) || string.IsNullOrWhiteSpace(databaseName)
            ? null
            : new MongoAtlasOptions(connectionString, databaseName);
    }
}
