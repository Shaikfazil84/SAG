using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Odisseus;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class OdisseusToolCodeConfiguration : IEntityTypeConfiguration<OdisseusToolCode>
    {
        public void Configure(EntityTypeBuilder<OdisseusToolCode> builder)
        {
            builder.ToTable("OdisseusToolCode");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.FilePath);

            builder.Property(item => item.Id).ValueGeneratedNever();
            builder.Property(item => item.FileName).HasMaxLength(500).IsRequired();
            builder.Property(item => item.CreatedBy).HasMaxLength(100).IsRequired();
            builder.Property(item => item.LastEditedBy).HasMaxLength(100).IsRequired();
        }
    }
}
