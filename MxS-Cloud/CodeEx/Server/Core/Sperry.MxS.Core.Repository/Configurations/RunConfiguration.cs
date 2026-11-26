using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class RunConfiguration : IEntityTypeConfiguration<Run>
    {
        public void Configure(EntityTypeBuilder<Run> builder)
        {
            ValueConverter<bool, int> converter = new ValueConverter<bool, int>(
                v => v ? 1 : 0,
                v => v == 1 ? true : false);

            builder.ToTable("Run");

            builder.Ignore(run => run.State);
            builder.Ignore(run => run.ShowEnd);
            builder.Ignore(run => run.AverageReturnTimeForRun);

            builder.Property(run => run.Deleted).HasConversion(converter);
            builder.Property(run => run.Id).ValueGeneratedNever();
            builder.Property(item => item.CreatedBy).HasMaxLength(100);
            builder.Property(item => item.LastEditedBy).HasMaxLength(100);

            builder.HasOne(run => run.Well).WithMany(well => well.Runs).HasForeignKey(run => run.WellId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
