using System.Text.Json;
using InventoryManager.Infrastructure.Data;
using InventoryManager.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Infrastructure.Inventory;

/// <summary>Applies a local stock adjustment and its audit/outbox records in one SQLite transaction.</summary>
public sealed class InventoryMovementService(StockFlowDbContext db)
{
    public async Task<int> ApplyAsync(long productId, int quantityDelta, string movementType,
        string sourceType, string? sourceId = null, string? notes = null,
        Guid? transactionId = null, CancellationToken cancellationToken = default)
    {
        if (quantityDelta == 0) throw new ArgumentOutOfRangeException(nameof(quantityDelta), "A stock movement must change quantity.");
        var txId = transactionId ?? Guid.NewGuid();
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var affected = await db.Database.ExecuteSqlAsync(
            $"UPDATE Products SET StockOnHand = StockOnHand + {quantityDelta}, UpdatedAtUtc = {DateTime.UtcNow} WHERE Id = {productId} AND StockOnHand + {quantityDelta} >= 0",
            cancellationToken);
        if (affected != 1)
        {
            var exists = await db.Products.AnyAsync(x => x.Id == productId, cancellationToken);
            throw new InvalidOperationException(exists ? "The stock change would make inventory negative." : "The product does not exist.");
        }

        var stock = await db.Products.Where(x => x.Id == productId).Select(x => x.StockOnHand).SingleAsync(cancellationToken);
        db.InventoryMovements.Add(new InventoryMovement
        {
            TransactionId = txId, ProductId = productId, QuantityDelta = quantityDelta,
            QuantityAfter = stock, MovementType = movementType, SourceType = sourceType,
            SourceId = sourceId, Notes = notes
        });
        db.OutboxEvents.Add(new OutboxEvent
        {
            TransactionId = txId, IdempotencyKey = $"inventory:{txId:N}",
            AggregateType = "Product", AggregateId = productId.ToString(), EventType = "InventoryMoved",
            PayloadJson = JsonSerializer.Serialize(new { ProductId = productId, QuantityDelta = quantityDelta, QuantityAfter = stock, TransactionId = txId })
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return stock;
    }
}
