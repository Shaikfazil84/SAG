using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Odisseus;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class OdisseusToolCodeSectionConfiguration : IEntityTypeConfiguration<OdisseusToolCodeSection>
    {
        public void Configure(EntityTypeBuilder<OdisseusToolCodeSection> builder)
        {
            builder.ToTable("OdisseusToolCodeSection");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.ShowEnd);
            builder.Ignore(item => item.IsEndDepthValid);
            builder.Ignore(item => item.IsStartDepthValid);
            builder.Ignore(item => item.IsEndDepthEnabled);

            builder.Property(item => item.Customer).HasMaxLength(500).IsRequired();
            builder.Property(item => item.LastEditedBy).HasMaxLength(100).IsRequired();
            builder.Property(item => item.CreatedBy).HasMaxLength(100).IsRequired();
            builder.Property(item => item.OdisseusToolCodeParamsId).IsRequired();
            builder.Property(item => item.Id).ValueGeneratedNever();
        }
    }
}
