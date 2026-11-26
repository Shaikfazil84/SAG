using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Sperry.MxS.Core.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class WellBackupDetailsConfiguration : IEntityTypeConfiguration<WellDetailsBackup>
    {
        public void Configure(EntityTypeBuilder<WellDetailsBackup> builder)
        {
            builder.ToTable("WellDetailsBackup");
            builder.HasKey(w => w.DetailId);
        }
    }
}
