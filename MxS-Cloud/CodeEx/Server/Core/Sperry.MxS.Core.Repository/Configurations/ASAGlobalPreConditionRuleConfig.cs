using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.ASA;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class ASAGlobalPreConditionRuleConfiguration : IEntityTypeConfiguration<ASAGlobalPreConditionRule>
    {
        public void Configure(EntityTypeBuilder<ASAGlobalPreConditionRule> builder)
        {
            builder.ToTable("ASAGlobalPreConditionRule");

            builder.Ignore(item => item.ASAGlobalRule);
            builder.Ignore(rule => rule.IsValidRule);
            builder.Ignore(item => item.State);

            builder.Property(rule => rule.LHS).HasMaxLength(500);
            builder.Property(rule => rule.RHS).HasMaxLength(500);
            builder.Property(rule => rule.Id).ValueGeneratedNever();
            builder.Property(rule => rule.RuleName).HasMaxLength(80);
            builder.Property(rule => rule.CreatedBy).HasMaxLength(100);
            builder.Property(rule => rule.LastEditedBy).HasMaxLength(100);
        }
    }
}
