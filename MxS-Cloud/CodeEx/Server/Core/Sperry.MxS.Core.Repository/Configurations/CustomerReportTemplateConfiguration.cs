using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.CustomerReport;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class CustomerReportTemplateConfiguration : IEntityTypeConfiguration<CustomerReportTemplate>
    {
        public void Configure(EntityTypeBuilder<CustomerReportTemplate> entity)
        {
            entity.ToTable("CustomerReportTemplate");

            entity.Ignore(item => item.State);
            entity.Ignore(item => item.Index);
            entity.Ignore(item => item.ReportType);
            entity.Ignore(item => item.TemplateFile); 

            entity.Property(item => item.CreatedBy).HasMaxLength(100).IsRequired();
            entity.Property(item => item.TemplateType).HasMaxLength(100).IsRequired();
            entity.Property(item => item.LastEditedBy).HasMaxLength(100).IsRequired();
            entity.Property(item => item.TemplateName).HasMaxLength(500).IsRequired();

        }
    }
}
