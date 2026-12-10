namespace InventoryManager.Infrastructure.Entities;

public sealed class Device
{
    public long Id { get; set; }
    public required string DeviceKey { get; set; }
    public required string Name { get; set; }
    public string DeviceType { get; set; } = "Scanner";
    public string? CredentialHash { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastSeenAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
