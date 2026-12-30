using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StorePilot.Domain.Entities;

namespace StorePilot.Infrastructure.Data.Configurations;

internal sealed class SaleReturnConfiguration : IEntityTypeConfiguration<SaleReturn>
{
    public void Configure(EntityTypeBuilder<SaleReturn> builder)
    {
        builder.ToTable("SaleReturns");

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

        builder.HasOne(x => x.SaleInvoice)
            .WithMany(x => x.Returns)
            .HasForeignKey(x => x.SaleInvoiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.SaleInvoiceId);
        builder.HasIndex(x => x.ReturnDateUtc);
    }
}
