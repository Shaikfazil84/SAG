using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.CustomerReport;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class CustomerImagesConfiguration : IEntityTypeConfiguration<CustomerImages>
    {
        public void Configure(EntityTypeBuilder<CustomerImages> entity)
        {
            entity.ToTable("CustomerImages");

            entity.Ignore(e => e.CreatedBy);
            entity.Ignore(e => e.CreatedTime);
            entity.Ignore(item => item.State);
            entity.Ignore(e => e.LastEditedBy);
            entity.Ignore(e => e.LastEditedTime);

            entity.Property(e => e.Data).IsRequired();
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.FileName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.ContentType).HasMaxLength(10).IsRequired();
        }
    }
}
