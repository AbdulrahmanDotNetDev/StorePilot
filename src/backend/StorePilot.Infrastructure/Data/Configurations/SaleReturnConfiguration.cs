using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class SaleReturnConfiguration : IEntityTypeConfiguration<SaleReturn>
{
    public void Configure(EntityTypeBuilder<SaleReturn> builder)
    {
        builder.ToTable("SaleReturns", table =>
        {
            table.HasCheckConstraint(
                "CK_SaleReturns_TotalAmount",
                "\"TotalAmount\" > 0");

            table.HasCheckConstraint(
                "CK_SaleReturns_DebtAppliedAmount",
                "\"DebtAppliedAmount\" >= 0");

            table.HasCheckConstraint(
                "CK_SaleReturns_RefundAmount",
                "\"RefundAmount\" >= 0");

            table.HasCheckConstraint(
                "CK_SaleReturns_AmountsMatch",
                "\"TotalAmount\" = \"DebtAppliedAmount\" + \"RefundAmount\"");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.DebtAppliedAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.RefundAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.Reason)
            .HasMaxLength(250);

        builder.Property(x => x.ReturnDateUtc)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(x => x.CustomerAccountEntryId)
            .IsRequired();

        builder.HasIndex(x => x.CustomerAccountEntryId)
            .IsUnique()
            .HasFilter("\"CustomerAccountEntryId\" IS NOT NULL")
            .HasDatabaseName("UQ_SaleReturns_CustomerAccountEntries");

        builder.HasOne(x => x.SaleInvoice)
            .WithMany(x => x.Returns)
            .HasForeignKey(x => x.SaleInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AccountEntry)
            .WithOne()
            .HasForeignKey<SaleReturn>(x => x.CustomerAccountEntryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.SaleInvoiceId);
        builder.HasIndex(x => x.ReturnDateUtc);
    }
}
