using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// IfsFinalSurvey - Stores the final merged IFS survey output rows
    /// (MWD stations + smoothed CI with 3D positions).
    /// </summary>
    public class IfsFinalSurvey
    {
        public Guid Id { get; set; }

        public Guid SessionId { get; set; }

        public double Depth { get; set; }

        public double IncFinal { get; set; }

        public double? AzFinal { get; set; }

        public double? North { get; set; }

        public double? East { get; set; }

        public double? TVD { get; set; }

        // Dogleg angle (degrees) between this station and the previous station
        // used by the position calculation. Null on the anchor / skipped rows.
        public double? DL { get; set; }

        public bool IsMwdStation { get; set; }

        public IfsSession Session { get; set; }

        public IfsFinalSurvey()
        {
            Id = Guid.NewGuid();
        }
    }
}
