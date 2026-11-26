using System;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// IfsMwdSurvey - Stores the MWD reference survey data (interpolated at all depths)
    /// with 3D positions computed from MWD inclination and azimuth.
    /// </summary>
    public class IfsMwdSurvey
    {
        public Guid Id { get; set; }

        public Guid SessionId { get; set; }

        public double Depth { get; set; }

        public double Inc { get; set; }

        public double Az { get; set; }

        public double? North { get; set; }

        public double? East { get; set; }

        public double? TVD { get; set; }

        // Dogleg angle (degrees) between this MWD reference station and the
        // previous one used by the position calculation. Null on the anchor row.
        public double? DL { get; set; }

        public IfsSession Session { get; set; }

        public IfsMwdSurvey()
        {
            Id = Guid.NewGuid();
        }
    }
}
