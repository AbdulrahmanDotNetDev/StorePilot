using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using StorePilot.Domain.Entities;
using StorePilot.Domain.Enums;
using StorePilot.Infrastructure.Data;

namespace StorePilot.IntegrationTests.Sales;

public sealed class SalesDataTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly StorePilotDbContext _dbContext;

    public SalesDataTests()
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
    public async Task SaveSaleInvoice_WhenValid_PreservesInvoiceAndFractionalItemQuantity()
    {
        // Arrange
        var (_, product) = await SeedCustomerAndProductAsync();

        var invoice = CreateInvoice();

        invoice.Items.Add(new SaleInvoiceItem
        {
            ProductId = product.Id,
            ProductNameSnapshot = product.Name,
            UnitNameSnapshot = product.Unit.Name,
            Quantity = 1.250m,
            UnitPrice = 80m,
            LineTotal = 100m
        });

        _dbContext.SaleInvoices.Add(invoice);

        // Act
        await _dbContext.SaveChangesAsync();

        // Assert
        var savedInvoice = await _dbContext.SaleInvoices
            .AsNoTracking()
            .Include(x => x.Items)
            .SingleAsync();

        var savedItem = Assert.Single(savedInvoice.Items);

        Assert.True(savedInvoice.Id > 0);
        Assert.Null(savedInvoice.InvoiceNumber);
        Assert.Equal(SaleInvoiceStatus.Draft, savedInvoice.Status);
        Assert.Equal(100m, savedInvoice.TotalAmount);

        Assert.Equal(1.250m, savedItem.Quantity);
        Assert.Equal(80m, savedItem.UnitPrice);
        Assert.Equal(100m, savedItem.LineTotal);
        Assert.Equal(product.Name, savedItem.ProductNameSnapshot);
        Assert.Equal(product.Unit.Name, savedItem.UnitNameSnapshot);
    }

    [Fact]
    public async Task SaveSaleInvoices_WhenInvoiceNumbersAreNull_AllowsMultipleDrafts()
    {
        // Arrange
        _dbContext.SaleInvoices.AddRange(
            CreateInvoice(),
            CreateInvoice());

        // Act
        await _dbContext.SaveChangesAsync();

        // Assert
        var invoices = await _dbContext.SaleInvoices
            .AsNoTracking()
            .ToListAsync();

        Assert.Equal(2, invoices.Count);
        Assert.All(
            invoices,
            invoice => Assert.Null(invoice.InvoiceNumber));
    }

    [Fact]
    public async Task SaveSaleInvoices_WhenInvoiceNumberAlreadyExists_ThrowsDbUpdateException()
    {
        // Arrange
        _dbContext.SaleInvoices.Add(
            CreateInvoice("SP-000001"));

        await _dbContext.SaveChangesAsync();

        _dbContext.ChangeTracker.Clear();

        _dbContext.SaleInvoices.Add(
            CreateInvoice("SP-000001"));

        // Act & Assert
        await Assert.ThrowsAsync<DbUpdateException>(
            () => _dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task SaveCustomerAccountEntries_WhenOpeningBalanceAlreadyExists_ThrowsDbUpdateException()
    {
        // Arrange
        var (customer, _) = await SeedCustomerAndProductAsync();

        var firstEntry = CreateOpeningBalance(customer.PersonId, 500m);

        _dbContext.CustomerAccountEntries.Add(firstEntry);

        // Act: Save the first opening balance successfully.
        await _dbContext.SaveChangesAsync();

        _dbContext.ChangeTracker.Clear();

        var secondEntry = CreateOpeningBalance(customer.PersonId, 250m);

        _dbContext.CustomerAccountEntries.Add(secondEntry);

        // Assert: The unique filtered index must reject the second entry.
        await Assert.ThrowsAsync<DbUpdateException>(
            () => _dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task SaveSaleReturnItems_WhenSameInvoiceItemIsAddedTwiceToOneReturn_ThrowsDbUpdateException()
    {
        // Arrange
        var (_, product) = await SeedCustomerAndProductAsync();

        var invoice = CreateInvoice("SP-000002");

        invoice.Items.Add(new SaleInvoiceItem
        {
            ProductId = product.Id,
            ProductNameSnapshot = product.Name,
            UnitNameSnapshot = product.Unit.Name,
            Quantity = 2m,
            UnitPrice = 80m,
            LineTotal = 160m
        });

        _dbContext.SaleInvoices.Add(invoice);

        await _dbContext.SaveChangesAsync();

        var invoiceItem = Assert.Single(invoice.Items);

        var saleReturn = new SaleReturn
        {
            SaleInvoiceId = invoice.Id,
            ReturnDateUtc = DateTime.UtcNow,
            TotalAmount = 10m,
            DebtAppliedAmount = 0m,
            RefundAmount = 10m
        };

        saleReturn.Items.Add(new SaleReturnItem
        {
            SaleInvoiceItemId = invoiceItem.Id,
            Quantity = 0.125m,
            UnitPriceSnapshot = 80m,
            LineTotal = 10m
        });

        _dbContext.SaleReturns.Add(saleReturn);

        await _dbContext.SaveChangesAsync();

        var returnId = saleReturn.Id;

        _dbContext.ChangeTracker.Clear();

        // Act
        _dbContext.SaleReturnItems.Add(new SaleReturnItem
        {
            SaleReturnId = returnId,
            SaleInvoiceItemId = invoiceItem.Id,
            Quantity = 0.125m,
            UnitPriceSnapshot = 80m,
            LineTotal = 10m
        });

        // Assert
        await Assert.ThrowsAsync<DbUpdateException>(
            () => _dbContext.SaveChangesAsync());
    }

    private async Task<(Customer Customer, Product Product)>
        SeedCustomerAndProductAsync()
    {
        var unit = new Unit
        {
            Name = "قطعة"
        };

        var group = new ProductGroup
        {
            Name = "عام"
        };

        var person = new Person
        {
            Name = "عميل الاختبار",
            Customer = new Customer()
        };

        var product = new Product
        {
            Name = "صنف الاختبار",
            SalePrice = 80m,
            Unit = unit,
            Group = group
        };

        _dbContext.AddRange(unit, group, person, product);

        await _dbContext.SaveChangesAsync();

        return (person.Customer!, product);
    }

    private static SaleInvoice CreateInvoice(
        string? invoiceNumber = null)
    {
        return new SaleInvoice
        {
            InvoiceNumber = invoiceNumber,
            InvoiceDate = DateTime.UtcNow,
            SaleType = SaleType.Immediate,
            Status = invoiceNumber is null
                ? SaleInvoiceStatus.Draft
                : SaleInvoiceStatus.Posted,
            TotalAmount = 100m,
            CreatedAtUtc = DateTime.UtcNow,
            PostedAtUtc = invoiceNumber is null
                ? null
                : DateTime.UtcNow
        };
    }

    private static CustomerAccountEntry CreateOpeningBalance(
        int customerId,
        decimal amount)
    {
        return new CustomerAccountEntry
        {
            CustomerId = customerId,
            EntryDateUtc = DateTime.UtcNow,
            EntryType = CustomerAccountEntryType.OpeningBalance,
            DebitAmount = amount,
            CreditAmount = 0m,
            Description = "Opening balance"
        };
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
