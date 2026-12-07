# Decisions

## Proposed, awaiting approval
1. Local-first WinForms with SQL Server Express.
2. Small layered architecture: UI, Application, Domain, Infrastructure, Tests.
3. EF Core SQL Server provider and migrations.
4. Windows Authentication by default.
5. Atomic sales and append-only inventory movements.
6. Soft deactivation for records referenced by history.
7. Cash-only payment initially; confirm split tenders.
8. Phase 1 is design only.

## Environment findings
- Existing project is Avalonia targeting net11.0, not the requested architecture.
- .NET SDK 11.0.100 is installed; runtimes .NET 8 and .NET 11 are present, including Windows Desktop runtimes 8.0.11 and 11.0.0.
- .NET 10 SDK/runtime was not listed.
- sqlcmd is installed. SQL service inspection failed because Service Control Manager access was denied; SQL Express state is unknown.
- Visual Studio (devenv) and SSMS executables were not found on PATH; this does not exclude other locations.
- Git CLI exists but this workspace is not a Git repository.
- Resolve prerequisites or agree on a supported alternative before Phase 2.
