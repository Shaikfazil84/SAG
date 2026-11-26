using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Ifs;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class IfsInputConfiguration : IEntityTypeConfiguration<IfsInput>
    {
        public void Configure(EntityTypeBuilder<IfsInput> builder)
        {
            builder.ToTable("IfsInput");

            builder.HasKey(e => e.Id);

            builder.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            builder.Property(e => e.SessionId)
                .IsRequired();

            builder.Property(e => e.Depth)
                .IsRequired();

            builder.Property(e => e.Inc)
                .IsRequired();

            builder.Property(e => e.Enabled)
                .IsRequired()
                .HasDefaultValue(true)
                .ValueGeneratedNever();

            builder.Property(e => e.DateTime)
                .IsRequired(false);

            builder.HasOne(e => e.Session)
                .WithMany()
                .HasForeignKey(e => e.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(e => e.SessionId)
                .HasDatabaseName("IX_IfsInput_SessionId");
        }
    }
}
