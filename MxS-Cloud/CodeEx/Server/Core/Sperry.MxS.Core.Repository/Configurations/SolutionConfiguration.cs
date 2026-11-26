using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class SolutionConfiguration : IEntityTypeConfiguration<Solution>
    {
        public void Configure(EntityTypeBuilder<Solution> builder)
        {
            builder.ToTable("Solution");

            builder.Ignore(solution => solution.State);
            builder.Ignore(solution => solution.QCTypes);
            builder.Ignore(solution => solution.ShowEnd);
            builder.Ignore(solution => solution.AziErrorBe);
            builder.Ignore(solution => solution.MSASummary);
            builder.Ignore(solution => solution.AziErrordBe);
            builder.Ignore(solution => solution.AziErrordBz);
            builder.Ignore(solution => solution.AziErrorBGm);
            builder.Ignore(solution => solution.AziErrorDBH);
            builder.Ignore(solution => solution.AziErrorDEC);
            builder.Ignore(solution => solution.AziErrorSxy);
            builder.Ignore(solution => solution.AziErrorDipe);
            builder.Ignore(solution => solution.UseMFMAsIFR1);
            builder.Ignore(solution => solution.AziErrordDipe);
            builder.Ignore(solution => solution.AziErrorSigma);
            builder.Ignore(solution => solution.AziErrorDecle);
            builder.Ignore(solution => solution.SolutionTypes);
            builder.Ignore(solution => solution.AsaPassActions);
            builder.Ignore(solution => solution.AsaFailActions);
            builder.Ignore(solution => solution.AziErrordDecle);
            builder.Ignore(solution => solution.CertainityValue);
            builder.Ignore(solution => solution.IsEndDepthValid);
            builder.Ignore(solution => solution.IsQCTypeEnabled);
            builder.Ignore(solution => solution.IsSolutionActive);
            builder.Ignore(solution => solution.AllowedPumpStatus);
            builder.Ignore(solution => solution.IsStartDepthValid);
            builder.Ignore(solution => solution.AziErrorSurveySource);
            builder.Ignore(solution => solution.IsSolutionTypeEnabled);
            builder.Ignore(solution => solution.AziErrorIgnoredSurveys);
            builder.Ignore(solution => solution.AziErrorExcludedSurveys);
            builder.Ignore(solution => solution.AziErrorGridConvergence);
            builder.Ignore(solution => solution.AziErrorSelectedAziType);
            builder.Ignore(solution => solution.RigTimeOffsetForBinding);
            builder.Ignore(solution => solution.AziErrorCazandraSolution);
            builder.Ignore(solution => solution.UseNominalValuesForAziError);
            builder.Ignore(solution => solution.UseMovingAverageForAziError);

            builder.Property(solution => solution.RunId);
            builder.Property(solution => solution.Id).ValueGeneratedNever();
            builder.Property(solution => solution.CreatedBy).HasMaxLength(100);
            builder.Property(solution => solution.IPMToolCode).HasMaxLength(255);
            builder.Property(solution => solution.LastEditedBy).HasMaxLength(100);

            builder.HasOne(solution => solution.Run).WithMany(run => run.Solutions).HasForeignKey(run => run.RunId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
