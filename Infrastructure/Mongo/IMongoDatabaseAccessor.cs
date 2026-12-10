using MongoDB.Driver;

namespace InventoryManager.Infrastructure.Mongo;

public interface IMongoDatabaseAccessor
{
    bool IsConfigured { get; }
    IMongoDatabase? GetDatabaseOrNull();
}
