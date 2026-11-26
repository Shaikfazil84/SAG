using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class PlanSurveyConfiguration : IEntityTypeConfiguration<PlanSurvey>
    {
        public void Configure(EntityTypeBuilder<PlanSurvey> builder)
        {
            builder.ToTable("PlanSurvey");

            builder.Ignore(item => item.NomBt);
            builder.Ignore(item => item.State);
            builder.Ignore(item => item.RunNo);
            builder.Ignore(item => item.NomDip);
            builder.Ignore(item => item.SolAzm);
            builder.Ignore(item => item.SolInc);
            builder.Ignore(item => item.NomGrid);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.AziErrorBe);
            builder.Ignore(item => item.AziErrorDipe);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.AziErrorConve);
            builder.Ignore(item => item.AziErrorDecle);
            builder.Ignore(item => item.AziErrordDecle);
            builder.Ignore(item => item.LastEditedTime);
            builder.Ignore(item => item.NomDeclination);
            builder.Ignore(item => item.AziErrorAzimuth);
            builder.Ignore(item => item.AziErrorInclination);
            builder.Ignore(item => item.AziErrorAzimuthMagnetic);

            builder.Property(item => item.Id).ValueGeneratedNever();
            builder.HasOne(item => item.Solution).WithMany(item => item.PlanSurveys).HasForeignKey(item => item.SolutionId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
