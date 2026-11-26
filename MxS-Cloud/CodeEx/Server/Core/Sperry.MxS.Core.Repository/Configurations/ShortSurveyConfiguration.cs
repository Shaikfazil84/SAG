using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Surveys;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class ShortSurveyConfiguration : IEntityTypeConfiguration<ShortSurvey>
    {
        public void Configure(EntityTypeBuilder<ShortSurvey> builder)
        {
            builder.Ignore(item => item.State);

            builder.Property(item => item.Id).ValueGeneratedNever();

            builder.HasOne(item => item.Run).WithMany(item => item.ShortSurveys).HasForeignKey(item => item.RunId).OnDelete(DeleteBehavior.Cascade);;
        }
    }
}
