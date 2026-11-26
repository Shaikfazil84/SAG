using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Surveys;
using System.Reflection.Emit;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class CorrectedSurveyConfiguration : IEntityTypeConfiguration<CorrectedSurvey>
    {
        public void Configure(EntityTypeBuilder<CorrectedSurvey> builder)
        {
            builder.ToTable("CorrectedSurvey");

            builder.Ignore(item => item.RunNo);
            builder.Ignore(item => item.State);
            builder.Ignore(item => item.GtLimit);
            builder.Ignore(item => item.MsaState);
            builder.Ignore(item => item.DipQcMin);
            builder.Ignore(item => item.DipQcMax);
            builder.Ignore(item => item.DipQcLimit);
            builder.Ignore(item => item.AziErrorBe);
            builder.Ignore(item => item.GTotalQcMin);
            builder.Ignore(item => item.Temperature);
            builder.Ignore(item => item.GTotalQcMax);
            builder.Ignore(item => item.IcarusResult);
            builder.Ignore(item => item.AziErrorDipe);
            builder.Ignore(item => item.BTotalNomMin);
            builder.Ignore(item => item.BTotalNomMax);
            builder.Ignore(item => item.BTotalNomMax);
            builder.Ignore(item => item.AziErrorDecle);
            builder.Ignore(item => item.AziErrorConve);
            builder.Ignore(item => item.GTotalQcLimit);
            builder.Ignore(item => item.SurveyRecorded);
            builder.Ignore(item => item.AziErrordDecle);
            builder.Ignore(item => item.BTotalMFMQCMin);
            builder.Ignore(item => item.BTotalMFMQCMin);
            builder.Ignore(item => item.BTotalMFMQCMax);
            builder.Ignore(item => item.BTotalIFRQCMin);
            builder.Ignore(item => item.BTotalIFRQCMax);
            builder.Ignore(item => item.BTotalIIFRQCMin);
            builder.Ignore(item => item.BTotalIIFRQCMax);
            builder.Ignore(item => item.AziErrorAzimuth);
            builder.Ignore(item => item.RuleSetResponse);
            builder.Ignore(item => item.SurveyTotalTime);
            builder.Ignore(item => item.SurveyReturnTime);
            builder.Ignore(item => item.SurveyProcessTime);
            builder.Ignore(item => item.AziErrorInclination);
            builder.Ignore(item => item.AziErrorAzimuthMagnetic);

            builder.Property(item => item.Comment).HasMaxLength(50);
            builder.Property(item => item.CreatedBy).HasMaxLength(100);
            builder.Property(item => item.LastEditedBy).HasMaxLength(100);
            builder.Property(item => item.ErrorMessage).HasMaxLength(1200);
            builder.Property(item => item.RawSurveyId).HasColumnName("RawSurveyId");
            builder.Property(correctedSurvey => correctedSurvey.Id).ValueGeneratedNever();

            builder.HasKey(item => item.Id);

            //builder.Property(c => c.CourseLength).HasDefaultValue(0.0);
            builder.HasOne(item => item.RawSurvey).WithOne(e => e.CorrectedSurvey).OnDelete(DeleteBehavior.Cascade);;

            
        }
    }
}
