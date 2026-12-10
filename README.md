# StockFlow – Smart Inventory & POS System

StockFlow is a modern, cross-platform inventory management and point-of-sale system designed to simplify retail business operations through barcode automation, smartphone-based scanning, inventory tracking, and sales management.

The system aims to eliminate manual stock deduction by integrating a desktop POS application with a mobile barcode scanner, allowing businesses to manage products, process sales, generate invoices, and monitor inventory efficiently.

## Key Features

- Modern cross-platform desktop dashboard
- Product and category management
- Supplier and purchase management
- Automated Code 128 barcode generation
- Customizable barcode label quantities and dimensions
- Printable barcode labels and PDF export
- Smartphone-based barcode scanning
- QR code-based device pairing
- Real-time communication using SignalR
- Point-of-sale and billing
- Automatic stock deduction after checkout
- Sales and inventory analytics
- Role-based access control
- Offline-first local SQLite storage with an EF Core migration
- Optional MongoDB Atlas configuration for a future synchronization phase

## Technology Stack

| Component | Technology |
|---|---|
| Language | C# |
| Platform | .NET |
| Desktop Frontend | Avalonia UI, XAML |
| Architecture | MVVM |
| Backend | ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Local Database | SQLite via Entity Framework Core |
| Cloud Database | MongoDB Atlas via MongoDB.Driver (not synchronized yet) |
| Mobile Application | .NET MAUI |
| Real-Time Communication | SignalR |
| Barcode Generation | ZXing.Net |
| Version Control | Git, GitHub |

## Project Objectives

- Reduce manual inventory management tasks.
- Eliminate the requirement for dedicated barcode scanning hardware.
- Automate stock updates and sales transactions.
- Provide an affordable inventory and POS solution for small and medium-sized businesses.
- Demonstrate modern full-stack .NET development, software architecture, mobile integration, and containerization.

## Development Status

This project is under active development. The Avalonia dashboard and local data infrastructure are present. Cloud synchronization, the API, POS workflows, and mobile scanner integration remain future phases.

## Local Data Infrastructure

The local database path is `%LOCALAPPDATA%\StockFlow\stockflow.db`. The initial schema is in `Infrastructure/Data/Migrations`; apply it with `dotnet ef database update` when ready to initialize a local database. The application does not contact Atlas or require internet access to start. For a later cloud phase, configure `MONGODB_URI` and `MONGODB_DATABASE`; synchronization is not implemented in this phase.
