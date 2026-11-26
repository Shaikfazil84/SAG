using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Identifies an IFS session that was auto-staled (well + session) so callers can
    /// broadcast the change to connected clients.
    /// </summary>
    public class IfsStaleInfo
    {
        public Guid WellId { get; set; }

        public Guid SessionId { get; set; }
    }
}
