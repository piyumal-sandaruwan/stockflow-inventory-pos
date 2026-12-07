# Implementation roadmap

## Phase 1 — Requirements and system design (current)
Inspect repo/environment and define requirements, architecture, schema, screens, workflows, security, roadmap and acceptance criteria. Prepare docs and wait for approval.

## Phase 2 — Solution initialization (approval required)
Resolve .NET 10 Windows prerequisites. Replace Avalonia starter with approved WinForms five-project solution; configure references, DI, external settings and Git if desired. Build and launch shell; report and wait.

## Phase 3 — Database development (approval required)
Confirm SQL Express instance/access. Implement entities, EF configuration/migrations. Create only a new reviewed database; seed safe demo records; verify connectivity and CRUD with isolated test DB. Report and wait.

## Phase 4 — Business logic (approval required)
Implement authentication, catalog, customers, inventory, sales/payments and reports. Add validation, transactions, error handling and unit tests. Report and wait.

## Phase 5 — UI (approval required)
Implement login, navigation/dashboard, catalog/categories, customers, inventory, POS and reports. Connect to services; use async operations, keyboard-friendly workflows and role-aware UI. Report and wait.

## Phase 6 — Testing/security
Unit and isolated DB integration tests, manual UI/validation/authorization/transaction/stock/error checks, dependency review. Never test against production DB.

## Phase 7 — Local deployment
Prepare release packaging, runtime strategy, SQL Express prerequisites, initialization/configuration and backup/restore/install guide. Verify clean setup if available.

## Phase 8 — Final review
Map behavior to criteria and report verified build/test/security/deployment results and known limits.

Update progress and stop for handoff after each phase.
