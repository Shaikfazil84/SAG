using System;

namespace Sperry.MxS.Core.Common.Models.Webhook
{
    public class WebhookWellMapping
    {
        public Guid Id { get; set; }

        public Guid ProviderId { get; set; }

        /// <summary>
        /// The external provider's well identifier (e.g. Erdos ToolHub well UUID).
        /// </summary>
        public string ExternalWellId { get; set; }

        /// <summary>
        /// The provider's wellbore identifier, captured from the first survey payload. Trajectory point
        /// uploads are addressed per wellbore, and MaxSurvey has no wellbore of its own to map onto.
        /// </summary>
        public string ExternalWellboreId { get; set; }

        /// <summary>
        /// Our MaxSurvey internal well Id.
        /// </summary>
        public Guid InternalWellId { get; set; }

        public string DepthUnit { get; set; }

        public bool IsActive { get; set; }

        public WebhookProvider Provider { get; set; }

        public WebhookWellMapping()
        {
            Id = Guid.NewGuid();
            IsActive = true;
        }
    }
}
