using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.CoordSys.Common.Helpers;
using Sperry.MxS.CoordSys.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.CoordSys
{
    public class GridCoordSystem
    {
        private string _gridString = "";

        public MxSUnitSystemEnum UnitSystem { get; set; } = MxSUnitSystemEnum.English;

        public string GridTitle
        {
            get { return "Grid coordinate system: " + _gridString; }
        }

        public string GridString { set => _gridString = value; }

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

        private double _falseEasting;
        public double FalseEasting
        {
            get
            {
                return UnitConverter.Convert(MxSUnitSystemEnum.Metric, UnitSystem, _falseEasting, MxSFormatType.MeasuredDepthDistance);
            }
            set
            {
                if (_falseEasting != value)
                {
                    _falseEasting = value;

                }
            }
        }

        private double _falseNorthing;
        public double FalseNorthing
        {
            get
            {
                return UnitConverter.Convert(MxSUnitSystemEnum.Metric, UnitSystem, _falseNorthing, MxSFormatType.MeasuredDepthDistance);
            }
            set
            {
                if (_falseNorthing != value)
                {
                    _falseNorthing = value;

                }
            }
        }

        private double _latitudeOrigin;
        public double LatitudeOrigin
        {
            get { return _latitudeOrigin; }
            set
            {
                if (_latitudeOrigin != value)
                {
                    _latitudeOrigin = value;

                    LatitudeOriginString = CoordSysHelper.ToGeoLatitudeString(_latitudeOrigin, false);
                }
            }
        }

        private double _longitudeOrigin;
        public double LongitudeOrigin
        {
            get { return _longitudeOrigin; }
            set
            {
                if (_longitudeOrigin != value)
                {
                    _longitudeOrigin = value;

                    LongitudeOriginString = CoordSysHelper.ToGeoLongitudeString(_longitudeOrigin, false);
                }
            }
        }

        private string _latitudeOriginString;
        public string LatitudeOriginString
        {
            get { return _latitudeOriginString; }
            set
            {
                if (_latitudeOriginString != value)
                {
                    _latitudeOriginString = value;

                }
            }
        }

        private string _longitudeOriginString;
        public string LongitudeOriginString
        {
            get { return _longitudeOriginString; }
            set
            {
                if (_longitudeOriginString != value)
                {
                    _longitudeOriginString = value;

                }
            }
        }

        public double ScaleReduction { get; set; }

        private double _equatorialRadius;
        public double EquatorialRadius
        {
            get
            {
                return UnitConverter.Convert(MxSUnitSystemEnum.Metric, UnitSystem, _equatorialRadius,
                    MxSFormatType.MeasuredDepthDistance);
            }
            set
            {
                if (_equatorialRadius != value)
                {
                    _equatorialRadius = value;

                }
            }
        }

        private double _polarRadius;
        public double PolarRadius
        {
            get
            {
                return UnitConverter.Convert(MxSUnitSystemEnum.Metric, UnitSystem, _polarRadius, MxSFormatType.MeasuredDepthDistance);
            }
            set
            {
                if (_polarRadius != value)
                {
                    _polarRadius = value;

                }
            }
        }

        public double InverseFlattening { get; set; }

        public double EccentricitySquared { get; set; }

        //public KeyValuePair<string, int> CurrentHemisphere { get; set; }

        //public string this[string columnName]
        //{
        //    get
        //    {
        //        switch (columnName)
        //        {
        //            case "CentralMeridian":
        //                return CheckCentralMeridian();
        //            default:
        //                return null;
        //        }
        //    }
        //}
    }
}
