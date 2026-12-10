using Microsoft.Data.Sqlite;

namespace InventoryManager.Infrastructure.Data;

public static class SqliteDatabaseOptions
{
    public static string DatabasePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "StockFlow", "stockflow.db");

    public static string ConnectionString
    {
        get
        {
            var builder = new SqliteConnectionStringBuilder { DataSource = DatabasePath, ForeignKeys = true, Pooling = true, DefaultTimeout = 30 };
            return builder.ToString();
        }
    }

    public static void EnsureDirectoryExists() => Directory.CreateDirectory(Path.GetDirectoryName(DatabasePath)!);
}
