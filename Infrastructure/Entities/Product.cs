namespace InventoryManager.Infrastructure.Entities;

public sealed class Product
{
    public long Id { get; set; }
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public string? Brand { get; set; }
    public string? Description { get; set; }
    public string? Variant { get; set; }
    public string UnitOfMeasure { get; set; } = "Piece";
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal Discount { get; set; }
    public int StockOnHand { get; set; }
    public int ReorderLevel { get; set; }
    public string? StorageLocation { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
    public byte[] RowVersion { get; set; } = [];

    public long CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public ICollection<ProductBarcode> Barcodes { get; set; } = new List<ProductBarcode>();
    public ICollection<InventoryMovement> InventoryMovements { get; set; } = new List<InventoryMovement>();
}
