namespace InventoryManager.Infrastructure.Entities;

public sealed class SyncLog
{
    public long Id { get; set; }
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public string Provider { get; set; } = "MongoDB Atlas";
    public required string Operation { get; set; }
    public required string EntityType { get; set; }
    public string? EntityId { get; set; }
    public string Status { get; set; } = "Pending";
    public int AttemptCount { get; set; }
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }
    public string? ErrorMessage { get; set; }
}
