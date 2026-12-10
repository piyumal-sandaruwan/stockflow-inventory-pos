namespace InventoryManager.Infrastructure.Entities;

public sealed class Purchase
{
    public long Id { get; set; }
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public required string PurchaseNumber { get; set; }
    public DateTime PurchasedAtUtc { get; set; } = DateTime.UtcNow;
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = "Draft";
    public string? Notes { get; set; }

    public long SupplierId { get; set; }
    public Supplier Supplier { get; set; } = null!;
    public ICollection<PurchaseItem> Items { get; set; } = new List<PurchaseItem>();
}

public sealed class PurchaseItem
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public string ProductNameSnapshot { get; set; } = string.Empty;
    public decimal UnitCost { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
    public long PurchaseId { get; set; }
    public Purchase Purchase { get; set; } = null!;
}
