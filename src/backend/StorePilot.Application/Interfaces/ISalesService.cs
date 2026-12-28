using StorePilot.Application.Common;
using StorePilot.Application.Dtos.Sales;
using StorePilot.Domain.Enums;

namespace StorePilot.Application.Interfaces;

public interface ISalesService
{
    Task<PagedResult<SaleInvoiceListItemDto>> GetAllAsync(
        string? search,
        SaleInvoiceStatus? status,
        SaleType? saleType,
        int? customerId,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<SaleInvoiceDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<SaleInvoiceDto> CreateDraftAsync(
        CreateSaleInvoiceDto dto,
        CancellationToken cancellationToken = default);

    Task<SaleInvoiceDto> UpdateDraftAsync(
        int id,
        UpdateSaleInvoiceDto dto,
        CancellationToken cancellationToken = default);

    Task DeleteDraftAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<SaleInvoiceDto> PostAsync(
        int id,
        CancellationToken cancellationToken = default);
}
