# StorePilot V2 - Product Scope

## 1. Goal

StorePilot V2 is a local management system for a single retail shop.

The application helps the shop manage:
- Products and reference data.
- People and customer information.
- Sales invoices and quotations.
- Customer debts and collections.
- Sales returns and refunds.
- Basic operational summaries.

## 2. Application boundaries

- Backend: ASP.NET Core Web API.
- Frontend: React and TypeScript.
- Database: SQLite stored locally on the shop computer.
- One shop and one local database.
- No cloud synchronization or multi-branch support.
- No user accounts, roles, or permission system in this version.
- No inventory quantities or warehouse management.
- No full accounting system or general ledger.

The application must remain simple and suitable for the shop's actual daily workflow.

## 3. Current implemented features

- System setup and shop information.
- Read-only Units and Groups.
- People and customer management.
- Product catalog management.
- Local application publishing and installation.

The implementation status must be verified against the actual code before marking any feature complete.

## 4. Planned business workflows

### 4.1 Sales invoices

- A sale is recorded using one SaleInvoice document.
- A Draft invoice acts as a quotation and has no financial effect.
- A Draft can be edited or deleted.
- A Posted invoice is final and cannot be edited or deleted.
- A posted invoice preserves product name, unit, quantity, and price snapshots.
- Sale type is either Immediate or Credit.
- Immediate sales are fully paid when posted.
- Credit sales are fully unpaid when posted.
- Partial payment during invoice posting is not supported.
- Credit sales require a registered customer.
- Immediate sales may be anonymous or associated with a registered customer.

### 4.2 Customer accounts

- Customer debt is calculated from account entries.
- A credit sale increases customer debt.
- A later receipt reduces customer debt.
- Receipts belong to the customer account, not to a specific invoice.
- Partial receipts are allowed.
- A receipt cannot exceed the customer's current debt.
- No FIFO or invoice-level payment allocation is implemented.
- Immediate sales do not create customer debt or customer ledger entries.

#### Opening balances

- Existing customer debts from before StorePilot are recorded as opening balances.
- Each customer can have only one opening balance entry.
- An opening balance is a debit account entry, not a sales invoice.
- It does not create historical invoices or sales records.
- Opening balances are included in the customer's current debt.
- They can be settled using normal customer receipts.
- An optional date and note may be recorded.

### 4.3 Sales returns

- A return must reference its original posted sale invoice.
- Each returned item must reference an item from that invoice.
- A return cannot exceed the remaining returnable quantity.
- Return values use the original invoice item price.
- The first version supports one original invoice per return document.
- A return may apply against the registered customer's current debt.
- Any amount exceeding the customer's debt is refunded immediately.
- No customer credit balance is carried forward.
- Anonymous returns are verified against the original invoice and refunded without creating a customer.

## 5. Data and calculation rules

- Monetary values use C# decimal in the backend.
- SQLite must not use REAL/FLOAT for financial values.
- API monetary values are JSON numbers and frontend values use TypeScript number.
- The backend is the authoritative source for all financial calculations.
- Monetary values are handled to two decimal places using one consistent rounding policy.
- Invoice item quantities use decimal to support fractional units.
- Quantity precision and validation must be consistent across the backend, database, and frontend.

## 6. Implementation order

1. Complete and verify the local pilot release.
2. Update and approve the business and database documentation.
3. Implement sales invoices and their items.
4. Implement customer account entries, including opening balances.
5. Implement independent customer receipts.
6. Implement sales returns and immediate refunds.
7. Implement customer account summaries and sales history.
8. Add only the dashboard metrics supported by implemented workflows.
9. Review backup, restore, and update behavior before wider client use.

Each feature should include backend validation, database constraints where appropriate, tests, and the necessary frontend workflow.

## 7. Out of scope

The following features are not part of the current V2 implementation:

- Inventory quantities and stock movement history.
- Warehouses and multiple branches.
- Purchase invoices and purchase returns.
- Supplier financial accounts and supplier payments.
- Cash drawer management and general cash transactions.
- Invoice-level customer payment allocation.
- FIFO debt settlement.
- Customer credit balances and carried-forward refunds.
- Full accounting, taxes, and multi-currency.
- Cloud synchronization and multi-user permissions.
- Automatic updates.
- Advanced analytics and reporting.
- Saved quotations as a separate document type.

These features may be reconsidered only when a real business requirement justifies them.

## 8. Integrity and delivery principles

- Posted financial documents must preserve their history.
- Corrections must use controlled business operations rather than silently editing posted records.
- Every operation that changes a document and its financial effects must be atomic.
- Use EF Core migrations for database schema changes.
- Do not use SQLite REAL/FLOAT for financial amounts.
- Do not introduce abstractions or tables before an implemented workflow needs them.
- Keep the UI limited to workflows that are actually implemented.
