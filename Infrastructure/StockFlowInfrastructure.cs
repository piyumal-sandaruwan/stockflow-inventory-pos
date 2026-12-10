using InventoryManager.Infrastructure.Data;
using InventoryManager.Infrastructure.Inventory;
using InventoryManager.Infrastructure.Mongo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryManager.Infrastructure;

public static class StockFlowInfrastructure
{
    public static IServiceCollection AddStockFlowInfrastructure(this IServiceCollection services)
    {
        SqliteDatabaseOptions.EnsureDirectoryExists();
        services.AddDbContext<StockFlowDbContext>(options => options.UseSqlite(SqliteDatabaseOptions.ConnectionString));
        services.AddScoped<InventoryMovementService>();
        services.AddSingleton<IMongoDatabaseAccessor>(_ => new MongoDatabaseAccessor(MongoAtlasOptions.FromEnvironment()));
        return services;
    }
}
