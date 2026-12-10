namespace InventoryManager.Infrastructure.Entities;

public sealed class Return
{
    public long Id { get; set; }
    public required string ReturnNumber { get; set; }
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public DateTime ReturnedAtUtc { get; set; } = DateTime.UtcNow;
    public decimal TotalRefund { get; set; }
    public string Status { get; set; } = "Completed";
    public string? Reason { get; set; }
    public long SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    public ICollection<ReturnItem> Items { get; set; } = new List<ReturnItem>();
}

public sealed class ReturnItem
{
    public long Id { get; set; }
    public long ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitRefund { get; set; }
    public decimal LineRefund { get; set; }
    public long ReturnId { get; set; }
    public Return Return { get; set; } = null!;
}
