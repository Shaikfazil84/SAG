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
    public class WellBackupConfiguration : IEntityTypeConfiguration<WellBackup>
    {
        public void Configure(EntityTypeBuilder<WellBackup> builder)
        {
            builder.ToTable("WellBackup");
            builder.HasKey(w => w.WellId);

            builder.HasMany(w => w.Wells).WithOne().HasForeignKey(w => w.WellId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
