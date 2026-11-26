using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Security;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class AdminUserConfiguration : IEntityTypeConfiguration<AdminUser>
    {
        public void Configure(EntityTypeBuilder<AdminUser> builder)
        {
            builder.ToTable("AdminUser", "Security");

            builder.Ignore(item => item.State);

            builder.Property(item => item.Id).ValueGeneratedOnAdd();
        }
    }
}
