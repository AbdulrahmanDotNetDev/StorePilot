namespace StorePilot.Application.Dtos.Sales;

public sealed record SaleInvoiceItemDto(
    int Id,
    int ProductId,
    string ProductName,
    string UnitName,
    decimal Quantity,
    decimal UnitPrice,
    decimal LineTotal);
