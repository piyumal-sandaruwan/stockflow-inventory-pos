namespace InventoryManager.Infrastructure.Entities;

public sealed class PrintJob
{
    public long Id { get; set; }
    public Guid TransactionId { get; set; } = Guid.NewGuid();
    public required string JobType { get; set; }
    public string Status { get; set; } = "Queued";
    public string? PrinterName { get; set; }
    public string? PayloadJson { get; set; }
    public int Copies { get; set; } = 1;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }
    public string? ErrorMessage { get; set; }
}
