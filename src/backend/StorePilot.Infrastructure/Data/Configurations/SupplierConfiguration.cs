using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");

        builder.HasKey(supplier => supplier.Id);

        builder.Property(supplier => supplier.Id)
            .ValueGeneratedOnAdd();

        builder.Property(supplier => supplier.PersonId)
            .IsRequired();

        builder.Property(supplier => supplier.CreatedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(supplier => supplier.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(supplier => supplier.Notes)
            .HasMaxLength(500);

        builder.HasIndex(supplier => supplier.PersonId)
            .IsUnique()
            .HasDatabaseName("UQ_Suppliers_PersonId");
    }
}
