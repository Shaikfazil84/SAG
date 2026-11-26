using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class WaypointConfiguration : IEntityTypeConfiguration<Waypoint>
    {
        public void Configure(EntityTypeBuilder<Waypoint> builder)
        {
            builder.ToTable("Waypoint");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.Btotal);
            builder.Ignore(item => item.ShowEnd);
            builder.Ignore(item => item.IsEndDepthValid);
            builder.Ignore(item => item.MagneticDipAngle);
            builder.Ignore(item => item.IsStartDepthValid);
            builder.Ignore(item => item.MagneticDeclination);
            builder.Ignore(item => item.MagneticFieldStrength);
            builder.Ignore(item => item.IsGeographicLocationInDecimal);
            builder.Ignore(well => well.Dip);

            //builder.HasOne(item => item.Well);
            builder.HasOne(item => item.Well).WithMany(wp => wp.Waypoints).HasForeignKey(fk => fk.WellId);

            builder.Property(item => item.CreatedBy).HasMaxLength(100);
            builder.Property(item => item.LastEditedBy).HasMaxLength(100);
            builder.Property(waypoint => waypoint.Id).ValueGeneratedNever();
        }
    }
}
