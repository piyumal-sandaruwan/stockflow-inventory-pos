namespace InventoryManager.Infrastructure.Entities;

public sealed class Payment
{
    public long Id { get; set; }
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public required string Method { get; set; }
    public decimal Amount { get; set; }
    public decimal AmountTendered { get; set; }
    public decimal ChangeGiven { get; set; }
    public string Status { get; set; } = "Completed";
    public DateTime PaidAtUtc { get; set; } = DateTime.UtcNow;
    public long SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
}
