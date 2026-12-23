namespace StorePilot.Domain.Entities;

public sealed class SaleReturnItem
{
    public int Id { get; set; }

    public int SaleReturnId { get; set; }
    public SaleReturn SaleReturn { get; set; } = null!;

    public int SaleInvoiceItemId { get; set; }
    public SaleInvoiceItem SaleInvoiceItem { get; set; } = null!;

    public decimal Quantity { get; set; }

    public decimal UnitPriceSnapshot { get; set; }

    public decimal LineTotal { get; set; }
}
