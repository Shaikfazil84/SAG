using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.ASA;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class MaxSurveyRuleSetResponseConfiguration : IEntityTypeConfiguration<MaxSurveyRuleSetResponse>
    {
        public void Configure(EntityTypeBuilder<MaxSurveyRuleSetResponse> builder)
        {
            builder.ToTable("MaxSurveyRuleSetResponse");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);

            builder.Property(item => item.Id).ValueGeneratedNever();
            builder.HasOne(item => item.CorrectedSurvey).WithMany(item => item.MaxSurveyRuleSetResponse).HasForeignKey(d => d.CorrectedSurveyId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
