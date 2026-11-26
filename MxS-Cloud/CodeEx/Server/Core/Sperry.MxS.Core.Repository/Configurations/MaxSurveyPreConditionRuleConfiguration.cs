using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.ASA;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class MaxSurveyPreConditionRuleConfiguration : IEntityTypeConfiguration<MaxSurveyPreConditionRule>
    {

        public void Configure(EntityTypeBuilder<MaxSurveyPreConditionRule> builder)
        {
            builder.ToTable("MaxSurveyPreConditionRule");

            builder.Ignore(item => item.State);

            builder.Property(item => item.Id).ValueGeneratedOnAdd();

            builder.HasOne(item => item.Solution).WithMany(item => item.ASAPreconditionRules).HasForeignKey(item => item.SolutionId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
