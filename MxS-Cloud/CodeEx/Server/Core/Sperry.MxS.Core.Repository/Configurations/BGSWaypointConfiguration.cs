using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class BGSWaypointConfiguration : IEntityTypeConfiguration<BGSWaypoint>
    {
        public void Configure(EntityTypeBuilder<BGSWaypoint> builder)
        {
            builder.ToTable("BGSWaypoint");

            builder.Ignore(item => item.State);
            builder.Ignore(item => item.RefDip);
            builder.Ignore(item => item.RefBTotal);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);
            builder.Ignore(item => item.RefDeclination);

            builder.Property(bgsWaypoint => bgsWaypoint.Id).ValueGeneratedNever();

            builder.HasOne(item => item.Summary).WithMany(t => t.Waypoints).HasForeignKey(p => p.Summary_Id);
        }
    }
}
