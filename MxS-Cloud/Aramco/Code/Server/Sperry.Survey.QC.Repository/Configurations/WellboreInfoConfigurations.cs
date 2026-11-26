using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Repository.Configurations
{
    internal class WellboreInfoConfigurations : IEntityTypeConfiguration<WellboreInfoTable>
    {
        public void Configure(EntityTypeBuilder<WellboreInfoTable> builder)
        {
            builder.HasKey(w => w.WellboreId);

            builder.Property(w => w.WellId)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(w => w.WellboreId)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(w => w.CustomerName)
                .HasMaxLength(100);

            builder.Property(w => w.Latitude)
                .HasPrecision(9, 6); 

            builder.Property(w => w.Longitude)
                .HasPrecision(9, 6);

            builder.HasMany<WellboreSurveyTable>()
                .WithOne()
                .HasForeignKey(s => s.WellboreId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
