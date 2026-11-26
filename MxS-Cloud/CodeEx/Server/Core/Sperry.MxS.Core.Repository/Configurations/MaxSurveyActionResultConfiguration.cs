using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.ASA;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class MaxSurveyActionResultConfiguration : IEntityTypeConfiguration<MaxSurveyActionResult>
    {
        public void Configure(EntityTypeBuilder<MaxSurveyActionResult> builder)
        {
            builder.ToTable("MaxSurveyActionResult");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);

            builder.Property(item => item.Id).ValueGeneratedNever();
            builder.Property(item => item.ActionName).HasMaxLength(50);
            builder.HasOne(item => item.MaxSurveyRuleSetResponse).WithMany(item => item.ActionResults).HasForeignKey(item => item.MaxSurveyRuleSetResponseId).OnDelete(DeleteBehavior.Cascade);;

        }
    }
}
