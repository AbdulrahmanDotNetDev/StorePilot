using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;
using StorePilot.Domain.Enums;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class SaleInvoiceConfiguration : IEntityTypeConfiguration<SaleInvoice>
{
    public void Configure(EntityTypeBuilder<SaleInvoice> builder)
    {
        builder.ToTable("SaleInvoices", table =>
        {
            table.HasCheckConstraint(
                "CK_SaleInvoices_TotalAmount",
                "\"TotalAmount\" > 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.InvoiceNumber)
            .HasMaxLength(30);

        builder.HasIndex(x => x.InvoiceNumber)
            .IsUnique()
            .HasFilter("\"InvoiceNumber\" IS NOT NULL")
            .HasDatabaseName("UQ_SaleInvoices_InvoiceNumber");

        builder.HasIndex(x => x.CustomerAccountEntryId)
            .IsUnique()
            .HasFilter("\"CustomerAccountEntryId\" IS NULL")
            .HasDatabaseName("UQ_SaleInvoices_CustomerAccountEntries");

        builder.Property(x => x.InvoiceDate)
            .IsRequired();

        builder.Property(x => x.SaleType)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasDefaultValue(SaleInvoiceStatus.Draft);

        builder.Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Notes)
            .HasMaxLength(500);

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.CustomerAccountEntryId)
            .IsRequired(false);

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AccountEntry)
            .WithOne()
            .HasForeignKey<SaleInvoice>(x => x.CustomerAccountEntryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.CustomerId);
        builder.HasIndex(x => x.InvoiceDate);
        builder.HasIndex(x => x.Status);
    }
}
