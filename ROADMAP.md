# StockFlow Roadmap

This roadmap describes intended work; later phases are proposals and are not implemented by this Phase 02 change.

## Phase 01 — Product requirements and design
Documented initial retail scope, layered design, and relational data model. The product direction was subsequently updated to the Avalonia desktop + ASP.NET Core API + MySQL direction described here.

## Phase 02 — Dashboard and application foundation (current)
Correct dashboard layout, establish reusable styles and a persistent MVVM navigation shell, add mock module pages, prepare product/barcode/POS/mobile scanner prototypes, and document boundaries. All data remains in memory.

## Phase 03 — Domain and service contracts (approval required)
Confirm product, pricing, tax, currency, variant/barcode identity, quantity units, inventory, returns, discounts, concurrency, and user-role rules. Define application service interfaces and validation. No infrastructure starts until the user approves this phase.

## Phase 04 — Backend and persistence (approval required)
Introduce ASP.NET Core Web API, EF Core and a compatible MySQL provider. Use Docker Compose and a persistent named volume where approved. Keep the database private to the backend; desktop and future mobile clients communicate through the API. Add migrations, health checks, safe configuration and backup/restore.

## Phase 05 — Inventory and purchasing (approval required)
Implement products, categories, suppliers, purchase receiving, inventory ledger and atomic stock adjustment. Add tests for quantity integrity and history.

## Phase 06 — Barcode labels and scanner workflows (approval required)
Extend Code 128 generation from the current preview into persisted product identifiers, safe reprints and label/PDF layouts. Define pairing, authentication and local network security before smartphone-to-desktop scanning; implement SignalR/API communication only after the design is approved.

## Phase 07 — POS and sales (approval required)
Implement checkout, price snapshots, payments, receipts and reports. Deduct inventory only in the successful sale transaction. Add integration tests proving failed sales do not alter stock.

## Phase 08 — Mobile scanner client (approval required)
Build a .NET MAUI companion only after desktop/API pairing contracts are stable. Camera permission, device pairing, authorization and disconnection behavior require explicit handling.

## Phase 09 — Security, verification and deployment (approval required)
Test UI, service contracts, API, database, concurrency, backup/restore, role access, packaging and recovery. Review dependencies and prepare local deployment documentation.

## Current implementation boundary
The current Phase 02 app has no backend, database, barcode persistence, printing, PDF export, mobile client, SignalR connection, durable sales, authentication or inventory deduction. Code 128 is generated in memory for product previews only.

