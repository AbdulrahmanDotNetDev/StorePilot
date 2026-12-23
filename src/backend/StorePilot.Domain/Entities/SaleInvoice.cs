using StorePilot.Domain.Enums;

namespace StorePilot.Domain.Entities;

public sealed class SaleInvoice
{
    public int Id { get; set; }

    // Null while the invoice is a draft.
    public string? InvoiceNumber { get; set; }

    public DateTime InvoiceDate { get; set; }

    public int? CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public SaleType SaleType { get; set; }

    public SaleInvoiceStatus Status { get; set; }
        = SaleInvoiceStatus.Draft;

    public decimal TotalAmount { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? PostedAtUtc { get; set; }

    public ICollection<SaleInvoiceItem> Items { get; set; }
        = new List<SaleInvoiceItem>();

    public ICollection<SaleReturn> Returns { get; set; }
        = new List<SaleReturn>();

    public int? CustomerAccountEntryId { get; set; }
    public CustomerAccountEntry? AccountEntry { get; set; }
}
