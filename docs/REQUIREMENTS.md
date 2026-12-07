# Requirements

## Purpose
A local, offline-capable Windows POS for a small retail business, using local SQL Server Express. No cloud, hosting, containers, or external APIs.

## Functional requirements
- Accounts: Admin and Cashier, secure login/logout, salted password hashes, role checks. Cashier performs sales and customer lookup; Admin manages users, catalog, stock corrections, maintenance and reports. Confirm exact report permissions.
- Dashboard: today's completed sales, product count, low-stock count, customer count, recent transactions. “Today” uses the workstation's local date.
- Catalog/inventory: create, edit, view, search and deactivate products; manage categories, purchase/selling price, quantity and reorder threshold. Record receipts, sales and adjustments as timestamped movements with quantity delta, reason/reference and user. Prevent negative stock. Low stock means quantity <= threshold.
- Customers: register, edit, search and view purchase history; allow an optional walk-in customer.
- POS: search/select active products, edit/remove cart lines, calculate subtotal/discount/total using decimal and explicit rounding, accept cash, validate tender, calculate change. Save sale, item price/description snapshots, payment and movements atomically. Unique operation ID prevents duplicate submission. Update stock only on commit. Print/reprint receipt using local printer.
- Reports: daily/monthly sales, product sales, inventory quantity/valuation and low-stock; export CSV with safe quoting and invariant formats.
- Database management: Windows Authentication by default, connection check, backup and restore only after explicit confirmation showing target DB and file; no silent overwrite.

## Non-functional requirements
- Runs on Windows and offline after installation.
- Async database I/O; UI remains responsive.
- Validate at UI/application boundaries; database constraints enforce integrity.
- Use relational integrity and suitable indexes.
- Keep business logic out of WinForms event handlers.
- Actionable errors; no secrets or stack traces in normal UI.
- Usable at 1366x768 and 1920x1080, keyboard friendly.
- Document recoverable backup/restore.
- Confirm local tax/receipt rules; do not claim compliance without requirements.

## Assumptions/open questions
- Single store and workstation initially; multi-workstation sharing needs concurrency/network acceptance tests.
- Confirm currency, tax policy/rates, tax-inclusive pricing, discounts/limits, receipt fields and rounding before implementation.
- Integer stock initially; confirm whether fractional units are needed.
- SKU/barcode unique if supplied; barcode reader optional.
- No self-service password recovery; Admin reset workflow required.
- Initial payment is cash only; confirm split tender need.
