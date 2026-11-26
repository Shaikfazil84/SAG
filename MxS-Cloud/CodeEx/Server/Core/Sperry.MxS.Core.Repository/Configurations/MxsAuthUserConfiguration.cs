using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Security;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class MxSAuthUserConfiguration : IEntityTypeConfiguration<MxSAuthUser>
    {
        public void Configure(EntityTypeBuilder<MxSAuthUser> builder)
        {
            builder.ToTable("MxSAuthUser", "Security");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.DisplayName);

            builder.Property(item => item.Id).ValueGeneratedOnAdd();
            builder.Property(item => item.EmailId).HasMaxLength(255);
            builder.Property(item => item.NetworkId).HasMaxLength(255);
            builder.Property(item => item.AuthRole).HasMaxLength(100);
        }
    }
}