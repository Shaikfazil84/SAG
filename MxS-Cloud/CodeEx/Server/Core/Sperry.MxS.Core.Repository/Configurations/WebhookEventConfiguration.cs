using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sperry.MxS.Core.Common.Models.Webhook;

namespace Sperry.MxS.Core.Repository.Configurations
{
    public class WebhookEventConfiguration : IEntityTypeConfiguration<WebhookEvent>
    {
        public void Configure(EntityTypeBuilder<WebhookEvent> builder)
        {
            builder.ToTable("WebhookEvent");
            builder.HasKey(e => e.Id);
            builder.Property(e => e.ExternalEventId).IsRequired().HasMaxLength(200);
            builder.Property(e => e.EventType).IsRequired().HasMaxLength(100);
            builder.Property(e => e.ExternalSurveyId).HasMaxLength(200);
            builder.Property(e => e.ExternalWellId).HasMaxLength(200);
            builder.Property(e => e.ErrorMessage).HasMaxLength(2000);
            builder.HasIndex(e => new { e.ProviderId, e.ExternalEventId }).IsUnique();
            builder.HasIndex(e => e.InternalSurveyId);
            builder.HasOne(e => e.Provider).WithMany().HasForeignKey(e => e.ProviderId);
        }
    }
}
