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

namespace StorePilot.UnitTests.People;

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
            new UpdatePersonDtoValidator(),
            new UpdatePersonRoleDtoValidator(),
            new AddPersonRoleDtoValidator());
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
        var customer = await _sut.AddCustomerRoleAsync(person.Id, new AddPersonRoleDto(null));
        var supplier = await _sut.AddSupplierRoleAsync(person.Id, new AddPersonRoleDto(null));

        // Assert
        Assert.NotNull(customer);
        Assert.NotNull(supplier);

        Assert.NotNull(supplier.Customer);
        Assert.NotNull(supplier.Supplier);

        Assert.True(supplier.Customer.IsActive);
        Assert.True(supplier.Supplier.IsActive);
    }

    [Fact]
    public async Task AddCustomerRole_WhenRoleAlreadyExists_ThrowsConflictException()
    {
        // Arrange
        var person = await CreatePersonAsync("أحمد محمد");

        await _sut.AddCustomerRoleAsync(person.Id, new AddPersonRoleDto(null));

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(
            () => _sut.AddCustomerRoleAsync(person.Id, new AddPersonRoleDto(null)));
    }

    [Fact]
    public async Task UpdateCustomerRole_DoesNotChangeSupplierRole()
    {
        // Arrange
        var person = await CreatePersonAsync("أحمد محمد");

        await _sut.AddCustomerRoleAsync(person.Id, new AddPersonRoleDto(null));
        await _sut.AddSupplierRoleAsync(person.Id, new AddPersonRoleDto(null));

        // Act
        var result = await _sut.UpdateCustomerRoleAsync(
            person.Id,
            new UpdatePersonRoleDto(false, "عميل غير نشط"));

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Customer);
        Assert.NotNull(result.Supplier);

        Assert.False(result.Customer.IsActive);
        Assert.Equal("عميل غير نشط", result.Customer.Notes);
        Assert.True(result.Supplier.IsActive);
    }

    [Fact]
    public async Task GetAllAsync_WhenFilteringAllByInactiveRole_ReturnsMatchingPeople()
    {
        // Arrange
        var activeCustomer = await CreatePersonAsync("عميل نشط");
        await _sut.AddCustomerRoleAsync(activeCustomer.Id, new AddPersonRoleDto(null));

        var inactiveSupplier = await CreatePersonAsync("مورد غير نشط");
        await _sut.AddSupplierRoleAsync(inactiveSupplier.Id, new AddPersonRoleDto(null));

        await _sut.UpdateSupplierRoleAsync(
            inactiveSupplier.Id,
            new UpdatePersonRoleDto(false, null));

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
        await _sut.AddCustomerRoleAsync(customer.Id, new AddPersonRoleDto(null));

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
