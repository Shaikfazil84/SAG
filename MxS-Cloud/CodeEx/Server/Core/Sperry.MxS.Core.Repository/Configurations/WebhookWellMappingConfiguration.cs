using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Webhook;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class WebhookWellMappingConfiguration : IEntityTypeConfiguration<WebhookWellMapping>
    {
        public void Configure(EntityTypeBuilder<WebhookWellMapping> builder)
        {
            builder.ToTable("WebhookWellMapping");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ExternalWellId).IsRequired().HasMaxLength(200);
            builder.Property(e => e.ExternalWellboreId).HasMaxLength(200);
            builder.Property(e => e.DepthUnit).HasMaxLength(20);
            builder.HasIndex(e => new { e.ProviderId, e.ExternalWellId }).IsUnique();
            builder.HasOne(e => e.Provider).WithMany().HasForeignKey(e => e.ProviderId);
        }
    }
}
