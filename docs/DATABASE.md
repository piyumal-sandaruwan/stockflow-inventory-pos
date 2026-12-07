# Database design

## ER diagram
~~~mermaid
erDiagram
  Roles ||--o{ Users : assigns
  Categories ||--o{ Products : groups
  Users ||--o{ Sales : processes
  Customers o|--o{ Sales : places
  Sales ||--|{ SaleItems : contains
  Products ||--o{ SaleItems : referenced_by
  Sales ||--|{ Payments : paid_by
  Products ||--o{ InventoryTransactions : moves
  Users ||--o{ InventoryTransactions : records
  Roles { int RoleId PK; nvarchar Name UK }
  Users { int UserId PK; int RoleId FK; nvarchar Username UK; nvarchar PasswordHash; bit IsActive }
  Categories { int CategoryId PK; nvarchar Name UK; bit IsActive }
  Products { int ProductId PK; int CategoryId FK; nvarchar Sku UK; nvarchar Name; decimal PurchasePrice; decimal SellingPrice; int QuantityOnHand; int ReorderLevel; rowversion Version }
  Customers { int CustomerId PK; nvarchar Name; nvarchar Phone; nvarchar Email }
  Sales { bigint SaleId PK; uniqueidentifier OperationId UK; int UserId FK; int CustomerId FK; datetime2 SoldAt; decimal Subtotal; decimal DiscountAmount; decimal Total }
  SaleItems { bigint SaleItemId PK; bigint SaleId FK; int ProductId FK; nvarchar ProductNameSnapshot; decimal UnitPrice; int Quantity; decimal LineTotal }
  Payments { bigint PaymentId PK; bigint SaleId FK; decimal AmountTendered; decimal AmountApplied; decimal ChangeGiven; datetime2 PaidAt }
  InventoryTransactions { bigint InventoryTransactionId PK; int ProductId FK; int UserId FK; bigint SaleId FK; datetime2 OccurredAt; int QuantityDelta; nvarchar Reason; int QuantityAfter }
~~~

## Tables and rules
- **Roles:** identity PK, unique normalized name; seed Admin and Cashier.
- **Users:** identity PK, unique normalized username, role FK, password hash, active flag and timestamps. Never store plaintext/reversible passwords.
- **Categories:** identity PK, unique normalized name, active flag.
- **Products:** identity PK, category FK, optional SKU/barcode with filtered unique index, name, purchase/selling prices decimal(19,4), quantity and reorder level int, active flag, rowversion. Check prices, stock and threshold >= 0.
- **Customers:** identity PK, name, optional phone/email and normalized search values. Unique phone only if business policy confirms it.
- **Sales:** bigint PK, unique operation GUID, user FK, optional customer FK, timestamp policy to finalize (UTC storage recommended), subtotal/discount/total decimal(19,4). Add status only if void/refund workflows are approved.
- **SaleItems:** bigint PK, sale/product FKs, immutable name/SKU and unit price snapshots, positive integer quantity, line total. Retain historical references; restrict deletes.
- **Payments:** bigint PK, sale FK, tendered/applied/change decimal(19,4), timestamp. Initial scope: one cash payment per sale.
- **InventoryTransactions:** bigint PK, product/user FKs, optional sale FK, timestamp, signed quantity delta, reason/type, reference and quantity after. Corrections append compensating entries.
- Index foreign keys and common queries: Products(CategoryId, IsActive), Products(Name), Sales(SoldAt), Sales(CustomerId, SoldAt), SaleItems(ProductId, SaleId), InventoryTransactions(ProductId, OccurredAt).
- Unique username, role, category, operation ID and non-null SKU. Restrict deletes of historical records; use deactivation for referenced records.
- Use SQL Server decimal, not floating point. Confirm currency precision and rounding. Check nonnegative prices/stock/threshold and positive sale quantity.
- Complete sale in one transaction: validate active products/stock; save sale and snapshots; conditionally decrement stock; write movement and payment; commit. Unique operation ID and rollback prevent duplicates/partial sales.
- Adjust stock atomically, reject negative resulting stock, append movement. Use EF migrations. Never migrate an existing DB without reviewing target and backup.
