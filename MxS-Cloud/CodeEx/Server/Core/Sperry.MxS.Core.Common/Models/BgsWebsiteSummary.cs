using System;

namespace Sperry.MxS.Core.Common.Models
{
    /// <summary>
    /// Credential-free view of a BGS website, safe to return to the browser.
    /// </summary>
    [Serializable]
    public class BgsWebsiteSummary
    {
        public Guid Id { get; set; }

        public string Websitename { get; set; }

        public string Websiteurl { get; set; }

        public string SiteStatus { get; set; }
    }
}
