using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.ASA;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class MaxSurveyRuleConfiguration : IEntityTypeConfiguration<MaxSurveyRule>
    {
        public void Configure(EntityTypeBuilder<MaxSurveyRule> builder)
        {
            builder.ToTable("MaxSurveyRule");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.PreConditionRule);

            builder.Property(item => item.Id).ValueGeneratedNever();
            builder.Property(item => item.UnitSystem).HasMaxLength(50);
            builder.Property(item => item.CreatedBy).HasMaxLength(100);
            builder.Property(item => item.LastEditedBy).HasMaxLength(100);

            builder.HasOne(item => item.Solution).WithMany(item => item.ASARules).HasForeignKey(item => item.SolutionId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
