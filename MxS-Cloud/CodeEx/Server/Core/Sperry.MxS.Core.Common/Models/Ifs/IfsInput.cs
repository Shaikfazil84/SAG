using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// IfsInput - Child table storing CI data rows for an IFS session.
    /// MWD data (Azimuth, Depth, Inclination) is now sourced from the RawSurvey table.
    /// </summary>
    public class IfsInput
    {
        public Guid Id { get; set; }

        public Guid SessionId { get; set; }

        public double Depth { get; set; }

        public double Inc { get; set; }

        public double? Az { get; set; }

        /// <summary>
        /// Time & Date from the InSite record. Used with Depth for duplicate detection
        /// (same logic as MaxSurvey survey duplicate handling).
        /// </summary>
        public DateTime? DateTime { get; set; }

        /// <summary>
        /// User-controlled flag. When false, the row is excluded from IFS processing
        /// but is still displayed in the Inputs grid so the operator can re-enable it.
        /// Defaults to true for backwards compatibility and for newly-uploaded rows.
        /// </summary>
        public bool Enabled { get; set; } = true;

        public IfsSession Session { get; set; }

        public IfsInput()
        {
            Id = Guid.NewGuid();
        }
    }
}
