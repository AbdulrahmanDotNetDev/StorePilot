using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");

        builder.HasKey(supplier => supplier.PersonId);

        builder.Property(supplier => supplier.PersonId)
            .IsRequired();

        builder.Property(supplier => supplier.CreatedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(supplier => supplier.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.HasIndex(supplier => supplier.PersonId)
            .IsUnique()
            .HasDatabaseName("UQ_Suppliers_PersonId");
    }
}
