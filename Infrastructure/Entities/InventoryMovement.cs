namespace InventoryManager.Infrastructure.Entities;

public sealed class InventoryMovement
{
    public long Id { get; set; }
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public required string MovementType { get; set; }
    public int QuantityDelta { get; set; }
    public int QuantityAfter { get; set; }
    public decimal? UnitCost { get; set; }
    public required string SourceType { get; set; }
    public string? SourceId { get; set; }
    public string? Notes { get; set; }
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;

    public long ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public long? UserId { get; set; }
    public User? User { get; set; }
}
