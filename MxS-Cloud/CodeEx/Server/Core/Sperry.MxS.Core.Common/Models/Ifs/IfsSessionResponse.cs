using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Response returned after creating an IFS session (before calculation).
    /// Contains the resolved IDs for the session, well, and run.
    /// </summary>
    public class IfsSessionResponse
    {
        public Guid SessionId { get; set; }
        public Guid WellId { get; set; }
        public Guid RunId { get; set; }
    }
}
