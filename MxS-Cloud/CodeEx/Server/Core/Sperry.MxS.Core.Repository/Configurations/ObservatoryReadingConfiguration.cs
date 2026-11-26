using DocumentFormat.OpenXml.Vml.Office;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class ObservatoryReadingConfiguration : IEntityTypeConfiguration<ObservatoryReading>
    {
        public void Configure(EntityTypeBuilder<ObservatoryReading> builder)
        {
            builder.ToTable("ObservatoryReading");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);

            builder.Property(observatory => observatory.Id).ValueGeneratedNever();
        }
    }
}
