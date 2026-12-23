namespace StorePilot.Domain.Entities;

public sealed class SaleReturn
{
    public int Id { get; set; }

    public int SaleInvoiceId { get; set; }
    public SaleInvoice SaleInvoice { get; set; } = null!;

    public DateTime ReturnDateUtc { get; set; }

    public string? Reason { get; set; }

    public decimal TotalAmount { get; set; }

    public decimal DebtAppliedAmount { get; set; }

    public decimal RefundAmount { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public ICollection<SaleReturnItem> Items { get; set; }
        = new List<SaleReturnItem>();

    public int CustomerAccountEntryId { get; set; }
    public CustomerAccountEntry AccountEntry { get; set; } = null!;
}
