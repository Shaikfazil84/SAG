using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Models.Webhook
{
    /// <summary>
    /// Summary returned after reconciling a provider's mapped wells against its Customer API
    /// (pulls surveys + continuous measurements directly, bypassing missed/unsent webhooks).
    /// </summary>
    public class WebhookReconcileResult
    {
        public int WellsProcessed { get; set; }

        public int SurveysReconciled { get; set; }

        public int MeasurementsReconciled { get; set; }

        public List<string> Errors { get; set; } = new List<string>();
    }
}
