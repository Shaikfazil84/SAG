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


    internal class ProcessTableConfigurations : IEntityTypeConfiguration<ProcessConfiguration>
    {
        public void Configure(EntityTypeBuilder<ProcessConfiguration> builder)
        {
            builder.HasKey(p => p.Id);
            builder.OwnsOne(p => p.UsedDeclinationReference, ud =>
            {
                ud.Property(t => t.CheckThreshold)
                  .HasColumnName("UsedDeclinationReference_CheckThreshold");
                ud.Property(t => t.Threshold)
                  .HasColumnName("UsedDeclinationReference_Threshold");
                ud.Property(t => t.Unit)
                  .HasColumnName("UsedDeclinationReference_Unit");
            });

            builder.OwnsOne(p => p.UsedDipReference, ud =>
            {
                ud.Property(t => t.CheckThreshold)
                  .HasColumnName("UsedDipReference_CheckThreshold");
                ud.Property(t => t.Threshold)
                  .HasColumnName("UsedDipReference_Threshold");
                ud.Property(t => t.Unit)
                  .HasColumnName("UsedDipReference_Unit");
            });

            builder.OwnsOne(p => p.UsedMagneticReference, ud =>
            {
                ud.Property(t => t.CheckThreshold)
                  .HasColumnName("UsedMagneticReference_CheckThreshold");
                ud.Property(t => t.Threshold)
                  .HasColumnName("UsedMagneticReference_Threshold");
                ud.Property(t => t.Unit)
                  .HasColumnName("UsedMagneticReference_Unit");
            });

            builder.OwnsOne(p => p.SurveyResolutionDepth, sd =>
            {
                sd.Property(t => t.CheckThreshold)
                  .HasColumnName("SurveyResolutionDepth_CheckThreshold");
                sd.Property(t => t.Threshold)
                  .HasColumnName("SurveyResolutionDepth_Threshold");
                sd.Property(t => t.Unit)
                  .HasColumnName("SurveyResolutionDepth_Unit");
            });

            builder.OwnsOne(p => p.CheckGravityRange, cg =>
            {
                cg.Property(r => r.CheckRangeLimits)
                  .HasColumnName("CheckGravityRange_CheckRangeLimits");
                cg.Property(r => r.LowLimit)
                  .HasColumnName("CheckGravityRange_LowLimit");
                cg.Property(r => r.HighLimit)
                  .HasColumnName("CheckGravityRange_HighLimit");
                cg.Property(r => r.Unit)
                  .HasColumnName("CheckGravityRange_Unit");
            });

            builder.OwnsOne(p => p.CheckGravityReferenceRange, cgr =>
            {
                cgr.Property(r => r.CheckRangeLimits)
                  .HasColumnName("CheckGravityReferenceRange_CheckRangeLimits");
                cgr.Property(r => r.LowLimit)
                  .HasColumnName("CheckGravityReferenceRange_LowLimit");
                cgr.Property(r => r.HighLimit)
                  .HasColumnName("CheckGravityReferenceRange_HighLimit");
                cgr.Property(r => r.Unit)
                  .HasColumnName("CheckGravityReferenceRange_Unit");
            });

            builder.OwnsOne(p => p.CheckMagneticRange, cm =>
            {
                cm.Property(r => r.CheckRangeLimits)
                  .HasColumnName("CheckMagneticRange_CheckRangeLimits");
                cm.Property(r => r.LowLimit)
                  .HasColumnName("CheckMagneticRange_LowLimit");
                cm.Property(r => r.HighLimit)
                  .HasColumnName("CheckMagneticRange_HighLimit");
                cm.Property(r => r.Unit)
                  .HasColumnName("CheckMagneticRange_Unit");
            });

            builder.OwnsOne(p => p.CheckMagneticReferenceRange, cmr =>
            {
                cmr.Property(r => r.CheckRangeLimits)
                  .HasColumnName("CheckMagneticReferenceRange_CheckRangeLimits");
                cmr.Property(r => r.LowLimit)
                  .HasColumnName("CheckMagneticReferenceRange_LowLimit");
                cmr.Property(r => r.HighLimit)
                  .HasColumnName("CheckMagneticReferenceRange_HighLimit");
                cmr.Property(r => r.Unit)
                  .HasColumnName("CheckMagneticReferenceRange_Unit");
            });
        }
    }
}
