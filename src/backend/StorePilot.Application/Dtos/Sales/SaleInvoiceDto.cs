namespace StorePilot.Application.Dtos.Sales;

using StorePilot.Domain.Enums;

public sealed record SaleInvoiceDto(
    int Id,
    string? InvoiceNumber,
    DateTime InvoiceDate,
    int? CustomerId,
    string? CustomerName,
    SaleType SaleType,
    SaleInvoiceStatus Status,
    decimal TotalAmount,
    string? Notes,
    DateTime CreatedAtUtc,
    DateTime? PostedAtUtc,
    IReadOnlyList<SaleInvoiceItemDto> Items);
