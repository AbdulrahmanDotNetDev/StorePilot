namespace StorePilot.Application.Dtos.Sales;

public sealed record SaleInvoiceItemInputDto(
    int ProductId,
    decimal Quantity,
    decimal UnitPrice);
