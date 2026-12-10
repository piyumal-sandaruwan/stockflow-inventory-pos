using InventoryManager.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Infrastructure.Data;

public sealed class StockFlowDbContext(DbContextOptions<StockFlowDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductBarcode> ProductBarcodes => Set<ProductBarcode>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<Purchase> Purchases => Set<Purchase>();
    public DbSet<PurchaseItem> PurchaseItems => Set<PurchaseItem>();
    public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Return> Returns => Set<Return>();
    public DbSet<ReturnItem> ReturnItems => Set<ReturnItem>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<PrintJob> PrintJobs => Set<PrintJob>();
    public DbSet<OutboxEvent> OutboxEvents => Set<OutboxEvent>();
    public DbSet<SyncLog> SyncLogs => Set<SyncLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(120).UseCollation("NOCASE").IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(x => x.Sku).HasMaxLength(64).UseCollation("NOCASE").IsRequired();
            entity.HasIndex(x => x.Sku).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PurchasePrice).HasPrecision(18, 2);
            entity.Property(x => x.SellingPrice).HasPrecision(18, 2);
            entity.Property(x => x.Discount).HasPrecision(18, 2);
            entity.HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_Products_StockOnHand_NonNegative", "StockOnHand >= 0");
                table.HasCheckConstraint("CK_Products_PurchasePrice_NonNegative", "PurchasePrice >= 0");
                table.HasCheckConstraint("CK_Products_SellingPrice_NonNegative", "SellingPrice >= 0");
            });
        });

        modelBuilder.Entity<ProductBarcode>(entity =>
        {
            entity.Property(x => x.Code).HasMaxLength(128).UseCollation("NOCASE").IsRequired();
            entity.HasIndex(x => x.Code).IsUnique();
            entity.HasOne(x => x.Product)
                .WithMany(x => x.Barcodes)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(180).IsRequired();
            entity.HasIndex(x => x.Name);
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasIndex(x => x.TransactionId).IsUnique();
            entity.HasIndex(x => x.PurchaseNumber).IsUnique();
            entity.Property(x => x.PurchaseNumber).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Total).HasPrecision(18, 2);
            entity.HasOne(x => x.Supplier)
                .WithMany(x => x.Purchases)
                .HasForeignKey(x => x.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PurchaseItem>(entity =>
        {
            entity.Property(x => x.UnitCost).HasPrecision(18, 2);
            entity.HasOne(x => x.Purchase).WithMany(x => x.Items)
                .HasForeignKey(x => x.PurchaseId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Product).WithMany()
                .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_PurchaseItems_Quantity_Positive", "Quantity > 0");
                table.HasCheckConstraint("CK_PurchaseItems_UnitCost_NonNegative", "UnitCost >= 0");
            });
        });

        modelBuilder.Entity<InventoryMovement>(entity =>
        {
            entity.HasIndex(x => x.TransactionId).IsUnique();
            entity.HasIndex(x => new { x.ProductId, x.OccurredAtUtc });
            entity.Property(x => x.MovementType).HasMaxLength(40).IsRequired();
            entity.Property(x => x.SourceType).HasMaxLength(40).IsRequired();
            entity.Property(x => x.UnitCost).HasPrecision(18, 2);
            entity.HasOne(x => x.Product)
                .WithMany(x => x.InventoryMovements)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasIndex(x => x.TransactionId).IsUnique();
            entity.HasIndex(x => x.InvoiceNumber).IsUnique();
            entity.Property(x => x.InvoiceNumber).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Total).HasPrecision(18, 2);
        });

        modelBuilder.Entity<SaleItem>(entity =>
        {
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.Property(x => x.UnitCostSnapshot).HasPrecision(18, 2);
            entity.Property(x => x.Discount).HasPrecision(18, 2);
            entity.Property(x => x.LineTotal).HasPrecision(18, 2);
            entity.HasOne(x => x.Sale).WithMany(x => x.Items)
                .HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Product).WithMany()
                .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(table =>
            {
                table.HasCheckConstraint("CK_SaleItems_Quantity_Positive", "Quantity > 0");
                table.HasCheckConstraint("CK_SaleItems_UnitPrice_NonNegative", "UnitPrice >= 0");
            });
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.Property(x => x.Method).HasMaxLength(40).IsRequired();
            entity.Property(x => x.Amount).HasPrecision(18, 2);
            entity.Property(x => x.AmountTendered).HasPrecision(18, 2);
            entity.Property(x => x.ChangeGiven).HasPrecision(18, 2);
            entity.HasOne(x => x.Sale).WithMany(x => x.Payments)
                .HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(table => table.HasCheckConstraint("CK_Payments_Amount_NonNegative", "Amount >= 0"));
        });

        modelBuilder.Entity<Return>(entity =>
        {
            entity.HasIndex(x => x.TransactionId).IsUnique();
            entity.HasIndex(x => x.ReturnNumber).IsUnique();
            entity.Property(x => x.ReturnNumber).HasMaxLength(80).IsRequired();
            entity.Property(x => x.TotalRefund).HasPrecision(18, 2);
            entity.HasOne(x => x.Sale).WithMany(x => x.Returns)
                .HasForeignKey(x => x.SaleId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ReturnItem>(entity =>
        {
            entity.Property(x => x.UnitRefund).HasPrecision(18, 2);
            entity.Property(x => x.LineRefund).HasPrecision(18, 2);
            entity.HasOne(x => x.Return).WithMany(x => x.Items)
                .HasForeignKey(x => x.ReturnId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Product).WithMany()
                .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
            entity.ToTable(table => table.HasCheckConstraint("CK_ReturnItems_Quantity_Positive", "Quantity > 0"));
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(x => x.Username).HasMaxLength(80).UseCollation("NOCASE").IsRequired();
            entity.Property(x => x.DisplayName).HasMaxLength(160).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            entity.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.Property(x => x.DeviceKey).HasMaxLength(128).IsRequired();
            entity.HasIndex(x => x.DeviceKey).IsUnique();
        });

        modelBuilder.Entity<PrintJob>(entity =>
        {
            entity.HasIndex(x => x.CreatedAtUtc);
            entity.HasIndex(x => x.TransactionId).IsUnique();
            entity.Property(x => x.JobType).HasMaxLength(40).IsRequired();
        });

        modelBuilder.Entity<OutboxEvent>(entity =>
        {
            entity.HasIndex(x => x.TransactionId).IsUnique();
            entity.HasIndex(x => x.IdempotencyKey).IsUnique();
            entity.HasIndex(x => new { x.ProcessedAtUtc, x.CreatedAtUtc });
            entity.Property(x => x.IdempotencyKey).HasMaxLength(160).IsRequired();
            entity.Property(x => x.AggregateType).HasMaxLength(80).IsRequired();
            entity.Property(x => x.AggregateId).HasMaxLength(80).IsRequired();
            entity.Property(x => x.EventType).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<SyncLog>(entity =>
        {
            entity.HasIndex(x => x.StartedAtUtc);
            entity.Property(x => x.Operation).HasMaxLength(80).IsRequired();
            entity.Property(x => x.EntityType).HasMaxLength(80).IsRequired();
            entity.Property(x => x.Status).HasMaxLength(40).IsRequired();
        });
    }
}
