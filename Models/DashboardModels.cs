namespace InventoryManager.Models;

public sealed record ProductRow(string ProductId, string Name, string Category, string UnitPrice, int StockQuantity, string Status)
{
    public string Barcode => ProductId;
    public bool IsInStock => Status == "In Stock";
    public bool IsLowStock => Status == "Low Stock";
    public bool IsOutOfStock => Status == "Out of Stock";
}

public sealed record ActivityItem(string Initials, string Title, string Description, string Time, string Accent);

public sealed record ChartPoint(string Label, double Value);

public sealed record CategorySlice(string Name, double Percentage, string Color);
