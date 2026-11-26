using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class HypercubeWebsiteInfoConfiguration : IEntityTypeConfiguration<HypercubeWebsiteInfo>
    {
        public void Configure(EntityTypeBuilder<HypercubeWebsiteInfo> builder)
        {
            builder.ToTable("HypercubeWebsiteInfo");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);

            builder.Property(item => item.Id).ValueGeneratedNever();
        }
    }
}
