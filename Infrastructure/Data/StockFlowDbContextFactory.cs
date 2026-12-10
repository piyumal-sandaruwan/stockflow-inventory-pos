using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace InventoryManager.Infrastructure.Data;

public sealed class StockFlowDbContextFactory : IDesignTimeDbContextFactory<StockFlowDbContext>
{
    public StockFlowDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<StockFlowDbContext>().UseSqlite(SqliteDatabaseOptions.ConnectionString).Options;
        return new StockFlowDbContext(options);
    }
}
