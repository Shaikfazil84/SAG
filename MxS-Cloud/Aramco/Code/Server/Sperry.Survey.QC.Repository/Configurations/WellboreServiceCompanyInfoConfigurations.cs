using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.Survey.QC.Common.Models;

namespace Sperry.Survey.QC.Repository.Configurations
{
    internal class WellboreServiceCompanyInfoConfigurations : IEntityTypeConfiguration<WellboreServiceCompanyInfoTable>
    {
        public void Configure(EntityTypeBuilder<WellboreServiceCompanyInfoTable> builder)
        {
            builder.HasKey(s => s.Id);
            builder.Property(s => s.WellboreInfoId).IsRequired();
        }

    }
}
