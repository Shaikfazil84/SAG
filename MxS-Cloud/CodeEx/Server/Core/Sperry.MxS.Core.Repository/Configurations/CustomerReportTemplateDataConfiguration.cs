using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.CustomerReport;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class CustomerReportTemplateDataConfiguration : IEntityTypeConfiguration<CustomerReportTemplateData>
    {
        public void Configure(EntityTypeBuilder<CustomerReportTemplateData> entity)
        {
            entity.ToTable("CustomerReportTemplateData");

            entity.Ignore(item => item.State);
            entity.Ignore(item => item.CreatedBy);     
            entity.Ignore(item => item.CreatedTime);
            entity.Ignore(item => item.LastEditedBy);
            entity.Ignore(item => item.LastEditedTime);

            entity.Property(item => item.Data);
            entity.Property(item => item.Id).ValueGeneratedNever();

          
        }
    }
}
