using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class WellInfoConfiguration : IEntityTypeConfiguration<WellInfo>
    {
        public void Configure(EntityTypeBuilder<WellInfo> builder)
        {
            builder.ToTable("WellInfo");
            builder.HasNoKey();
            builder.Property(item => item.Data).IsRequired();
            builder.Property(item => item.WellId).ValueGeneratedNever();
        }
    }

}
