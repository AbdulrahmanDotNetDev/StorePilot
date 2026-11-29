using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StorePilot.Domain.Entities;
using StorePilot.Infrastructure.Data;

namespace StorePilot.IntegrationTests.People;

public sealed class PeopleDataTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly StorePilotDbContext _dbContext;

    public PeopleDataTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<StorePilotDbContext>()
            .UseSqlite(_connection)
            .Options;

        _dbContext = new StorePilotDbContext(options);

        _dbContext.Database.EnsureCreated();
    }

    [Fact]
    public async Task SavePerson_WhenValid_SavesPersonWithDatabaseTimestamp()
    {
        // Arrange
        var person = new Person
        {
            Name = "أحمد محمد",
            Phone = "01000000000",
            Address = "القاهرة",
            Notes = "ملاحظات عامة"
        };

        _dbContext.People.Add(person);

        // Act
        await _dbContext.SaveChangesAsync();

        // Assert
        var savedPerson = await _dbContext.People
            .AsNoTracking()
            .SingleAsync();

        Assert.True(savedPerson.Id > 0);
        Assert.Equal("أحمد محمد", savedPerson.Name);
        Assert.Equal("01000000000", savedPerson.Phone);
        Assert.Equal("القاهرة", savedPerson.Address);
        Assert.Equal("ملاحظات عامة", savedPerson.Notes);
        Assert.NotEqual(default, savedPerson.CreatedAtUtc);
    }

    [Fact]
    public async Task SavePerson_WhenNameAlreadyExists_ThrowsDbUpdateException()
    {
        // Arrange
        _dbContext.People.Add(new Person { Name = "أحمد محمد" });
        await _dbContext.SaveChangesAsync();
        //_dbContext.ChangeTracker.Clear();

        _dbContext.People.Add(new Person { Name = "أحمد محمد" });

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(
            () => _dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task SavePerson_WhenPhoneAlreadyExists_ThrowsDbUpdateException()
    {
        // Arrange
        _dbContext.People.Add(
            new Person
            {
                Name = "أحمد محمد",
                Phone = "01000000000"
            });

        await _dbContext.SaveChangesAsync();

        _dbContext.People.Add(
            new Person
            {
                Name = "محمد أحمد",
                Phone = "01000000000"
            });

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(
            () => _dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task SavePeople_WhenPhoneIsNull_AllowsMultiplePeople()
    {
        // Arrange
        _dbContext.People.AddRange(
            new Person { Name = "أحمد محمد" },
            new Person { Name = "محمد أحمد" });

        // Act
        await _dbContext.SaveChangesAsync();

        // Assert
        Assert.Equal(2, await _dbContext.People.CountAsync());
    }

    [Fact]
    public async Task SavePerson_WhenAssignedBothRoles_AllowsCustomerAndSupplier()
    {
        // Arrange
        var person = new Person
        {
            Name = "أحمد محمد",
            Customer = new Customer
            {
                Notes = "ملاحظات العميل"
            },
            Supplier = new Supplier
            {
                Notes = "ملاحظات المورد"
            }
        };

        _dbContext.People.Add(person);

        // Act
        await _dbContext.SaveChangesAsync();

        // Assert
        var savedPerson = await _dbContext.People
            .Include(item => item.Customer)
            .Include(item => item.Supplier)
            .SingleAsync();

        Assert.NotNull(savedPerson.Customer);
        Assert.NotNull(savedPerson.Supplier);

        Assert.Equal(person.Id, savedPerson.Customer.PersonId);
        Assert.Equal(person.Id, savedPerson.Supplier.PersonId);

        Assert.True(savedPerson.Customer.IsActive);
        Assert.True(savedPerson.Supplier.IsActive);

        Assert.Equal(
            "ملاحظات العميل",
            savedPerson.Customer.Notes);

        Assert.Equal(
            "ملاحظات المورد",
            savedPerson.Supplier.Notes);

        Assert.NotEqual(
            default,
            savedPerson.Customer.CreatedAtUtc);

        Assert.NotEqual(
            default,
            savedPerson.Supplier.CreatedAtUtc);
    }

    [Fact]
    public async Task SaveCustomer_WhenPersonAlreadyHasCustomerRole_ThrowsDbUpdateException()
    {
        // Arrange
        var person = new Person
        {
            Name = "أحمد محمد",
            Customer = new Customer()
        };

        _dbContext.People.Add(person);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        _dbContext.Customers.Add(
            new Customer { PersonId = person.Id });

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(
            () => _dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task SaveSupplier_WhenPersonAlreadyHasSupplierRole_ThrowsDbUpdateException()
    {
        // Arrange
        var person = new Person
        {
            Name = "أحمد محمد",
            Supplier = new Supplier()
        };

        _dbContext.People.Add(person);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        _dbContext.Suppliers.Add(
            new Supplier { PersonId = person.Id });

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(
            () => _dbContext.SaveChangesAsync());
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
