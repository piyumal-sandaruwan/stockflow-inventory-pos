namespace InventoryManager.Infrastructure.Entities;

public sealed class ProductBarcode
{
    public long Id { get; set; }
    public required string Code { get; set; }
    public string Format { get; set; } = "Code128";
    public bool IsPrimary { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public long ProductId { get; set; }
    public Product Product { get; set; } = null!;
}
