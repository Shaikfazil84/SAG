using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class CorrectedSurveyValuesConfiguration : IEntityTypeConfiguration<CorrectedSurveyValues>
    {
        public void Configure(EntityTypeBuilder<CorrectedSurveyValues> builder)
        {
            builder.ToTable("CorrectedSurveyValues");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.Depth);
            builder.Ignore(item => item.DateTime);
            builder.Ignore(item => item.AzRSSMin);
            builder.Ignore(item => item.AzRSSMax);
            builder.Ignore(item => item.DipNomMin);
            builder.Ignore(item => item.DipNomMax);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.DipMFMQCMin);
            builder.Ignore(item => item.BtDipNomMax);
            builder.Ignore(item => item.DipIFRQCMin);
            builder.Ignore(item => item.DipMFMQCMax);
            builder.Ignore(item => item.DipIFRQCMax);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.DipIIFRQCMin);
            builder.Ignore(item => item.BTotalNomMin);
            builder.Ignore(item => item.BTotalNomMax);
            builder.Ignore(item => item.DipIIFRQCMax);
            builder.Ignore(item => item.LastEditedTime);
            builder.Ignore(item => item.BTotalMFMQCMax);
            builder.Ignore(item => item.BTotalMFMQCMin);
            builder.Ignore(item => item.BTotalIFRQCMax);
            builder.Ignore(item => item.BTotalIFRQCMin);
            builder.Ignore(item => item.BTotalIIFRQCMax);
            builder.Ignore(item => item.BTotalIIFRQCMin);

            builder.Property(item => item.Id).ValueGeneratedNever();

            builder.HasIndex(item => new { item.CorrectedSurveyId, item.CalculationType }).IsUnique();

            builder.HasOne(item => item.CorrectedSurvey).WithMany(item => item.Values).HasForeignKey(item => item.CorrectedSurveyId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
