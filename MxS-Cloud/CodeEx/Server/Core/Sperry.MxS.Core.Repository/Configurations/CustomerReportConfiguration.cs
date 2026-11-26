using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.CustomerReport;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class CustomerReportConfiguration : IEntityTypeConfiguration<CustomerReport>
    {
        public void Configure(EntityTypeBuilder<CustomerReport> entity)
        {
            entity.ToTable("CustomerReport");

            entity.Ignore(item => item.State);
            entity.Ignore(item => item.ReportData);
            entity.Ignore(item => item.TemplateName);

            entity.Property(item => item.Id).ValueGeneratedNever();
            entity.Property(item => item.CreatedBy).HasMaxLength(100).IsRequired();
            entity.Property(item => item.LastEditedBy).HasMaxLength(100).IsRequired();
        }
    }
}
