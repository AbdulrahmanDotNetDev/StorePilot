namespace StorePilot.Application.Dtos.Sales;

using StorePilot.Domain.Enums;

public sealed record UpdateSaleInvoiceDto(
    DateTime InvoiceDate,
    int? CustomerId,
    SaleType SaleType,
    string? Notes,
    IReadOnlyList<SaleInvoiceItemInputDto> Items);
