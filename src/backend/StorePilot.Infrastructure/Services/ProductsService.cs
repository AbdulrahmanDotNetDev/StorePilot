using FluentValidation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StorePilot.Application.Common;
using StorePilot.Application.Common.Normalizers;
using StorePilot.Application.Dtos.Products;
using StorePilot.Application.Exceptions;
using StorePilot.Application.Interfaces;
using StorePilot.Domain.Entities;
using StorePilot.Infrastructure.Data;

namespace StorePilot.Infrastructure.Services;

public sealed class ProductsService(
    StorePilotDbContext dbContext,
    ILogger<ProductsService> logger,
    IValidator<CreateProductDto> createProductValidator,
    IValidator<UpdateProductDto> updateProductValidator)
    : IProductsService
{
    public async Task<PagedResult<ProductListItemDto>> GetAllAsync(
        string? search,
        int? groupId,
        bool? isActive,
        int pageNumber = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        ValidatePagination(pageNumber, pageSize);

        if (groupId is <= 0)
            throw new BusinessRuleException("Invalid product group ID.");

        var query = dbContext.Products
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var nameTerm = DataNormalizer.NormalizeName(search);

            if (nameTerm.Length > 0)
                query = query.Where(product =>
                    product.Name.StartsWith(nameTerm));
        }

        if (groupId.HasValue)
            query = query.Where(product =>
                product.GroupId == groupId.Value);

        if (isActive.HasValue)
            query = query.Where(product =>
                product.IsActive == isActive.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var skip = (long)(pageNumber - 1) * pageSize;

        if (skip >= totalCount)
        {
            return new PagedResult<ProductListItemDto>(
                [],
                pageNumber,
                pageSize,
                totalCount);
        }

        var items = await query
            .OrderByDescending(product => product.Id)
            .Skip((int)skip)
            .Take(pageSize)
            .Select(product => new ProductListItemDto(
                product.Id,
                product.Name,
                product.SalePrice,
                product.CurrentQuantity,
                product.UnitId,
                product.Unit.Name,
                product.GroupId,
                product.Group.Name,
                product.IsActive))
            .ToListAsync(cancellationToken);

        return new PagedResult<ProductListItemDto>(
            items,
            pageNumber,
            pageSize,
            totalCount);
    }

    public async Task<ProductDto> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductQuery(tracking: false)
            .SingleOrDefaultAsync(
                item => item.Id == id,
                cancellationToken);

        if (product is null)
            throw new NotFoundException(nameof(Product), id);

        return ToDto(product);
    }

    public async Task<ProductDto> CreateAsync(
        CreateProductDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        await createProductValidator.ValidateAndThrowAsync(
            dto,
            cancellationToken);

        await EnsureUnitExistsAsync(dto.UnitId, cancellationToken);
        await EnsureGroupExistsAsync(dto.GroupId, cancellationToken);

        var product = new Product
        {
            Name = DataNormalizer.NormalizeName(dto.Name),
            Code = ProductDataNormalizer.NormalizeCode(dto.Code),
            SalePrice = dto.SalePrice,
            PurchasePrice = dto.PurchasePrice,
            MinQuantity = dto.MinQuantity,
            UnitId = dto.UnitId,
            GroupId = dto.GroupId,
            Notes = DataNormalizer.NormalizeOptionalText(dto.Notes),
            IsActive = true
        };

        dbContext.Products.Add(product);

        await SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Created product with ID {ProductId}.",
            product.Id);

        return await GetByIdAsync(product.Id, cancellationToken);
    }

    public async Task<ProductDto> UpdateAsync(
        int id,
        UpdateProductDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var product = await dbContext.Products
            .SingleOrDefaultAsync(
                item => item.Id == id,
                cancellationToken);

        if (product is null)
            throw new NotFoundException(nameof(Product), id);

        await updateProductValidator.ValidateAndThrowAsync(
            dto,
            cancellationToken);

        await EnsureGroupExistsAsync(dto.GroupId, cancellationToken);

        product.Name = DataNormalizer.NormalizeName(dto.Name);
        product.Code = ProductDataNormalizer.NormalizeCode(dto.Code);
        product.SalePrice = dto.SalePrice;
        product.PurchasePrice = dto.PurchasePrice;
        product.MinQuantity = dto.MinQuantity;
        product.GroupId = dto.GroupId;
        product.Notes = DataNormalizer.NormalizeOptionalText(dto.Notes);

        // UnitId and CurrentQuantity are intentionally immutable here.
        await SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Updated product with ID {ProductId}.",
            product.Id);

        return await GetByIdAsync(product.Id, cancellationToken);
    }

    public async Task<ProductDto> SetStatusAsync(
        int id,
        SetProductStatusDto dto,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dto);

        var product = await dbContext.Products
            .SingleOrDefaultAsync(
                item => item.Id == id,
                cancellationToken);

        if (product is null)
            throw new NotFoundException(nameof(Product), id);

        product.IsActive = dto.IsActive;

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Changed product {ProductId} status to {IsActive}.",
            product.Id,
            product.IsActive);

        return await GetByIdAsync(product.Id, cancellationToken);
    }

    private IQueryable<Product> GetProductQuery(bool tracking)
    {
        var query = dbContext.Products
            .Include(product => product.Unit)
            .Include(product => product.Group);

        return tracking ? query : query.AsNoTracking();
    }

    private async Task EnsureUnitExistsAsync(
        int unitId,
        CancellationToken cancellationToken)
    {
        if (!await dbContext.Units.AnyAsync(
            unit => unit.Id == unitId,
            cancellationToken))
        {
            throw new BusinessRuleException(
                "The selected unit does not exist.");
        }
    }

    private async Task EnsureGroupExistsAsync(
        int groupId,
        CancellationToken cancellationToken)
    {
        if (!await dbContext.ProductGroups.AnyAsync(
            group => group.Id == groupId,
            cancellationToken))
        {
            throw new BusinessRuleException(
                "The selected product group does not exist.");
        }
    }

    private async Task SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (TryGetProductUniqueConstraintConflict(
                exception,
                out var conflictMessage))
        {
            throw new ConflictException(conflictMessage);
        }
    }

    private static bool TryGetProductUniqueConstraintConflict(
        DbUpdateException exception,
        out string message)
    {
        message = string.Empty;

        var sqliteException = FindSqliteException(exception);

        if (sqliteException is null ||
            sqliteException.SqliteErrorCode != 19 ||
            sqliteException.SqliteExtendedErrorCode != 2067)
        {
            return false;
        }

        if (sqliteException.Message.Contains(
            "Products.Name",
            StringComparison.OrdinalIgnoreCase))
        {
            message = "A product with this name already exists.";
            return true;
        }

        if (sqliteException.Message.Contains(
            "Products.Code",
            StringComparison.OrdinalIgnoreCase))
        {
            message = "A product with this code already exists.";
            return true;
        }

        return false;
    }

    private static SqliteException? FindSqliteException(
        Exception exception)
    {
        for (var current = exception;
             current is not null;
             current = current.InnerException!)
        {
            if (current is SqliteException sqliteException)
                return sqliteException;
        }

        return null;
    }

    private static void ValidatePagination(
        int pageNumber,
        int pageSize)
    {
        if (pageNumber < 1)
            throw new BusinessRuleException(
                "Page number must be greater than zero.");

        if (pageSize is < 1 or > 200)
            throw new BusinessRuleException(
                "Page size must be between 1 and 200.");
    }

    private static ProductDto ToDto(Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.Code,
            product.SalePrice,
            product.PurchasePrice,
            product.MinQuantity,
            product.CurrentQuantity,
            product.UnitId,
            product.Unit.Name,
            product.GroupId,
            product.Group.Name,
            product.CreatedAt,
            product.IsActive,
            product.Notes);
    }
}
