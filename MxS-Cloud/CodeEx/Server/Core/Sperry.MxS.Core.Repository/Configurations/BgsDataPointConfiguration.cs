using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class BgsDataPointConfiguration : IEntityTypeConfiguration<BGSDataPoint>
    {
        public void Configure(EntityTypeBuilder<BGSDataPoint> builder)
        {
            builder.ToTable("BgsDataPoint");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);
            builder.Property(item => item.Id).ValueGeneratedNever();

            builder.HasOne(item => item.CorrectedSurvey).WithMany(i => i.BgsDataPoints).HasForeignKey(item => item.CorrectedSurveyId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
