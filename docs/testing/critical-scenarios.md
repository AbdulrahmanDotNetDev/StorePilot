# StorePilot V2 - Critical Test Scenarios

Implement tests alongside each feature.

Use unit tests for calculations and business rules.
Use SQLite integration tests for persistence, constraints, and transaction behavior.
Use API integration tests for endpoint validation and HTTP response behavior.

## 1. Reference data and people

- [ ] Units and Groups can be read.
- [ ] Lookup data does not expose create/update/delete operations.
- [ ] Duplicate lookup values are rejected.
- [ ] A Person can have a Customer role.
- [ ] Customer activation/deactivation works.
- [ ] Historical customer transactions remain accessible after deactivation.

## 2. Products

- [ ] Product requires a valid UnitId.
- [ ] Product requires a valid GroupId.
- [ ] Product creation and update follow existing validation rules.
- [ ] Product code and inventory quantity fields are not required or exposed.
- [ ] Historical invoice item snapshots remain unchanged after product edits.

## 3. Sales invoices

### Draft

- [ ] A Draft invoice can be created.
- [ ] A Draft invoice can be edited.
- [ ] A Draft invoice can be deleted.
- [ ] A Draft invoice does not affect customer debt.
- [ ] A Draft invoice cannot be returned.
- [ ] A Draft invoice can be posted only once.

### Immediate sales

- [ ] Anonymous Immediate sale can be posted.
- [ ] Registered-customer Immediate sale can be posted.
- [ ] Immediate sale must be fully paid.
- [ ] Partial payment during posting is rejected.
- [ ] Immediate sale does not create customer ledger entries.
- [ ] Immediate sale does not increase customer debt.
- [ ] Posted invoice preserves original item snapshots.

### Credit sales

- [ ] Credit sale requires a registered customer.
- [ ] Anonymous Credit sale is rejected.
- [ ] Credit sale is fully unpaid at posting.
- [ ] Partial payment during posting is rejected.
- [ ] Posting creates the correct customer debit entry.
- [ ] Posting does not create duplicate debt entries.
- [ ] Later receipts do not change the original SaleType.

### Posted document integrity

- [ ] Posted invoice cannot be edited.
- [ ] Posted invoice cannot be deleted.
- [ ] Repeated posting does not duplicate financial effects.
- [ ] Invalid invoice items prevent posting.
- [ ] A failed posting leaves no partial invoice or ledger effects.

## 4. Customer accounts and opening balances

### Opening balances

- [ ] An opening balance can be recorded for a registered customer.
- [ ] Opening balance amount must be positive.
- [ ] A customer cannot have more than one opening balance entry.
- [ ] Opening balance increases the customer's debt.
- [ ] Opening balance does not create a sales invoice.
- [ ] Opening balance does not increase sales totals.
- [ ] Opening balance can be settled through normal receipts.
- [ ] Opening balance date and note are persisted correctly.
- [ ] Failed opening balance creation leaves no partial account entry.

Example:
- [ ] Opening balance 5,000 and receipt 1,500 result in debt 3,500.

### Receipts

- [ ] Customer balance is calculated from account entries.
- [ ] Credit sale increases customer debt.
- [ ] Receipt reduces customer debt.
- [ ] Partial receipt is accepted.
- [ ] Full receipt is accepted.
- [ ] Receipt above current debt is rejected.
- [ ] Receipt when debt is zero is rejected.
- [ ] Receipt is not linked to a specific invoice.
- [ ] No FIFO or invoice-level allocation is performed.
- [ ] Receipt creates exactly one customer ledger credit entry.
- [ ] Failed receipt creation leaves no partial ledger changes.
- [ ] Customer balance never becomes negative.

Example:
- [ ] Debt 1,000 and receipt 400 result in debt 600.

## 5. Sales returns

### Source validation

- [ ] Return requires an original Posted invoice.
- [ ] Draft invoice cannot be returned.
- [ ] Return item must belong to the referenced invoice.
- [ ] Return quantity must be positive.
- [ ] Return quantity cannot exceed the remaining returnable quantity.
- [ ] Previous returns are included in cumulative quantity validation.
- [ ] Return value uses the original invoice item price.
- [ ] Current product price does not affect return value.
- [ ] One return references one original invoice in the first version.
- [ ] Repeated return posting does not duplicate effects.

### Registered customer returns

- [ ] Return reduces existing customer debt first.
- [ ] Return does not create a negative customer balance.
- [ ] Excess return amount is refunded immediately.
- [ ] No excess amount is carried as customer credit.
- [ ] Debt 100 / return 30 results in debt 70 and refund 0.
- [ ] Debt 10 / return 30 results in debt 0 and refund 20.
- [ ] Debt 0 / return 30 results in debt 0 and refund 30.
- [ ] Return creates a ledger credit only for the debt-applied amount.

### Anonymous returns

- [ ] Anonymous return requires the original invoice.
- [ ] Anonymous return does not create a customer.
- [ ] Anonymous return does not create customer ledger entries.
- [ ] Anonymous return refunds the correct amount.

### Transaction integrity

- [ ] Return document and items are saved atomically.
- [ ] Customer ledger effects and refund details are saved atomically.
- [ ] Failure during return processing rolls back all related changes.
- [ ] Concurrent returns cannot exceed the original sold quantity.

## 6. Money and persistence

- [ ] Financial values are not stored using SQLite REAL/FLOAT.
- [ ] Money conversion between API and database is consistent.
- [ ] Rounding behavior is consistent.
- [ ] Zero and negative amounts are validated correctly.
- [ ] Values with fractional currency units are handled according to the documented policy.
- [ ] Database migrations preserve existing product prices and data.

## 7. Scope verification

- [ ] No inventory quantity or stock movement is created by sales.
- [ ] No purchase or supplier workflow is required for sales.
- [ ] No cash drawer or general cash transaction is created.
- [ ] No invoice-level payment allocation is performed.
- [ ] No customer credit balance is created.

Add tests for each new endpoint when it is implemented. Do not duplicate service tests unless the API test verifies endpoint-specific behavior such as HTTP status, request validation, serialization, or routing.
