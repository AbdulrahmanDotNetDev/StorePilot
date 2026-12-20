using Microsoft.EntityFrameworkCore;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data;

public sealed class StorePilotDbContext : DbContext
{
    public StorePilotDbContext(
        DbContextOptions<StorePilotDbContext> options)
        : base(options)
    {
    }

    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<ProductGroup> ProductGroups => Set<ProductGroup>();
    public DbSet<Product> Products => Set<Product>();

    public DbSet<Person> People => Set<Person>();
    public DbSet<Customer> Customers => Set<Customer>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(StorePilotDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
