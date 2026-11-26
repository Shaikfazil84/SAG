using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    public class IfsWellStatus
    {
        public Guid WellId { get; set; }

        // Maps to Sperry.MxS.Core.Common.Enums.MxSIfsStatus (NA=0, Unapproved=1, Approved=2, Stale=3)
        public int Status { get; set; }
    }
}
