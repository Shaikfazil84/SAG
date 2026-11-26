using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.ASA;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class MaxSurveyRuleResponseConfiguration : IEntityTypeConfiguration<MaxSurveyRuleResponse>
    {
        public void Configure(EntityTypeBuilder<MaxSurveyRuleResponse> builder)
        {
            builder.ToTable("MaxSurveyRuleResponse");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);
            builder.Ignore(item => item.RuleResultObject);

            builder.Property(item => item.Id).ValueGeneratedNever();
            builder.Property(item => item.RuleName).HasMaxLength(50);
            builder.Property(item => item.PreConditionUnit).HasMaxLength(50);

            builder.HasOne(item => item.MaxSurveyRuleSetResponse).WithMany(item => item.RulesResponse).HasForeignKey(item => item.MaxSurveyRuleSetResponseId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
