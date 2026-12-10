namespace InventoryManager.Infrastructure.Entities;

public sealed class OutboxEvent
{
    public long Id { get; set; }
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public required string IdempotencyKey { get; set; }
    public required string AggregateType { get; set; }
    public required string AggregateId { get; set; }
    public required string EventType { get; set; }
    public required string PayloadJson { get; set; }
    public DateTime OccurredAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; set; }
    public int AttemptCount { get; set; }
    public string? LastError { get; set; }
}
