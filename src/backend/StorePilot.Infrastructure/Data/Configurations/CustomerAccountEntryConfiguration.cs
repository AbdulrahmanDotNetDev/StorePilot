using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class CustomerAccountEntryConfiguration 
    : IEntityTypeConfiguration<CustomerAccountEntry>
{
    public void Configure(EntityTypeBuilder<CustomerAccountEntry> builder)
    {
        builder.ToTable("CustomerAccountEntries", table =>
        {
            table.HasCheckConstraint(
                "CK_CustomerAccountEntries_Amounts",
                """
                (
                    "DebitAmount" > 0 AND "CreditAmount" = 0
                )
                OR
                (
                    "CreditAmount" > 0 AND "DebitAmount" = 0
                )
                """);
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EntryType)
            .IsRequired();

        builder.Property(x => x.EntryDateUtc)
            .IsRequired();

        builder.Property(x => x.DebitAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.CreditAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Description)
            .HasMaxLength(250);

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SaleInvoice)
            .WithOne(x => x.AccountEntry)
            .HasForeignKey<CustomerAccountEntry>(x => x.SaleInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CustomerReceipt)
            .WithOne(x => x.AccountEntry)
            .HasForeignKey<CustomerAccountEntry>(
                x => x.CustomerReceiptId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SaleReturn)
            .WithOne(x => x.AccountEntry)
            .HasForeignKey<CustomerAccountEntry>(
                x => x.SaleReturnId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.EntryDateUtc);

        builder.HasIndex(x => x.CustomerId)
            .IsUnique()
            .HasFilter("\"EntryType\" = 1")
            .HasDatabaseName("UQ_CustomerAccountEntries_OpeningBalance");

        builder.HasIndex(x => x.SaleInvoiceId)
            .IsUnique()
            .HasFilter("\"SaleInvoiceId\" IS NOT NULL")
            .HasDatabaseName("UQ_CustomerAccountEntries_SaleInvoice");

        builder.HasIndex(x => x.CustomerReceiptId)
            .IsUnique()
            .HasFilter("\"CustomerReceiptId\" IS NOT NULL")
            .HasDatabaseName("UQ_CustomerAccountEntries_Receipt");

        builder.HasIndex(x => x.SaleReturnId)
            .IsUnique()
            .HasFilter("\"SaleReturnId\" IS NOT NULL")
            .HasDatabaseName("UQ_CustomerAccountEntries_SaleReturn");
    }
}
