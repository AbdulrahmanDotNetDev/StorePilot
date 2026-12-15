using StorePilot.Application.Common;
using StorePilot.Application.Dtos.Products;

namespace StorePilot.Application.Interfaces;

public interface IProductsService
{
    Task<PagedResult<ProductListItemDto>> GetAllAsync(
        string? search,
        int? groupId,
        bool? isActive,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<ProductDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ProductDto> CreateAsync(
        CreateProductDto dto,
        CancellationToken cancellationToken = default);

    Task<ProductDto> UpdateAsync(
        int id,
        UpdateProductDto dto,
        CancellationToken cancellationToken = default);

    Task<ProductDto> SetStatusAsync(
        int id,
        SetProductStatusDto dto,
        CancellationToken cancellationToken = default);
}
