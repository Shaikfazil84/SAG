using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Ifs;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class IfsSessionConfiguration : IEntityTypeConfiguration<IfsSession>
    {
        public void Configure(EntityTypeBuilder<IfsSession> builder)
        {
            builder.ToTable("IfsSession");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            builder.Property(e => e.RecordName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(e => e.Description)
                .IsRequired();

            builder.Property(e => e.WellId)
                .IsRequired();

            builder.Property(e => e.RecordDescriptionKey)
                .HasComputedColumnSql("(CAST([RecordName] AS NVARCHAR(100)) + N'|' + CAST([Description] AS NVARCHAR(255)))", stored: true);

            builder.Property(e => e.IncDiffLimit)
                .IsRequired();

            builder.Property(e => e.DepthIncrement)
                .IsRequired();

            builder.Property(e => e.MinNMeas)
                .IsRequired();

            builder.Property(e => e.StartDepth)
                .IsRequired();

            builder.Property(e => e.TieMWD)
                .IsRequired();

            builder.Property(e => e.Status)
                .IsRequired()
                .HasDefaultValue((byte)1);

            builder.Property(e => e.CreatedDate)
                .IsRequired()
                .HasDefaultValueSql("GETUTCDATE()");

            builder.Property(e => e.LastProcessedDate);

            // Unique constraint: one session per well/run/record+description
            builder.HasIndex(e => new { e.WellId, e.RunId, e.RecordDescriptionKey })
                .IsUnique()
                .HasDatabaseName("UQ_IfsSession_WellRun_RecordDesc");

            // Lookup index
            builder.HasIndex(e => new { e.WellId, e.RunId, e.RecordDescriptionKey })
                .HasDatabaseName("IX_IfsSession_Lookup");

            builder.HasOne(e => e.Run)
                .WithMany()
                .HasForeignKey(e => e.RunId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
