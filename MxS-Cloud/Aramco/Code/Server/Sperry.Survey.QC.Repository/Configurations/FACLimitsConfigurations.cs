using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Repository.Configurations
{
    internal class FACLimitsConfigurations : IEntityTypeConfiguration<FACLimits>
    {
        public void Configure(EntityTypeBuilder<FACLimits> builder)
        {
            builder.HasKey(f => f.Id);

            builder.OwnsOne(f => f.AzimuthQCLimits, az =>
            {
                az.Property(t => t.CheckThreshold)
                  .HasColumnName("AzimuthQCLimits_CheckThreshold");
                az.Property(t => t.Threshold)
                  .HasColumnName("AzimuthQCLimits_Threshold");
                az.Property(t => t.Unit)
                  .HasColumnName("AzimuthQCLimits_Unit");
            });

            builder.OwnsOne(f => f.InclinationQCLimits, inc =>
            {
                inc.Property(t => t.CheckThreshold)
                  .HasColumnName("InclinationQCLimits_CheckThreshold");
                inc.Property(t => t.Threshold)
                  .HasColumnName("InclinationQCLimits_Threshold");
                inc.Property(t => t.Unit)
                  .HasColumnName("InclinationQCLimits_Unit");
            });

            builder.OwnsOne(f => f.BTotalQCLimits, bt =>
            {
                bt.Property(t => t.CheckThreshold)
                  .HasColumnName("BTotalQCLimits_CheckThreshold");
                bt.Property(t => t.Threshold)
                  .HasColumnName("BTotalQCLimits_Threshold");
                bt.Property(t => t.Unit)
                  .HasColumnName("BTotalQCLimits_Unit");
            });

            builder.OwnsOne(f => f.GTotalQCLimits, gt =>
            {
                gt.Property(t => t.CheckThreshold)
                  .HasColumnName("GTotalQCLimits_CheckThreshold");
                gt.Property(t => t.Threshold)
                  .HasColumnName("GTotalQCLimits_Threshold");
                gt.Property(t => t.Unit)
                  .HasColumnName("GTotalQCLimits_Unit");
            });

            builder.OwnsOne(f => f.DipQCLimits, dip =>
            {
                dip.Property(t => t.CheckThreshold)
                  .HasColumnName("DipQCLimits_CheckThreshold");
                dip.Property(t => t.Threshold)
                  .HasColumnName("DipQCLimits_Threshold");
                dip.Property(t => t.Unit)
                  .HasColumnName("DipQCLimits_Unit");
            });
        }
    }
}
