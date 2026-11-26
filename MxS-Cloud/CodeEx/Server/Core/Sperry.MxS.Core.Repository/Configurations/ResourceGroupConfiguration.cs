using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Security;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class ResourceGroupConfiguration : IEntityTypeConfiguration<ResourceGroup>
    {
        public void Configure(EntityTypeBuilder<ResourceGroup> builder)
        {
            builder.ToTable("ResourceGroup", "Security");

            builder.Ignore(item => item.State);

            builder.Property(item => item.Id).ValueGeneratedOnAdd();
        }
    }
}
