using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class ObservatoryStationConfiguration : IEntityTypeConfiguration<ObservatoryStation>
    {
        public void Configure(EntityTypeBuilder<ObservatoryStation> builder)
        {
            builder.ToTable("ObservatoryStation");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);

            builder.HasIndex(item => item.Name).IsUnique();
            builder.Property(item => item.Id).ValueGeneratedNever();
            builder.Property(item => item.Name).HasMaxLength(500).IsRequired();
        }
    }
}
