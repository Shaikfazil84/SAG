using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class BGSWaypointsSummaryConfiguration : IEntityTypeConfiguration<BGSWaypointsSummary>
    {
        public  void Configure(EntityTypeBuilder<BGSWaypointsSummary> builder)
        {
            builder.Ignore(item => item.State);
            builder.Ignore(item => item.CreatedBy);
            builder.Ignore(item => item.CreatedTime);
            builder.Ignore(item => item.LastEditedBy);
            builder.Ignore(item => item.LastEditedTime);
           
            builder.Property(item => item.Id).ValueGeneratedNever();
        }
    }
}
