# StorePilot V2 - Database Design

This document describes the intended database structure.

It is an implementation guide, not a requirement to create all future tables in one migration.

Add tables when their feature is implemented.
Use EF Core migrations to evolve the schema.

## 1. Existing reference and people tables

### Units
- Id
- Name

Seeded and read-only.

### Groups
- Id
- Name

Seeded and read-only.

### People
- Id
- Name
- Phone?
- Address?
- CreatedAt
- Notes?

Shared identity and contact information.

### Customers
- PersonId
- IsActive
- CreatedAt

A customer role linked to a Person.

Do not introduce supplier functionality in the current scope.

## 2. Products

### Products

- Id
- Name
- SalePrice
- UnitId
- GroupId
- IsActive
- CreatedAt
- Notes?

There are no inventory quantity fields or product codes.

Do not add:
- CurrentQuantity
- MinQuantity
- ProductCode
- WarehouseId
- Stock movement fields
- PurchasePrice

Products referenced by posted documents must remain available for historical display.

New documents must not accept inactive products.

## 3. Sales invoices

### SaleInvoices

Suggested fields:

- Id
- InvoiceNumber
- InvoiceDate
- CustomerId?
- SaleType
- Status
- TotalAmount
- Notes?
- CreatedAt
- PostedAt?

SaleType:
- Immediate
- Credit

Status:
- Draft
- Posted

Rules:
- Credit requires CustomerId.
- Immediate may have a null CustomerId.
- Draft has no financial effect.
- Posted is immutable.
- InvoiceNumber must be unique according to the chosen numbering policy.

A Draft represents a quotation. No separate quotation table is required.

### SaleInvoiceItems

Suggested fields:

- Id
- SaleInvoiceId
- ProductId
- ProductNameSnapshot
- UnitNameSnapshot
- Quantity
- UnitPrice
- LineTotal

The item stores historical values so that later product edits do not change the original invoice.

Quantity must support fractional values when the selected unit requires them.

Validate:
- Quantity > 0.
- UnitPrice >= 0.
- LineTotal is calculated consistently.
- The product is active when the invoice is posted.

Do not store inventory quantities or stock effects.

## 4. Customer account

### CustomerAccountEntries

Suggested fields:

- Id
- CustomerId
- EntryDate
- EntryType
- DebitAmount
- CreditAmount
- Description
- SaleInvoiceId?
- CustomerReceiptId?
- SaleReturnId?

EntryType:
- OpeningBalance
- CreditSale
- Receipt
- ReturnDebtApplied

Each entry must follow its source rules:

- OpeningBalance: no document source; one opening entry per customer.
- CreditSale: references its posted sale invoice.
- Receipt: references its customer receipt.
- ReturnDebtApplied: references its sale return.

Do not use SourceType + SourceId as the only relationship when it removes foreign-key integrity.

Meaning:
- Debit increases what the customer owes.
- Credit reduces what the customer owes.

Balance:

Balance = SUM(DebitAmount) - SUM(CreditAmount)

Only opening balances, credit sales, customer receipts, and the debt-applied part of returns affect this ledger.

Immediate sales do not create customer account entries.

Do not expose direct CRUD endpoints for ledger entries.

### Opening balance

The opening balance represents debt that existed before StorePilot began recording the customer's transactions.

Rules:
- One opening balance entry per customer.
- It is a debit entry.
- It does not reference an old sale invoice.
- It must be greater than zero.
- It can include an effective date and optional notes.
- It cannot be duplicated or silently edited after creation.
- It participates in the normal customer balance calculation.

Do not recreate historical invoices merely to represent existing debt.

### CustomerReceipts

Suggested fields:

- Id
- CustomerId
- ReceiptDate
- Amount
- PaymentMethodId?
- Notes?
- CreatedAt

A receipt:
- Belongs to a customer account.
- Is not linked to a specific sale invoice.
- May be partial.
- Must not exceed the customer's current debt.
- Creates one customer account credit entry.

Payment method may be recorded for receipt history if the application provides the required lookup data. This does not introduce cash drawer management.

## 5. Sales returns

### SaleReturns

Suggested fields:

- Id
- SaleInvoiceId
- ReturnDate
- Reason?
- TotalAmount
- DebtAppliedAmount
- RefundAmount
- RefundPaymentMethodId?
- CreatedAt

One return document references one original posted sale invoice.

Do not add a separate CustomerId if it can be derived from the original invoice.

### SaleReturnItems

Suggested fields:

- Id
- SaleReturnId
- SaleInvoiceItemId
- Quantity
- UnitPriceSnapshot
- LineTotal

Each return item references an exact original invoice item.

The total returned quantity for an invoice item must never exceed its original sold quantity after previous returns.

Return value is calculated using the original invoice item price, not the current product price.

For registered customers:
- Apply the return amount against the customer's current debt first.
- Record the applied amount as a customer account credit.
- Refund any remaining amount immediately.
- Do not create a customer credit balance.

For anonymous sales:
- Verify the original invoice.
- Refund the return amount.
- Do not create a customer or customer ledger entry.

No stock movement is created.

## 6. Payment methods

Reuse existing read-only PaymentMethods data if it is implemented and contains the methods actually used by the shop.

Do not introduce:
- CashTransactions
- Cash drawer balances
- Cash reconciliation
- Supplier payment workflows

A payment method stored on a sale, receipt, or refund is historical information only in this scope.

## 7. Money representation

Use the existing application's money representation consistently.

- Use C# decimal for financial values.
- Keep SQLite storage compatible with the existing EF Core SQLite decimal mapping.
- Do not use SQLite REAL/FLOAT for financial values.
- Use a consistent two-decimal currency precision.
- Define and apply one rounding policy.
- Calculate authoritative invoice totals and financial effects in the backend.
- Do not trust client-calculated totals as the final persisted values.

Do not introduce a new integer-piastre conversion layer unless a demonstrated requirement justifies changing the current representation.

## 8. Constraints and integrity

- Use restrictive foreign keys for historical references.
- Add indexes for customer, invoice, and date queries.
- Add unique indexes for invoice numbers.
- Add check constraints for positive quantities and valid amounts where supported.
- A posted invoice cannot be edited or deleted.
- A return cannot reference a draft invoice.
- A return item must belong to the invoice referenced by its return.
- Prevent cumulative returned quantity from exceeding the sold quantity.
- Prevent a customer receipt from exceeding current debt.
- Prevent customer account balance from becoming negative.
- Prevent more than one opening balance entry for a customer.
- Do not store customer debt as an independently editable field.

All operations that affect documents and customer account entries must run in one database transaction.
