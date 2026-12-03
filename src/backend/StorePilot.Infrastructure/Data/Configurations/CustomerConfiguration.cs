using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(customer => customer.PersonId);

        builder.Property(customer => customer.PersonId)
            .IsRequired();

        builder.Property(customer => customer.CreatedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(customer => customer.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(customer => customer.PersonId)
            .IsUnique()
            .HasDatabaseName("UQ_Customers_PersonId");
    }
}
