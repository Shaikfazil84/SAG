using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Sag;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class SagInputConfiguration : IEntityTypeConfiguration<SagInput>
    {
        public void Configure(EntityTypeBuilder<SagInput> builder)
        {
            builder.ToTable("SagInput");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            builder.Property(e => e.WellId)
                .IsRequired();

            builder.Property(e => e.RunId)
                .IsRequired();

            builder.Property(e => e.RecordName)
                .HasMaxLength(256);

            builder.Property(e => e.Description)
                .HasMaxLength(256);

            builder.Property(e => e.ToolType)
                .HasMaxLength(64);

            builder.Property(e => e.DdeMode)
                .HasMaxLength(32);

            builder.Property(e => e.UsePseudoStabilizers)
                .HasDefaultValue(true);

            builder.Property(e => e.DlsUnitFactor)
                .HasDefaultValue(1.0);

            builder.Property(e => e.DepthUnitFactor)
                .HasDefaultValue(1.0);

            builder.Property(e => e.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(e => e.CreatedBy)
                .HasMaxLength(256);

            // One active input set per run; resubmits replace the existing row.
            builder.HasIndex(e => e.RunId)
                .IsUnique()
                .HasDatabaseName("UQ_SagInput_RunId");

            builder.HasIndex(e => e.WellId)
                .HasDatabaseName("IX_SagInput_WellId");

            builder.HasOne(e => e.Run)
                .WithMany()
                .HasForeignKey(e => e.RunId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.Components)
                .WithOne(c => c.SagInput)
                .HasForeignKey(c => c.SagInputId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.HoleSections)
                .WithOne(h => h.SagInput)
                .HasForeignKey(h => h.SagInputId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
