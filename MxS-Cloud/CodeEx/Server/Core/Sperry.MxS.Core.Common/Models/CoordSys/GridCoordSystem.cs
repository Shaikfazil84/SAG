using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.CoordSys
{
    // Proper model in present in CoordSys microservice as this class is used only for transfer
    public class GridCoordSystem
    {
        public MxSUnitSystemEnum UnitSystem { get; set; } = MxSUnitSystemEnum.English;

        public string GridTitle { get; set; }

        public object Customer { get; set; }

        public string LabelLocation { get; set; } = "Country/Area:";

        public bool LocationEnable { get; set; }

        public bool ZoneEnable { get; set; }

        public bool HemiEnable { get; set; }

        public bool CenMeridianEnable { get; set; }

        public string Hemisphere { get; set; } = string.Empty;

        public double CentralMeridian { get; set; }

        public string Description { get; set; }

        public string Source { get; set; }

        public string Projection { get; set; }

        public string Datum { get; set; }

        public string Ellipsoid { get; set; }

        public double FalseEasting { get; set; }

        public double FalseNorthing { get; set; }

        public double LatitudeOrigin { get; set; }

        public double LongitudeOrigin { get; set; }

        public string LatitudeOriginString { get; set; }

        public string LongitudeOriginString { get; set; }

        public double ScaleReduction { get; set; }

        public double EquatorialRadius { get; set; }

        public double PolarRadius { get; set; }

        public double InverseFlattening { get; set; }

        public double EccentricitySquared { get; set; }

    }
}
