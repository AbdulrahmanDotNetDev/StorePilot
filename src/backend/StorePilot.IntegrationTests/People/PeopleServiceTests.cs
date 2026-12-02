using FluentValidation;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using StorePilot.Application.Dtos.People;
using StorePilot.Application.Enums;
using StorePilot.Application.Exceptions;
using StorePilot.Application.Validators.People;
using StorePilot.Infrastructure.Data;
using StorePilot.Infrastructure.Services;

namespace StorePilot.IntegrationTests.People;

public sealed class PeopleServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly StorePilotDbContext _dbContext;
    private readonly PeopleService _sut;

    public PeopleServiceTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<StorePilotDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new StorePilotDbContext(options);
        _dbContext.Database.EnsureCreated();

        _sut = new PeopleService(
            _dbContext,
            NullLogger<PeopleService>.Instance,
            new CreatePersonDtoValidator(),
            new UpdatePersonDtoValidator());
    }

    [Fact]
    public async Task CreateAsync_WhenValid_NormalizesAndReturnsPerson()
    {
        // Arrange
        var dto = new CreatePersonDto(
            "  أحمد   محمد  ",
            " 010-0000-0000 ",
            "  القاهرة  ",
            "  ملاحظات  ");

        // Act
        var result = await _sut.CreateAsync(dto);

        // Assert
        Assert.True(result.Id > 0);
        Assert.Equal("أحمد محمد", result.Name);
        Assert.Equal("01000000000", result.Phone);
        Assert.Equal("القاهرة", result.Address);
        Assert.Equal("ملاحظات", result.Notes);
        Assert.NotEqual(default, result.CreatedAtUtc);
        Assert.Null(result.Customer);
        Assert.Null(result.Supplier);
    }

    [Fact]
    public async Task CreateAsync_WhenNameAlreadyExists_ThrowsConflictException()
    {
        // Arrange
        await CreatePersonAsync("أحمد محمد");

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => CreatePersonAsync("أحمد محمد"));
    }

    [Fact]
    public async Task CreateAsync_WhenPhoneAlreadyExists_ThrowsConflictException()
    {
        // Arrange
        await CreatePersonAsync("أحمد محمد", "01000000000");

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => CreatePersonAsync("محمد أحمد", "01000000000"));
    }

    [Fact]
    public async Task CreateAsync_WhenNameIsMissing_ThrowsValidationException()
    {
        // Arrange
        var dto = new CreatePersonDto(
            "   ",
            null,
            null,
            null);

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _sut.CreateAsync(dto));
    }

    [Fact]
    public async Task CreateAsync_WhenNotesExceedLimit_ThrowsValidationException()
    {
        // Arrange
        var dto = new CreatePersonDto(
            "أحمد محمد",
            null,
            null,
            new string('A', 501));

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(
            () => _sut.CreateAsync(dto));
    }

    [Fact]
    public async Task UpdateAsync_WhenPersonDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        var dto = new UpdatePersonDto(
            "أحمد محمد",
            null,
            null,
            null);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdateAsync(999, dto));
    }

    [Fact]
    public async Task AddRoles_WhenPersonHasNoRoles_AddsBothRoles()
    {
        // Arrange
        var person = await CreatePersonAsync("أحمد محمد");

        // Act
        person = await _sut.SetRolesAsync(person.Id, new SetPersonRolesDto(true, true));

        // Assert

        Assert.True(person?.Customer?.IsActive);
        Assert.True(person?.Supplier?.IsActive);
    }

    [Fact]
    public async Task GetAllAsync_WhenFilteringAllByInactiveRole_ReturnsMatchingPeople()
    {
        // Arrange
        var activeCustomer = await CreatePersonAsync("عميل نشط");
        await _sut.SetRolesAsync(activeCustomer.Id, new SetPersonRolesDto(true, false));

        var inactiveSupplier = await CreatePersonAsync("مورد غير نشط");
        await _sut.SetRolesAsync(inactiveSupplier.Id, new SetPersonRolesDto(false, true));

        await _sut.SetRolesAsync(inactiveSupplier.Id, new SetPersonRolesDto(false, false));

        await CreatePersonAsync("شخص بلا أدوار");

        // Act
        var result = await _sut.GetAllAsync(
            null,
            PersonRoleFilter.All,
            false);

        // Assert
        var person = Assert.Single(result.Items);
        Assert.Equal(inactiveSupplier.Id, person.Id);
    }

    [Fact]
    public async Task GetAllAsync_WhenFilteringAllWithoutStatus_ReturnsPeopleWithOrWithoutRoles()
    {
        // Arrange
        var customer = await CreatePersonAsync("عميل");
        await _sut.SetRolesAsync(customer.Id, new SetPersonRolesDto(true, false));

        await CreatePersonAsync("شخص بلا أدوار");

        // Act
        var result = await _sut.GetAllAsync(
            null,
            PersonRoleFilter.All,
            null);

        // Assert
        Assert.Equal(2, result.TotalCount);
    }

    [Fact]
    public async Task GetAllAsync_WhenSearchingByPhone_ReturnsMatchingPerson()
    {
        // Arrange
        var person = await CreatePersonAsync(
            "أحمد محمد",
            "01000000000");

        // Act
        var result = await _sut.GetAllAsync(
            "010-0000",
            PersonRoleFilter.All,
            null);

        // Assert
        var match = Assert.Single(result.Items);
        Assert.Equal(person.Id, match.Id);
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(-1, 20)]
    [InlineData(1, 0)]
    [InlineData(1, -1)]
    [InlineData(1, 201)]
    public async Task GetAllAsync_WhenPaginationIsInvalid_ThrowsBusinessRuleException(
        int pageNumber,
        int pageSize)
    {
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _sut.GetAllAsync(
                null,
                PersonRoleFilter.All,
                null,
                pageNumber,
                pageSize));
    }

    [Fact]
    public async Task GetAllAsync_WhenPageIsBeyondLastPage_ReturnsEmptyItemsAndTotalCount()
    {
        await CreatePersonAsync("الشخص الأول");
        await CreatePersonAsync("الشخص الثاني");

        var result = await _sut.GetAllAsync(
            null,
            PersonRoleFilter.All,
            null,
            pageNumber: 50,
            pageSize: 1);

        Assert.Empty(result.Items);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(50, result.PageNumber);
        Assert.Equal(1, result.PageSize);
    }

    [Fact]
    public async Task GetAllAsync_WhenPageSizeIsValid_ReturnsDifferentPagesInDescendingIdOrder()
    {
        var first = await CreatePersonAsync("الأول");
        var second = await CreatePersonAsync("الثاني");
        var third = await CreatePersonAsync("الثالث");

        var pageOne = await _sut.GetAllAsync(
            null, PersonRoleFilter.All, null, pageNumber: 1, pageSize: 2);

        var pageTwo = await _sut.GetAllAsync(
            null, PersonRoleFilter.All, null, pageNumber: 2, pageSize: 2);

        Assert.Equal(3, pageOne.TotalCount);
        Assert.Equal(2, pageOne.Items.Count);
        Assert.Equal(1, pageTwo?.Items.Count);

        Assert.Equal(
            new[] { third.Id, second.Id },
            pageOne.Items.Select(item => item.Id));

        Assert.Equal(first.Id, Assert.Single(pageTwo?.Items ?? new List<PersonListItemDto>()).Id);
    }

    [Fact]
    public async Task SetRolesAsync_WhenRoleIsDeactivatedAndReactivated_PreservesCreatedAt()
    {
        var person = await CreatePersonAsync("أحمد محمد");

        var withCustomer = await _sut.SetRolesAsync(
            person.Id,
            new SetPersonRolesDto(true, false));

        var originalCreatedAt = Assert.IsType<PersonRoleDto>(withCustomer.Customer).CreatedAtUtc;

        await _sut.SetRolesAsync(
            person.Id,
            new SetPersonRolesDto(false, false));

        var reactivated = await _sut.SetRolesAsync(
            person.Id,
            new SetPersonRolesDto(true, false));

        Assert.NotNull(reactivated.Customer);
        Assert.True(reactivated.Customer.IsActive);
        Assert.Equal(originalCreatedAt, reactivated.Customer.CreatedAtUtc);
        Assert.Null(reactivated.Supplier);
    }

    [Fact]
    public async Task SetRolesAsync_WhenCalledRepeatedlyWithSameRoles_DoesNotCreateDuplicateRoles()
    {
        var person = await CreatePersonAsync("أحمد محمد");
        var dto = new SetPersonRolesDto(true, true);

        await _sut.SetRolesAsync(person.Id, dto);
        await _sut.SetRolesAsync(person.Id, dto);

        var result = await _sut.GetByIdAsync(person.Id);

        Assert.NotNull(result.Customer);
        Assert.NotNull(result.Supplier);
        Assert.True(result.Customer.IsActive);
        Assert.True(result.Supplier.IsActive);

        Assert.Equal(1, await _dbContext.Customers.CountAsync());
        Assert.Equal(1, await _dbContext.Suppliers.CountAsync());
    }

    private Task<PersonDto> CreatePersonAsync(
        string name,
        string? phone = null)
    {
        return _sut.CreateAsync(
            new CreatePersonDto(name, phone, null, null));
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
