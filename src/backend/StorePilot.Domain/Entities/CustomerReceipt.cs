namespace StorePilot.Domain.Entities;

public sealed class CustomerReceipt
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public DateTime ReceiptDateUtc { get; set; }

    public decimal Amount { get; set; }

    public string? Notes { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public int CustomerAccountEntryId { get; set; }
    public CustomerAccountEntry AccountEntry { get; set; } = null!;
}
