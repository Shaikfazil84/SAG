using System;

namespace Sperry.MxS.Core.Common.Requests
{
    /// <summary>
    /// Identifies a stored BGS website. Credentials are resolved server-side and never travel in the request.
    /// </summary>
    [Serializable]
    public class BgsWebsiteRequest
    {
        /// <summary>
        /// Null or empty means the currently active BGS website is used.
        /// </summary>
        public Guid? WebsiteId { get; set; }
    }
}
