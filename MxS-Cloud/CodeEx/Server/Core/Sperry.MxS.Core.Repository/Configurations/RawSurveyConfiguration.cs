using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class RawSurveyConfiguration : IEntityTypeConfiguration<RawSurvey>
    {
        public void Configure(EntityTypeBuilder<RawSurvey> builder)
        {
            builder.ToTable("RawSurvey");

            builder.Ignore(rawSurvey => rawSurvey.RunNo);
            builder.Ignore(rawSurvey => rawSurvey.State);
            builder.Ignore(rawSurvey => rawSurvey.GtRawQC);
            builder.Ignore(rawSurvey => rawSurvey.Solution);
            builder.Ignore(rawSurvey => rawSurvey.CreatedBy);
            builder.Ignore(rawSurvey => rawSurvey.InsiteAzimType);
            builder.Ignore(rawSurvey => rawSurvey.InsiteAzimStat);
            builder.Ignore(rawSurvey => rawSurvey.InsiteAzimAmb1);
            builder.Ignore(rawSurvey => rawSurvey.InsiteAzimAmb2);
            builder.Ignore(rawSurvey => rawSurvey.LastEditedTime);

            builder.Property(rawSurvey => rawSurvey.Id).ValueGeneratedNever();
            builder.Property(rawSurvey => rawSurvey.LastEditedBy).HasMaxLength(100);

            builder.HasOne(rawSurvey => rawSurvey.Run).WithMany(rawSurvey => rawSurvey.RawSurveys).HasForeignKey(rawSurvey => rawSurvey.RunId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
