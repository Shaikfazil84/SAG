using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Ifs;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class IfsFinalSurveyConfiguration : IEntityTypeConfiguration<IfsFinalSurvey>
    {
        public void Configure(EntityTypeBuilder<IfsFinalSurvey> builder)
        {
            builder.ToTable("IfsFinalSurvey");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            builder.Property(e => e.SessionId)
                .IsRequired();

            builder.Property(e => e.Depth)
                .IsRequired();

            builder.Property(e => e.IncFinal)
                .IsRequired();

            builder.Property(e => e.IsMwdStation)
                .IsRequired()
                .HasDefaultValue(false);

            builder.HasOne(e => e.Session)
                .WithMany()
                .HasForeignKey(e => e.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => e.SessionId);
        }
    }
}
