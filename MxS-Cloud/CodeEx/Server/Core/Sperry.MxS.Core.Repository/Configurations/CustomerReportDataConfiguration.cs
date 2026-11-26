using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.CustomerReport;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class CustomerReportDataConfiguration : IEntityTypeConfiguration<CustomerReportData>
    {
        public void Configure(EntityTypeBuilder<CustomerReportData> entity)
        {
            entity.ToTable("CustomerReportData");

            entity.Ignore(item => item.CreatedBy);
            entity.Ignore(item => item.CreatedTime);
            entity.Ignore(item => item.State);
            entity.Ignore(item => item.LastEditedBy);
            entity.Ignore(item => item.LastEditedTime);

            entity.Property(item => item.Id).ValueGeneratedNever();
        }
    }
}
