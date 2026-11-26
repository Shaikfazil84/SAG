using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class IFR1DepthData
    {
        public double MD { get; set; }

        public double Easting  { get; set; }

        public double Northing { get; set; }

        public double TVD { get; set; }

        public DateTime Date { get; set; }

        public double Inclination { get; set; }

        public double Azimuth { get; set; }

        public double Dec { get; set; }

        public double Dip { get; set; }

        public double Btotal { get; set; }

        public double GridConvergence { get; set; } = 0;
    }
}
