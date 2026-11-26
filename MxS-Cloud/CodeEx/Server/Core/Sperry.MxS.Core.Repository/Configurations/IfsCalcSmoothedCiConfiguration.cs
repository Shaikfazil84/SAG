using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Ifs;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class IfsCalcSmoothedCiConfiguration : IEntityTypeConfiguration<IfsCalcSmoothedCi>
    {
        public void Configure(EntityTypeBuilder<IfsCalcSmoothedCi> builder)
        {
            builder.ToTable("IfsCalcSmoothedCi");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            builder.Property(e => e.SessionId)
                .IsRequired();

            builder.Property(e => e.Depth)
                .IsRequired();

            builder.HasOne(e => e.Session)
                .WithMany()
                .HasForeignKey(e => e.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => e.SessionId)
                .HasDatabaseName("IX_IfsCalcSmoothedCi_SessionId");
        }
    }
}
