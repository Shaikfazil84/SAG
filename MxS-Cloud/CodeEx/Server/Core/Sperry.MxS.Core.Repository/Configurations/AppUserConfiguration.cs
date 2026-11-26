using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Security;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            builder.ToTable("AppUser", "Security");

            builder.Ignore(item => item.State);

            builder.Property(appuser => appuser.Id).ValueGeneratedOnAdd();
        }
    }
}
