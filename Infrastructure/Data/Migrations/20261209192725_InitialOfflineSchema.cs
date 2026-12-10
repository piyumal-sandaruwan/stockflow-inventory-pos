using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryManager.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261209192725_InitialOfflineSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categories",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false, collation: "NOCASE"),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Devices",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                DeviceKey = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                DeviceType = table.Column<string>(type: "TEXT", nullable: false),
                CredentialHash = table.Column<string>(type: "TEXT", nullable: true),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                LastSeenAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Devices", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "OutboxEvents",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TransactionId = table.Column<Guid>(type: "TEXT", nullable: false),
                IdempotencyKey = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                AggregateType = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                AggregateId = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                EventType = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                PayloadJson = table.Column<string>(type: "TEXT", nullable: false),
                OccurredAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                ProcessedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                AttemptCount = table.Column<int>(type: "INTEGER", nullable: false),
                LastError = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OutboxEvents", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "PrintJobs",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TransactionId = table.Column<Guid>(type: "TEXT", nullable: false),
                JobType = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                PrinterName = table.Column<string>(type: "TEXT", nullable: true),
                PayloadJson = table.Column<string>(type: "TEXT", nullable: true),
                Copies = table.Column<int>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                CompletedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                ErrorMessage = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PrintJobs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Suppliers",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 180, nullable: false),
                ContactName = table.Column<string>(type: "TEXT", nullable: true),
                Phone = table.Column<string>(type: "TEXT", nullable: true),
                Email = table.Column<string>(type: "TEXT", nullable: true),
                Address = table.Column<string>(type: "TEXT", nullable: true),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Suppliers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SyncLogs",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TransactionId = table.Column<Guid>(type: "TEXT", nullable: false),
                Provider = table.Column<string>(type: "TEXT", nullable: false),
                Operation = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                EntityType = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                EntityId = table.Column<string>(type: "TEXT", nullable: true),
                Status = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                AttemptCount = table.Column<int>(type: "INTEGER", nullable: false),
                StartedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                CompletedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                ErrorMessage = table.Column<string>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SyncLogs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Username = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false, collation: "NOCASE"),
                DisplayName = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                PasswordHash = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false),
                Role = table.Column<string>(type: "TEXT", nullable: false),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Products",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Sku = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false, collation: "NOCASE"),
                Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                Brand = table.Column<string>(type: "TEXT", nullable: true),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                Variant = table.Column<string>(type: "TEXT", nullable: true),
                UnitOfMeasure = table.Column<string>(type: "TEXT", nullable: false),
                PurchasePrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                SellingPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Discount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                StockOnHand = table.Column<int>(type: "INTEGER", nullable: false),
                ReorderLevel = table.Column<int>(type: "INTEGER", nullable: false),
                StorageLocation = table.Column<string>(type: "TEXT", nullable: true),
                IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                RowVersion = table.Column<byte[]>(type: "BLOB", nullable: false),
                CategoryId = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Products", x => x.Id);
                table.CheckConstraint("CK_Products_PurchasePrice_NonNegative", "PurchasePrice >= 0");
                table.CheckConstraint("CK_Products_SellingPrice_NonNegative", "SellingPrice >= 0");
                table.CheckConstraint("CK_Products_StockOnHand_NonNegative", "StockOnHand >= 0");
                table.ForeignKey(
                    name: "FK_Products_Categories_CategoryId",
                    column: x => x.CategoryId,
                    principalTable: "Categories",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Purchases",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TransactionId = table.Column<Guid>(type: "TEXT", nullable: false),
                PurchaseNumber = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                PurchasedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                Subtotal = table.Column<decimal>(type: "TEXT", nullable: false),
                Discount = table.Column<decimal>(type: "TEXT", nullable: false),
                Total = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                Notes = table.Column<string>(type: "TEXT", nullable: true),
                SupplierId = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Purchases", x => x.Id);
                table.ForeignKey(
                    name: "FK_Purchases_Suppliers_SupplierId",
                    column: x => x.SupplierId,
                    principalTable: "Suppliers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Sales",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                InvoiceNumber = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                TransactionId = table.Column<Guid>(type: "TEXT", nullable: false),
                SoldAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                Subtotal = table.Column<decimal>(type: "TEXT", nullable: false),
                Discount = table.Column<decimal>(type: "TEXT", nullable: false),
                Tax = table.Column<decimal>(type: "TEXT", nullable: false),
                Total = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                UserId = table.Column<long>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Sales", x => x.Id);
                table.ForeignKey(
                    name: "FK_Sales_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "InventoryMovements",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TransactionId = table.Column<Guid>(type: "TEXT", nullable: false),
                MovementType = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                QuantityDelta = table.Column<int>(type: "INTEGER", nullable: false),
                QuantityAfter = table.Column<int>(type: "INTEGER", nullable: false),
                UnitCost = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: true),
                SourceType = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                SourceId = table.Column<string>(type: "TEXT", nullable: true),
                Notes = table.Column<string>(type: "TEXT", nullable: true),
                OccurredAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                ProductId = table.Column<long>(type: "INTEGER", nullable: false),
                UserId = table.Column<long>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InventoryMovements", x => x.Id);
                table.ForeignKey(
                    name: "FK_InventoryMovements_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_InventoryMovements_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "ProductBarcodes",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Code = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false, collation: "NOCASE"),
                Format = table.Column<string>(type: "TEXT", nullable: false),
                IsPrimary = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                ProductId = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductBarcodes", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProductBarcodes_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseItems",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProductId = table.Column<long>(type: "INTEGER", nullable: false),
                ProductNameSnapshot = table.Column<string>(type: "TEXT", nullable: false),
                UnitCost = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                LineTotal = table.Column<decimal>(type: "TEXT", nullable: false),
                PurchaseId = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseItems", x => x.Id);
                table.CheckConstraint("CK_PurchaseItems_Quantity_Positive", "Quantity > 0");
                table.CheckConstraint("CK_PurchaseItems_UnitCost_NonNegative", "UnitCost >= 0");
                table.ForeignKey(
                    name: "FK_PurchaseItems_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_PurchaseItems_Purchases_PurchaseId",
                    column: x => x.PurchaseId,
                    principalTable: "Purchases",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Payments",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                TransactionId = table.Column<Guid>(type: "TEXT", nullable: false),
                Method = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                Amount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                AmountTendered = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                ChangeGiven = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                PaidAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                SaleId = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Payments", x => x.Id);
                table.CheckConstraint("CK_Payments_Amount_NonNegative", "Amount >= 0");
                table.ForeignKey(
                    name: "FK_Payments_Sales_SaleId",
                    column: x => x.SaleId,
                    principalTable: "Sales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Returns",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ReturnNumber = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                TransactionId = table.Column<Guid>(type: "TEXT", nullable: false),
                ReturnedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                TotalRefund = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false),
                Reason = table.Column<string>(type: "TEXT", nullable: true),
                SaleId = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Returns", x => x.Id);
                table.ForeignKey(
                    name: "FK_Returns_Sales_SaleId",
                    column: x => x.SaleId,
                    principalTable: "Sales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SaleItems",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProductId = table.Column<long>(type: "INTEGER", nullable: false),
                ProductNameSnapshot = table.Column<string>(type: "TEXT", nullable: false),
                SkuSnapshot = table.Column<string>(type: "TEXT", nullable: false),
                BarcodeSnapshot = table.Column<string>(type: "TEXT", nullable: true),
                UnitPrice = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                UnitCostSnapshot = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                Discount = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                LineTotal = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                SaleId = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SaleItems", x => x.Id);
                table.CheckConstraint("CK_SaleItems_Quantity_Positive", "Quantity > 0");
                table.CheckConstraint("CK_SaleItems_UnitPrice_NonNegative", "UnitPrice >= 0");
                table.ForeignKey(
                    name: "FK_SaleItems_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SaleItems_Sales_SaleId",
                    column: x => x.SaleId,
                    principalTable: "Sales",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ReturnItems",
            columns: table => new
            {
                Id = table.Column<long>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                ProductId = table.Column<long>(type: "INTEGER", nullable: false),
                Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                UnitRefund = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                LineRefund = table.Column<decimal>(type: "TEXT", precision: 18, scale: 2, nullable: false),
                ReturnId = table.Column<long>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ReturnItems", x => x.Id);
                table.CheckConstraint("CK_ReturnItems_Quantity_Positive", "Quantity > 0");
                table.ForeignKey(
                    name: "FK_ReturnItems_Products_ProductId",
                    column: x => x.ProductId,
                    principalTable: "Products",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_ReturnItems_Returns_ReturnId",
                    column: x => x.ReturnId,
                    principalTable: "Returns",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Categories_Name",
            table: "Categories",
            column: "Name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Devices_DeviceKey",
            table: "Devices",
            column: "DeviceKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InventoryMovements_ProductId_OccurredAtUtc",
            table: "InventoryMovements",
            columns: new[] { "ProductId", "OccurredAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_InventoryMovements_TransactionId",
            table: "InventoryMovements",
            column: "TransactionId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_InventoryMovements_UserId",
            table: "InventoryMovements",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_OutboxEvents_IdempotencyKey",
            table: "OutboxEvents",
            column: "IdempotencyKey",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_OutboxEvents_ProcessedAtUtc_CreatedAtUtc",
            table: "OutboxEvents",
            columns: new[] { "ProcessedAtUtc", "CreatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_OutboxEvents_TransactionId",
            table: "OutboxEvents",
            column: "TransactionId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Payments_SaleId",
            table: "Payments",
            column: "SaleId");

        migrationBuilder.CreateIndex(
            name: "IX_PrintJobs_CreatedAtUtc",
            table: "PrintJobs",
            column: "CreatedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_PrintJobs_TransactionId",
            table: "PrintJobs",
            column: "TransactionId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProductBarcodes_Code",
            table: "ProductBarcodes",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProductBarcodes_ProductId",
            table: "ProductBarcodes",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_Products_CategoryId",
            table: "Products",
            column: "CategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Products_Sku",
            table: "Products",
            column: "Sku",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseItems_ProductId",
            table: "PurchaseItems",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseItems_PurchaseId",
            table: "PurchaseItems",
            column: "PurchaseId");

        migrationBuilder.CreateIndex(
            name: "IX_Purchases_PurchaseNumber",
            table: "Purchases",
            column: "PurchaseNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Purchases_SupplierId",
            table: "Purchases",
            column: "SupplierId");

        migrationBuilder.CreateIndex(
            name: "IX_Purchases_TransactionId",
            table: "Purchases",
            column: "TransactionId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ReturnItems_ProductId",
            table: "ReturnItems",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_ReturnItems_ReturnId",
            table: "ReturnItems",
            column: "ReturnId");

        migrationBuilder.CreateIndex(
            name: "IX_Returns_ReturnNumber",
            table: "Returns",
            column: "ReturnNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Returns_SaleId",
            table: "Returns",
            column: "SaleId");

        migrationBuilder.CreateIndex(
            name: "IX_Returns_TransactionId",
            table: "Returns",
            column: "TransactionId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SaleItems_ProductId",
            table: "SaleItems",
            column: "ProductId");

        migrationBuilder.CreateIndex(
            name: "IX_SaleItems_SaleId",
            table: "SaleItems",
            column: "SaleId");

        migrationBuilder.CreateIndex(
            name: "IX_Sales_InvoiceNumber",
            table: "Sales",
            column: "InvoiceNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Sales_TransactionId",
            table: "Sales",
            column: "TransactionId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Sales_UserId",
            table: "Sales",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_Suppliers_Name",
            table: "Suppliers",
            column: "Name");

        migrationBuilder.CreateIndex(
            name: "IX_SyncLogs_StartedAtUtc",
            table: "SyncLogs",
            column: "StartedAtUtc");

        migrationBuilder.CreateIndex(
            name: "IX_Users_Username",
            table: "Users",
            column: "Username",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Devices");

        migrationBuilder.DropTable(
            name: "InventoryMovements");

        migrationBuilder.DropTable(
            name: "OutboxEvents");

        migrationBuilder.DropTable(
            name: "Payments");

        migrationBuilder.DropTable(
            name: "PrintJobs");

        migrationBuilder.DropTable(
            name: "ProductBarcodes");

        migrationBuilder.DropTable(
            name: "PurchaseItems");

        migrationBuilder.DropTable(
            name: "ReturnItems");

        migrationBuilder.DropTable(
            name: "SaleItems");

        migrationBuilder.DropTable(
            name: "SyncLogs");

        migrationBuilder.DropTable(
            name: "Purchases");

        migrationBuilder.DropTable(
            name: "Returns");

        migrationBuilder.DropTable(
            name: "Products");

        migrationBuilder.DropTable(
            name: "Suppliers");

        migrationBuilder.DropTable(
            name: "Sales");

        migrationBuilder.DropTable(
            name: "Categories");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
