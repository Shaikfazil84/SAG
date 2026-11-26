using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.ASA;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class ASAGlobalRuleConfiguration : IEntityTypeConfiguration<ASAGlobalRule>
    {
        public void Configure(EntityTypeBuilder<ASAGlobalRule> builder)
        {
            builder.ToTable("ASAGlobalRule");

            builder.Ignore(item => item.State);
            builder.Ignore(rule => rule.IsValidRule);

            builder.Property(rule => rule.PreConditionRuleId);
            builder.Property(rule => rule.LHS).HasMaxLength(500);
            builder.Property(rule => rule.RHS).HasMaxLength(500);
            builder.Property(rule => rule.Id).ValueGeneratedNever();
            builder.Property(rule => rule.RuleName).HasMaxLength(80);
            builder.Property(rule => rule.CreatedBy).HasMaxLength(100);
            builder.Property(rule => rule.LastEditedBy).HasMaxLength(100);

            builder.HasOne(rule => rule.ASAGlobalPreConditionRule).WithMany(preRule => preRule.ASAGlobalRule).HasForeignKey(rule => rule.PreConditionRuleId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
