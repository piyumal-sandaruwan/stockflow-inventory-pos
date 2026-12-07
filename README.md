# StockFlow — Smart Inventory & POS

StockFlow is an Avalonia desktop prototype for inventory and point-of-sale workflows. The current Phase 02 build focuses on a persistent MVVM shell, responsive dashboard and local mock interactions. No service, database, or external communication is active.

## Current technology
- C# on the existing .NET 11 target
- Avalonia UI 12.2.1 and Avalonia XAML
- MVVM with CommunityToolkit.Mvvm
- Avalonia Fluent2 theme and Inter font
- In-memory sample data only

## Implemented in Phase 02
- Persistent shell with grouped, selectable navigation, collapsible sidebar, fixed profile, global search field, notification placeholder and mock scanner status.
- Dashboard with six KPI concepts, weekly stock and monthly sales visuals, proportional category distribution, product list and recent activity.
- Products catalogue preview and validated Add Product form with SKU/barcode preview and label settings.
- Barcode management preview with size choices and mock print/PDF actions.
- POS prototype with local cart, quantity changes, discount, totals, cash change and demo checkout feedback. It never persists a sale or changes stock.
- Mobile scanner pairing preview, device/scan history, and module placeholder pages.

## Placeholder functionality
Navigation areas such as categories, suppliers, purchases, sales history, returns, reports, analytics, users, settings and backup are visual placeholders. Code 128 barcodes are generated locally for the current preview. Print/PDF, scanner pairing, global search, and notifications remain placeholders and do not contact devices, write files, or call services. Product form Save only validates and returns to Products; it does not add persisted data. POS actions affect only the temporary in-memory cart.

## Requirements
- Windows or another supported Avalonia desktop platform
- .NET SDK 11.0.100 (as inspected during implementation)
- No database, Docker, API, or internet connection is required to run the prototype

## Build and run
```powershell
dotnet restore
dotnet build
dotnet run
```

## Development roadmap
See [ROADMAP.md](ROADMAP.md) for the planned phases. Database and API work must wait for explicit phase approval.

