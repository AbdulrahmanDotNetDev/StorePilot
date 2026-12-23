namespace StorePilot.Domain.Entities;

public sealed class SaleInvoiceItem
{
    public int Id { get; set; }

    public int SaleInvoiceId { get; set; }
    public SaleInvoice SaleInvoice { get; set; } = null!;

    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;

    public string ProductNameSnapshot { get; set; } = null!;

    public string UnitNameSnapshot { get; set; } = null!;

    // Supports fractional quantities, e.g. 1.250 meters.
    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }
}
