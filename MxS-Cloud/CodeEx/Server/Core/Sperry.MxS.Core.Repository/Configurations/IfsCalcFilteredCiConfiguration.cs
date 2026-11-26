using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Ifs;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class IfsCalcFilteredCiConfiguration : IEntityTypeConfiguration<IfsCalcFilteredCi>
    {
        public void Configure(EntityTypeBuilder<IfsCalcFilteredCi> builder)
        {
            builder.ToTable("IfsCalcFilteredCi");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            builder.Property(e => e.SessionId)
                .IsRequired();

            builder.Property(e => e.Depth)
                .IsRequired();

            builder.Property(e => e.Inc)
                .IsRequired();

            builder.HasOne(e => e.Session)
                .WithMany()
                .HasForeignKey(e => e.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => e.SessionId)
                .HasDatabaseName("IX_IfsCalcFilteredCi_SessionId");
        }
    }
}
