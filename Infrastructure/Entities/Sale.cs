namespace InventoryManager.Infrastructure.Entities;

public sealed class Sale
{
    public long Id { get; set; }
    public required string InvoiceNumber { get; set; }
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public DateTime SoldAtUtc { get; set; } = DateTime.UtcNow;
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "Completed";
    public long? UserId { get; set; }
    public User? User { get; set; }
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    public ICollection<Return> Returns { get; set; } = new List<Return>();
}

public sealed class SaleItem
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string ProductNameSnapshot { get; set; } = string.Empty;
    public string SkuSnapshot { get; set; } = string.Empty;
    public string? BarcodeSnapshot { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal UnitCostSnapshot { get; set; }
    public int Quantity { get; set; }
    public decimal Discount { get; set; }
    public decimal LineTotal { get; set; }
    public long SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
}
