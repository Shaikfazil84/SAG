using System;

namespace Sperry.MxS.Core.Common.Models.Webhook
{
    public class WebhookReconcileRequest
    {
        public Guid ProviderId { get; set; }

        public DateTime SinceUtc { get; set; }

        /// <summary>Null reconciles every active mapping under the provider.</summary>
        public Guid? WellMappingId { get; set; }
    }
}
