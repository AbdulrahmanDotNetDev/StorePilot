using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class CustomerReceiptConfiguration : IEntityTypeConfiguration<CustomerReceipt>
{
    public void Configure(EntityTypeBuilder<CustomerReceipt> builder)
    {
        builder.ToTable("CustomerReceipts", table =>
        {
            table.HasCheckConstraint(
                "CK_CustomerReceipts_Amount",
                "\"Amount\" > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Amount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.Property(x => x.ReceiptDateUtc)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.CustomerAccountEntryId)
            .IsRequired();

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AccountEntry)
            .WithOne()
            .HasForeignKey<CustomerReceipt>(x => x.CustomerAccountEntryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.ReceiptDateUtc);

        builder.HasIndex(x => x.CustomerAccountEntryId)
            .IsUnique()
            .HasFilter("\"CustomerAccountEntryId\" IS NOT NULL")
            .HasDatabaseName("UQ_CustomerReceipts_CustomerAccountEntries");
    }
}
