using MongoDB.Driver;

namespace InventoryManager.Infrastructure.Mongo;

public sealed class MongoDatabaseAccessor : IMongoDatabaseAccessor
{
    private readonly MongoAtlasOptions? _options;
    private readonly Lazy<IMongoDatabase?> _database;

    public MongoDatabaseAccessor(MongoAtlasOptions? options)
    {
        _options = options;
        _database = new Lazy<IMongoDatabase?>(() =>
        {
            if (_options is null) return null;
            var client = new MongoClient(_options.ConnectionString);
            return client.GetDatabase(_options.DatabaseName);
        });
    }

    public bool IsConfigured => _options is not null;
    public IMongoDatabase? GetDatabaseOrNull() => _database.Value;
}
