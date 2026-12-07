# Architecture

## Projects
- **RetailPOS.UI** — WinForms forms, navigation, user input/output, validation feedback and receipt printing.
- **RetailPOS.Application** — use cases, DTOs, validation, authorization, interfaces, transaction orchestration and reports/CSV.
- **RetailPOS.Domain** — entities, enums and business invariants, independent of UI and EF.
- **RetailPOS.Infrastructure** — EF Core SQL Server context/configuration, persistence adapters, migrations, password hashing adapter and backup integration.
- **RetailPOS.Tests** — xUnit unit tests and separately configured database integration tests.

Dependency direction: UI -> Application; Application -> Domain; Infrastructure implements application interfaces and references Domain; Tests reference relevant projects. UI startup is the composition root and registers services with Microsoft.Extensions.DependencyInjection.

## Runtime/data flow
UI calls an application use case asynchronously. It validates rules and calls infrastructure abstractions. Infrastructure uses EF Core and local SQL Server Express. Sale completion runs in one transaction with concurrency-safe stock updates. UI displays result, receipt or actionable recovery message.

## Deployment and resilience
Windows install with local SQL Express; Windows Authentication preferred. Keep configuration outside source and restrict local file permissions. Review target database and backup before migrations. Use rowversion or conditional stock updates. Keep I/O async and log useful diagnostics without credentials or unnecessary customer data.

## Framework transition
Existing starter is Avalonia targeting net11.0; requested stack is WinForms and .NET 10. Phase 2 should replace/retire the starter only after approval and target net10.0-windows. .NET 10 SDK and Windows Desktop targeting pack were not found, so install them before initialization. Check supported package versions at implementation time.
