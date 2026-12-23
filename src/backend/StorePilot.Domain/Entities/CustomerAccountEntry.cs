using StorePilot.Domain.Enums;

namespace StorePilot.Domain.Entities;

public sealed class CustomerAccountEntry
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public DateTime EntryDateUtc { get; set; }

    public CustomerAccountEntryType EntryType { get; set; }

    public decimal DebitAmount { get; set; }

    public decimal CreditAmount { get; set; }

    public string? Description { get; set; }

    public SaleInvoice? SaleInvoice { get; set; }

    public CustomerReceipt? CustomerReceipt { get; set; }

    public SaleReturn? SaleReturn { get; set; }
}
