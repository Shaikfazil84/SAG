namespace Sperry.MxS.Core.Common.Models.Webhook
{
    /// <summary>
    /// Lightweight well info returned by an external provider's (e.g. ToolHub) GET /wells endpoint,
    /// used to populate the well-mapping picker in the admin UI.
    /// </summary>
    public class ProviderWellInfo
    {
        public string ExternalId { get; set; }

        public string Name { get; set; }
    }
}
