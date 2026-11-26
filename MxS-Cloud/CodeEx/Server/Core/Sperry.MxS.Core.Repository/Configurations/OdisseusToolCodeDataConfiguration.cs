using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Odisseus;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class OdisseusToolCodeDataConfiguration : IEntityTypeConfiguration<OdisseusToolCodeData>
    {
        public void Configure(EntityTypeBuilder<OdisseusToolCodeData> builder)
        {
            builder.ToTable("OdisseusToolCodeData");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);

            builder.Property(item => item.Data).IsRequired();
            builder.Property(item => item.Id).ValueGeneratedNever();
        }
    }
}
