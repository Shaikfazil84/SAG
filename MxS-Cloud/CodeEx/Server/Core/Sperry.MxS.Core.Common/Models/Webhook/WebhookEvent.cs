using System;

namespace Sperry.MxS.Core.Common.Models.Webhook
{
    public class WebhookEvent
    {
        public Guid Id { get; set; }

        public Guid ProviderId { get; set; }

        /// <summary>
        /// The event id from the provider's payload — used for deduplication.
        /// </summary>
        public string ExternalEventId { get; set; }

        public string EventType { get; set; }

        public string ExternalSurveyId { get; set; }

        public string ExternalWellId { get; set; }

        /// <summary>
        /// Our internal survey Id after mapping/saving. Null if not yet processed.
        /// </summary>
        public Guid? InternalSurveyId { get; set; }

        public Guid? InternalWellId { get; set; }

        public string RawPayload { get; set; }

        public WebhookEventStatus Status { get; set; }

        public DateTime ReceivedAt { get; set; }

        public DateTime? ProcessedAt { get; set; }

        public DateTime? CorrectionPushedAt { get; set; }

        public string ErrorMessage { get; set; }

        public WebhookProvider Provider { get; set; }

        public WebhookEvent()
        {
            Id = Guid.NewGuid();
            ReceivedAt = DateTime.UtcNow;
            Status = WebhookEventStatus.Received;
        }
    }

    public enum WebhookEventStatus
    {
        Received = 0,
        Processed = 1,
        CorrectionPushed = 2,
        Failed = 3,
        Skipped = 4
    }
}
