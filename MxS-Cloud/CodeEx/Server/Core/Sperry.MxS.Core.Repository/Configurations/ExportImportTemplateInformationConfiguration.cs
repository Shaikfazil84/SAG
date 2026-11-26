using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Template;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class ExportImportTemplateInformationConfiguration: IEntityTypeConfiguration<ExportImportTemplateInformation>
    {
        public void Configure(EntityTypeBuilder<ExportImportTemplateInformation> builder)
        {
            builder.ToTable("ExportImportTemplateInformation");

            builder.Ignore(item => item.State);

            builder.Property(item => item.ROC).HasMaxLength(50);
            builder.Property(item => item.CreatedBy).HasMaxLength(100);
            builder.Property(item => item.LastEditedBy).HasMaxLength(100);

            builder.HasKey(item => item.Id);
        }
    }
}
