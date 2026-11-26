using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Webhook;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class WebhookProviderConfiguration : IEntityTypeConfiguration<WebhookProvider>
    {
        public void Configure(EntityTypeBuilder<WebhookProvider> builder)
        {
            builder.ToTable("WebhookProvider");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
            builder.Property(e => e.Code).IsRequired().HasMaxLength(50);
            builder.HasIndex(e => e.Code).IsUnique();
            builder.Property(e => e.BaseApiUrl).HasMaxLength(500);
            builder.Property(e => e.ApiKey).HasMaxLength(500);
            builder.Property(e => e.SigningSecret).HasMaxLength(500);
            builder.Property(e => e.CorrectionEndpointPattern).HasMaxLength(500);
            builder.Property(e => e.SchemaVersion).HasMaxLength(10);
        }
    }
}
