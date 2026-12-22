# StorePilot V2 - Business Rules

## 1. People and customers

- People stores shared identity and contact information.
- A Person may have a Customer role.
- Customer records are not deleted when they have historical transactions.
- Customer activation/deactivation controls whether the customer can be selected for new operations.
- Existing historical invoices and returns remain accessible.
- Do not introduce supplier workflows in the current scope.

## 2. Products

- Every product requires a valid Unit and Group.
- Product names and prices follow the existing product validation rules.
- Product code is not used.
- Inventory quantities are not tracked.
- Inactive products cannot be added to newly posted invoices.
- Historical invoice items preserve their original product and unit descriptions.
- Invoice item quantities support fractional values when required by the product unit.

## 3. Sales invoices

### 3.1 Draft

- A Draft invoice acts as a quotation.
- It has no effect on customer debt.
- It has no effect on receipts or refunds.
- It can be edited.
- It can be deleted.
- It cannot be used as the source of a return.

### 3.2 Posted

- Posting makes the invoice final.
- A posted invoice cannot be silently edited or deleted.
- A posted invoice cannot be posted again.
- Its items and financial values remain unchanged.
- Corrections must use a controlled business operation.

### 3.3 Immediate sale

- An Immediate sale must be fully paid when posted.
- Partial payment during posting is not supported.
- It may belong to a registered customer or an anonymous buyer.
- It does not increase customer debt.
- It does not create customer account ledger entries.
- Its sale history remains available through the invoice.

### 3.4 Credit sale

- A Credit sale requires a registered customer.
- It is fully unpaid when posted.
- Partial payment during posting is not supported.
- Posting creates a customer debit entry for the invoice total.
- The invoice remains a Credit sale even after later receipts reduce the customer's debt.

## 4. Customer account

Customer balance:

Balance = Total Debit - Total Credit

- Debit increases the amount owed by the customer.
- Credit reduces the amount owed by the customer.
- An opening balance creates a debit.
- A posted credit sale creates a debit.
- A later customer receipt creates a credit.
- A return creates a credit only for the amount applied against existing debt.
- Immediate sales do not create customer account entries.
- Anonymous sales do not create customer account entries.

### 4.1 Opening balances

An opening balance represents a customer's debt that existed before StorePilot began recording transactions.

- It is entered once for each customer.
- It is a debit entry in the customer account.
- It does not require creating historical invoices.
- It does not require recreating the original sales or their items.
- It may include an effective date and optional notes.
- It must be greater than zero.
- It cannot be duplicated.
- It cannot be silently edited or deleted after creation.
- It participates in the customer's current debt calculation.
- Later receipts and qualifying returns reduce it through the normal account rules.

Example:

- Opening balance: 5,000
- Later receipt: 1,500
- Remaining debt: 3,500

The opening balance is not a sale and must not appear in sales totals or invoice history.

### 4.2 Receipts

- A receipt belongs to a customer, not to a specific invoice.
- Partial receipts are allowed.
- A receipt may settle part or all of the current debt.
- A receipt cannot exceed the customer's current debt.
- A receipt cannot create a negative customer balance.
- Do not allocate receipts to invoices.
- Do not use FIFO.
- Do not change the original sale type when a receipt is recorded.

Example:

- Customer debt: 1,000
- Receipt: 400
- Remaining debt: 600

## 5. Sales returns

- A return must reference an original Posted sale invoice.
- Every return item must reference an item on that invoice.
- The first version supports one original invoice per return.
- A return cannot include items from unrelated invoices.
- A return cannot exceed the remaining returnable quantity.
- Previous returns must be considered when validating a new return.
- Return values use the original invoice item price.
- Current product prices must not affect historical return calculations.
- A return cannot be posted more than once.
- Draft invoices cannot be returned.

### Registered customer

Apply the return amount against the customer's current debt first.

If the return is greater than the current debt, refund the excess immediately.

Examples:

- Debt 100, return 30: debt becomes 70; refund 0.
- Debt 10, return 30: debt becomes 0; refund 20.
- Debt 0, return 30: debt remains 0; refund 30.

The return must never create a customer credit balance.

An opening balance is part of the current debt, so a return from an eligible original invoice can reduce that debt under the same rule.

### Anonymous customer

- The original invoice must be available.
- The return must reference an item on that invoice.
- Refund the return amount.
- Do not create a customer record.
- Do not create customer ledger entries.

## 6. Refunds

- Any return amount not applied against customer debt is refunded immediately.
- Store the actual refund amount on the return.
- Store the refund method if the existing payment method lookup supports it.
- Do not keep an excess amount as a customer balance.
- Do not create a general cash management system as part of the refund workflow.

## 7. Document and data integrity

- Posted documents are immutable.
- Draft documents may be edited or deleted.
- Prevent duplicate posting.
- Prevent duplicate return processing.
- Preserve original invoice item values.
- Use restrictive foreign keys for historical references.
- Do not expose direct CRUD for customer ledger entries.
- Do not store customer debt as an editable total.
- Financial values must not use SQLite REAL/FLOAT.
- Use C# decimal and the existing SQLite-compatible storage representation.
- Use one consistent currency precision and rounding policy.
- Validate business rules in the application and enforce database constraints where appropriate.
- Every operation that changes a document and its financial effects must be atomic.

## 8. Explicitly excluded rules

The current version does not support:

- Inventory tracking or negative stock validation.
- Purchases and supplier accounts.
- Supplier payments or supplier refunds.
- Cash drawer management.
- Partial payment when posting a sale invoice.
- Invoice-level receipt allocation.
- FIFO.
- Customer credit balances.
- Returns without an original invoice.
- Multi-currency or full accounting.
