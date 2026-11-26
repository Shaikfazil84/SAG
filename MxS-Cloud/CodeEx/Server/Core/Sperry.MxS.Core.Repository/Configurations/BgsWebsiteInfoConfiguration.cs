using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class BgsWebsiteInfoConfiguration : IEntityTypeConfiguration<BGSWebsiteInfo>
    {
        public void Configure(EntityTypeBuilder<BGSWebsiteInfo> builder)
        {
            builder.ToTable("BgsWebsiteInfo");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);

            builder.Property(item => item.Id).ValueGeneratedNever();
            builder.Property(item => item.SiteStatus).HasMaxLength(20);
            builder.Property(item => item.Websitename).HasMaxLength(50);
        }
    }
}
