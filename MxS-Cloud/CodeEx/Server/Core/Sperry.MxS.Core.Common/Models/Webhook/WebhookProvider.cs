using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sperry.MxS.Core.Common.Models.Webhook
{
    public class WebhookProvider
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        /// <summary>
        /// Short code used in webhook URL path, e.g. "erdos" → /api/webhook/erdos
        /// </summary>
        public string Code { get; set; }

        public string BaseApiUrl { get; set; }

        public string ApiKey { get; set; }

        public string SigningSecret { get; set; }

        /// <summary>
        /// URL pattern for pushing corrections, e.g. /api/v1/wells/{wellId}/surveys/{surveyId}/corrections
        /// </summary>
        public string CorrectionEndpointPattern { get; set; }

        public string SchemaVersion { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        // Set when the secrets are stripped for the admin UI, so it can show whether a value is on file
        // without ever sending the value itself.
        [NotMapped]
        public bool HasApiKey { get; set; }

        [NotMapped]
        public bool HasSigningSecret { get; set; }

        public WebhookProvider()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            IsActive = true;
            SchemaVersion = "1.1";
        }
    }
}
