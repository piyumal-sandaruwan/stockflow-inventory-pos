# Repository guidance

Phase: Requirements and system design. Do not implement application code or begin a later phase until the user approves the design.

- Target local Windows desktop operation with SQL Server Express and offline use.
- Separate UI, application services, domain rules, persistence, and tests.
- Never hardcode credentials or overwrite an existing database.
- Use decimal for money and transactions for sales/stock updates.
- Preserve data and inspect before destructive operations.
- Report only verified build, test, and database results.
- Update docs/PROGRESS.md at each approved phase boundary.
