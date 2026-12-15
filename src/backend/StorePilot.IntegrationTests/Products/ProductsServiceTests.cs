using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using StorePilot.Application.Dtos.Products;
using StorePilot.Application.Exceptions;
using StorePilot.Application.Validators.Products;
using StorePilot.Domain.Entities;
using StorePilot.Infrastructure.Data;
using StorePilot.Infrastructure.Services;

namespace StorePilot.IntegrationTests.Products;

public sealed class ProductsServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly StorePilotDbContext _dbContext;
    private readonly ProductsService _sut;

    private readonly Unit _unit;
    private readonly ProductGroup _group;

    public ProductsServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<StorePilotDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new StorePilotDbContext(options);
        _dbContext.Database.EnsureCreated();

        _unit = new Unit { Name = "قطعة" };
        _group = new ProductGroup { Name = "أدوات" };

        _dbContext.Units.Add(_unit);
        _dbContext.ProductGroups.Add(_group);
        _dbContext.SaveChanges();

        _sut = new ProductsService(
            _dbContext,
            NullLogger<ProductsService>.Instance,
            new CreateProductDtoValidator(),
            new UpdateProductDtoValidator());
    }

    [Fact]
    public async Task CreateAsync_WhenValid_NormalizesAndReturnsProduct()
    {
        var result = await _sut.CreateAsync(
            new CreateProductDto(
                "  مفتاح   إنجليزي ",
                "  KEY-01  ",
                100,
                70,
                5,
                _unit.Id,
                _group.Id,
                "  ملاحظات  "));

        Assert.True(result.Id > 0);
        Assert.Equal("مفتاح إنجليزي", result.Name);
        Assert.Equal("KEY-01", result.Code);
        Assert.Equal("ملاحظات", result.Notes);
        Assert.Equal(_unit.Id, result.UnitId);
        Assert.Equal(_group.Id, result.GroupId);
        Assert.Equal(0, result.CurrentQuantity);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task CreateAsync_WhenUnitDoesNotExist_ThrowsBusinessRuleException()
    {
        var dto = CreateDto(unitId: 999);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _sut.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_WhenGroupDoesNotExist_ThrowsBusinessRuleException()
    {
        var dto = CreateDto(groupId: 999);

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _sut.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_WhenNameAlreadyExists_ThrowsConflictException()
    {
        await _sut.CreateAsync(CreateDto(name: "مفتاح"));

        await Assert.ThrowsAsync<ConflictException>(
            () => _sut.CreateAsync(CreateDto(name: "مفتاح")));
    }

    [Fact]
    public async Task CreateAsync_WhenCodeAlreadyExists_ThrowsConflictException()
    {
        await _sut.CreateAsync(CreateDto(code: "KEY-01"));

        await Assert.ThrowsAsync<ConflictException>(
            () => _sut.CreateAsync(CreateDto(
                name: "منتج آخر",
                code: "KEY-01")));
    }

    [Fact]
    public async Task UpdateAsync_DoesNotChangeUnitOrCurrentQuantity()
    {
        var product = await CreateProductAsync();

        product.CurrentQuantity = 25;
        await _dbContext.SaveChangesAsync();

        var result = await _sut.UpdateAsync(
            product.Id,
            new UpdateProductDto(
                "اسم معدل",
                null,
                120,
                80,
                10,
                _group.Id,
                null));

        Assert.Equal("اسم معدل", result.Name);
        Assert.Equal(25, result.CurrentQuantity);
        Assert.Equal(_unit.Id, result.UnitId);
    }

    [Fact]
    public async Task UpdateAsync_WhenProductDoesNotExist_ThrowsNotFoundException()
    {
        var dto = new UpdateProductDto(
            "منتج",
            null,
            10,
            5,
            0,
            _group.Id,
            null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => _sut.UpdateAsync(999, dto));
    }

    [Fact]
    public async Task SetStatusAsync_ChangesProductStatus()
    {
        var product = await CreateProductAsync();

        var deactivated = await _sut.SetStatusAsync(
            product.Id,
            new SetProductStatusDto(false));

        Assert.False(deactivated.IsActive);

        var activated = await _sut.SetStatusAsync(
            product.Id,
            new SetProductStatusDto(true));

        Assert.True(activated.IsActive);
    }

    [Fact]
    public async Task GetAllAsync_SearchMatchesOnlyNamePrefix()
    {
        await CreateProductAsync("مفتاح إنجليزي");
        await CreateProductAsync("مفك");

        var prefixResult = await _sut.GetAllAsync(
            "مفتاح",
            null,
            null);

        var substringResult = await _sut.GetAllAsync(
            "إنجليزي",
            null,
            null);

        Assert.Single(prefixResult.Items);
        Assert.Equal("مفتاح إنجليزي", prefixResult.Items[0].Name);
        Assert.Empty(substringResult.Items);
    }

    [Fact]
    public async Task GetAllAsync_FiltersByGroupAndStatus()
    {
        var activeProduct = await CreateProductAsync("منتج نشط");

        var inactiveProduct = await CreateProductAsync("منتج غير نشط");
        await _sut.SetStatusAsync(
            inactiveProduct.Id,
            new SetProductStatusDto(false));

        var activeResult = await _sut.GetAllAsync(
            null,
            _group.Id,
            true);

        var inactiveResult = await _sut.GetAllAsync(
            null,
            _group.Id,
            false);

        Assert.Equal(activeProduct.Id, Assert.Single(activeResult.Items).Id);
        Assert.Equal(inactiveProduct.Id, Assert.Single(inactiveResult.Items).Id);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsCorrectPagination()
    {
        await CreateProductAsync("الأول");
        await CreateProductAsync("الثاني");
        await CreateProductAsync("الثالث");

        var firstPage = await _sut.GetAllAsync(
            null, null, null, pageNumber: 1, pageSize: 2);

        var secondPage = await _sut.GetAllAsync(
            null, null, null, pageNumber: 2, pageSize: 2);

        Assert.Equal(3, firstPage.TotalCount);
        Assert.Equal(2, firstPage.Items.Count);
        Assert.Single(secondPage.Items);
    }

    [Fact]
    public async Task GetAllAsync_WhenPaginationIsInvalid_ThrowsBusinessRuleException()
    {
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _sut.GetAllAsync(null, null, null, pageNumber: 0));

        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _sut.GetAllAsync(null, null, null, pageSize: 201));
    }

    private CreateProductDto CreateDto(
        string name = "منتج",
        string? code = null,
        int? unitId = null,
        int? groupId = null)
    {
        return new CreateProductDto(
            name,
            code,
            100,
            70,
            0,
            unitId ?? _unit.Id,
            groupId ?? _group.Id,
            null);
    }

    private async Task<Product> CreateProductAsync(string name = "منتج")
    {
        var result = await _sut.CreateAsync(CreateDto(name));
        return await _dbContext.Products
            .SingleAsync(product => product.Id == result.Id);
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
