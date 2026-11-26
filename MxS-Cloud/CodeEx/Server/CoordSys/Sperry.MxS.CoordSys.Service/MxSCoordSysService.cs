using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.MxS.CoordSys.Common.Constants;
using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.CoordSys.Common.Helpers;
using Sperry.MxS.CoordSys.Common.Interfaces;
using Sperry.MxS.CoordSys.Common.Interfaces.Services;
using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.CoordSys;
using Sperry.MxS.CoordSys.Common.Models.Results;
using Sperry.MxS.CoordSys.Infrastructure.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Sperry.MxS.CoordSys.Service
{
    public class MxSCoordSysService : IMxsCoordSysService
    {
        private readonly IMxSWellService _wellService;
        private readonly IMxSCoordService _coordService;
        private readonly ILogger _logger;

        public MxSCoordSysService(IMxSCoordService coordService, IMxSWellService wellService, ILoggerFactory loggerFactory)
        {
            _coordService = coordService;
            _wellService = wellService;
            _logger = loggerFactory.CreateLogger<IMxsCoordSysService>();
        }

        public ResultObject<Waypoint> CalculateMFMValues(string accessToken, Waypoint waypoint)
        {
            ResultObject<Waypoint> result = new ResultObject<Waypoint>();
            if (waypoint != null)
            {
                _logger.LogCritical($"CalculateMFMValues - WellId  - {waypoint?.WellId} ");
                byte[] compressedWell = _wellService.GetWell(accessToken, waypoint.WellId).Data;
                _logger.LogCritical($"CalculateMFMValues - compressedWell  - {compressedWell != null} ");

                if (compressedWell != null)
                {
                    Well well = GZipCompression.DecompressAndDeserialize<Well>(compressedWell);
                    _logger.LogCritical($"CalculateMFMValues - DecompressedWell  - {well != null} ");
                    if (well != null)
                    {
                        double tvd = 0.0;
                        if (waypoint.Type == MxSWaypointType.MFM)
                        {
                            tvd = waypoint.Elevation;
                        }
                        else
                        {
                            tvd = waypoint.VerticalDepth;
                        }

                        BasicCoordInput bsi = new BasicCoordInput(well.ProjectionGridSystem, waypoint.Latitude, waypoint.Longitude);
                        Coordinate2D c2d = _coordService.CalculateMapCoordinates(bsi);
                        // AFTER - Early validation with clear user message
                        if (String.IsNullOrEmpty(waypoint.MagneticModel))
                        {
                            //result.AddError("Invalid ProjectionGridSystem or MagneticModel");
                            return result;
                        }

                        var coordSysPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "MxSMagneticModels\\");
                        var magneticModelPath = System.IO.Path.Combine(coordSysPath, $"{waypoint.MagneticModel}.DAT");
                        bool magneticModelFileExists = System.IO.File.Exists(magneticModelPath);
                        var clientAci = new AdvancedCoordInput(well.ProjectionGridSystem, waypoint.MagneticModel, waypoint.CalculatedDate, -1 * tvd * MxSConstant.FEETTOMETRIC, waypoint.Latitude, waypoint.Longitude, c2d.Lat, c2d.Lng);
                        MagCoordResults magR = _coordService.CalculateMagneticParameters(clientAci);
                        _logger.LogCritical($"CalculateMFMValues - MagCoordResults  - {magR != null} ");
                        if (magR != null)
                        {
                            waypoint.BGGMBTotal = magR.MagFieldStrength;
                            waypoint.BGGMDip = magR.MagDip;
                            waypoint.BGGMDeclination = magR.MagDeclination;
                            waypoint.GridConvergence = magR.Convergence;
                            waypoint.CalculateTotalCorrection(well.NorthReference);

                            // Add warning message if magnetic model file was not found
                            if (!magneticModelFileExists)
                            {
                                result.AddMessage($"Warning: Magnetic model file '{waypoint.MagneticModel}.DAT' not found. Magnetic calculations were skipped. GridConvergence has been calculated successfully.");
                            }
                        }

                    }
                }
            }
            result.Data = waypoint;
            return result;
        }

        public ResultObject<Waypoint> CalculateGridConvergence(string accessToken, Waypoint waypoint)
        {
            ResultObject<Waypoint> result = new ResultObject<Waypoint>();
            if (waypoint != null)
            {
                byte[] compressedWell = _wellService.GetWell(accessToken, waypoint.WellId).Data;
                Well well = GZipCompression.DecompressAndDeserialize<Well>(compressedWell);
                if (well != null && !string.IsNullOrWhiteSpace(well.ProjectionGridSystem))
                {
                    BasicCoordInput bsi = new BasicCoordInput(well.ProjectionGridSystem, waypoint.Latitude, waypoint.Longitude);
                    double gridConvergence = _coordService.CalculateGridConvergence(bsi);
                    waypoint.GridConvergence = ExtendHelper.Radian2Degree(gridConvergence);
                    waypoint.CalculateTotalCorrection(well.NorthReference);
                }
            }
            result.Data = waypoint;
            return result;
        }

        public ResultObject<CalcMagValues> CalculateMagValues(CalcMagValues magValues)
        {
            ResultObject<CalcMagValues> result = new ResultObject<CalcMagValues>();

            if (string.IsNullOrWhiteSpace(magValues.ProjectionGridSystem) || string.IsNullOrWhiteSpace(magValues.MagneticModel))
            {
                //result.AddError("Invalid ProjectionGridSystem or MagneticModel");
                return result;
            }

            if (ValidateNorthingEasting(magValues) && ValidateDateTime(magValues.MagneticCalcDate))
            {
                var clientAci = new AdvancedCoordInput(magValues.ProjectionGridSystem, magValues.MagneticModel, magValues.MagneticCalcDate, -magValues.Elevation * MxSConstant.FEETTOMETRIC, magValues.Latitude, magValues.Longitude, magValues.Northing, magValues.Easting);
                MagCoordResults magR = _coordService.CalculateMagneticParameters(clientAci);
                magValues.MagneticFieldStrength = magR.MagFieldStrength;
                magValues.MagneticDipAngle = Math.Round(magR.MagDip, 3, MidpointRounding.AwayFromZero);
                magValues.MagneticDeclination = Math.Round(magR.MagDeclination, 3, MidpointRounding.AwayFromZero);
                magValues.MagneticValuesNeedsUpdating = false;
            }
            result.Data = magValues;
            return result;
        }

        public ResultObject<GridCoordSystem> GetCoordSysString(string zoneId)
        {
            _logger.LogCritical("GetCoordSysString called");
            ResultObject<GridCoordSystem> result = new ResultObject<GridCoordSystem>();
            result.Data = SetGridSystem(zoneId);
            return result;
        }

        public CoordResults CalculateCoordinateParameters(BasicCoordInput para)
        {
            return _coordService.CalculateCoordinateParameters(para);
        }

        public ResultObject<Coordinates> GetCoordinates(Coordinates coordinates)
        {
            ResultObject<Coordinates> result = new ResultObject<Coordinates>();
            if (coordinates != null)
            {
                if (coordinates.CoordinateType == MxSCoordinateType.Cartesian)
                {
                    CoordinateMapToGeo(coordinates);
                }
                else
                {
                    CoordinateGeoToMap(coordinates);
                }
                result.Data = coordinates;
            }
            else
            {
                result.AddError("coordinates object is null");
            }
            return result;
        }

        public ResultObject<Coordinate2D> CalculateMapCoordinates(BasicCoordInput basicCoordInput)
        {
            if (basicCoordInput != null)
            {
                Coordinate2D c2d = _coordService.CalculateMapCoordinates(basicCoordInput);

                if (c2d != null)
                {
                    return new ResultObject<Coordinate2D>() { Data = c2d };
                }
            }
            return null;
        }

        public ResultObject<CalcMagValues> CalculateMagneticParameters(AdvancedCoordInput advancedCoordInput)
        {
            ResultObject<CalcMagValues> result = new ResultObject<CalcMagValues>();

            CalcMagValues magValues = new CalcMagValues()
            {
                ProjectionGridSystem = advancedCoordInput.CoordSys,
                MagneticModel = advancedCoordInput.MagModel,
                MagneticCalcDate = advancedCoordInput.Date,
                Elevation = advancedCoordInput.Tvd,
                Latitude = advancedCoordInput.Lat,
                Longitude = advancedCoordInput.Lng
            };

            //if (string.IsNullOrWhiteSpace(magValues.ProjectionGridSystem) || string.IsNullOrWhiteSpace(magValues.MagneticModel))
            //{
            //    result.AddError("Invalid ProjectionGridSystem or MagneticModel");
            //    return result;
            //}

            if (ValidateNorthingEasting(magValues) && ValidateDateTime(magValues.MagneticCalcDate))
            {
                //ToDo - check clientAci have the proper input values to CalculateMagneticParameters
                var clientAci = new AdvancedCoordInput(magValues.ProjectionGridSystem, magValues.MagneticModel, magValues.MagneticCalcDate, -magValues.Elevation * MxSConstant.FEETTOMETRIC, magValues.Latitude, magValues.Longitude);
                MagCoordResults magR = _coordService.CalculateMagneticParameters(clientAci);
                magValues.MagneticFieldStrength = magR.MagFieldStrength;
                magValues.MagneticDipAngle = Math.Round(magR.MagDip, 3, MidpointRounding.AwayFromZero);
                magValues.MagneticDeclination = Math.Round(magR.MagDeclination, 3, MidpointRounding.AwayFromZero);
            }
            result.Data = magValues;
            return result;
        }

        #region Private

        private bool ValidateNorthingEasting(CalcMagValues magValues)
        {
            return !double.IsNaN(magValues.Northing) && !double.IsNaN(magValues.Easting);
        }

        private bool ValidateDateTime(DateTime toValidate)
        {
            return (Math.Abs(toValidate.Year - DateTime.Now.Year) < 150);
        }

        private GridCoordSystem SetGridSystem(string gridSysString)
        {
            GridCoordSystem result = new GridCoordSystem();
            result.GridString = gridSysString;
            BasicCoordInput bi = new BasicCoordInput(gridSysString);
            CoordResults cr = CalculateCoordinateParameters(bi);
            //TODO: Suhail - Need to remove once reviewed
            //if (cr.SystemId == -999)
            //{
            //    return null;
            //}
            DisplayCoordResults(result, cr);
            return result;
        }

        private void DisplayCoordResults(GridCoordSystem grid, CoordResults cr)
        {
            grid.Description = cr.GridDescription;
            grid.Source = cr.GridSource;
            grid.Projection = cr.GridProjectionName;
            grid.Datum = cr.GridDatumName;
            grid.Ellipsoid = cr.GridEllipsoidName;
            grid.CentralMeridian = cr.CentralMeridian;
            grid.FalseEasting = cr.FalseEasting;
            grid.FalseNorthing = cr.FalseNorthing;
            grid.LatitudeOrigin = cr.LatitudeOrigin;
            grid.LongitudeOrigin = cr.LongitudeOrigin;
            grid.ScaleReduction = cr.ScaleReduction;
            grid.EquatorialRadius = cr.EquatorialRadius;
            grid.PolarRadius = cr.PolarRadius;
            grid.InverseFlattening = cr.InverseFlattening;
            grid.EccentricitySquared = cr.EccentricitySquared;
            grid.Hemisphere = GetHemisphere(cr.Hemisphere);
            DecideStatus(grid, cr.Type, cr.LocationId, cr.ZoneId, cr.UTMHemisphere);
        }

        private string GetHemisphere(short hemisphereValue)
        {
            if(hemisphereValue == 1)
            {
                return "Northern";
            }
            else if(hemisphereValue == -1)
            {
                return "Southern";
            }
            else
            {
                return "";
            }
        }

        private void DecideStatus(GridCoordSystem grid, int type, int locationid, int zoneid, int utmHemisphereId)
        {
            grid.LabelLocation = "Country/Area:";
            grid.CenMeridianEnable = true;
            grid.HemiEnable = true;
            grid.ZoneEnable = true;
            grid.LocationEnable = true;
            switch (type)
            {
                case 0:
                    //grid.AlphabeticalLocationList = null;
                    //grid.AlphabeticalZoneList = null;
                    grid.Hemisphere = null;
                    //grid.CurrentHemisphere = new KeyValuePair<string, int>();
                    grid.CenMeridianEnable = false;
                    grid.HemiEnable = false;
                    grid.ZoneEnable = false;
                    grid.LocationEnable = false;
                    break;
                case 1:
                    //AlphabeticalLocationList = null;
                    //AlphabeticalZoneList = null;
                    grid.CenMeridianEnable = true;
                    //grid.CentralMeridian = VerifyCentralMeridian(grid.CentralMeridian); //Commented in old code also
                    grid.HemiEnable = false;
                    grid.ZoneEnable = false;
                    grid.LocationEnable = false;
                    break;
                case 2:
                    //AlphabeticalLocationList = null;
                    //AlphabeticalZoneList = null;
                    grid.CenMeridianEnable = true;
                    //CentralMeridian = VerifyCentralMeridian(CentralMeridian); //Commented in old code also
                    grid.HemiEnable = true;
                    grid.ZoneEnable = false;
                    grid.LocationEnable = false;
                    break;
                case 3:
                    grid.LabelLocation = "Ellipsoid";
                    grid.CenMeridianEnable = true;
                    //CentralMeridian = VerifyCentralMeridian(CentralMeridian); //Commented in old code also
                    grid.LocationEnable = true;
                    grid.ZoneEnable = false;
                    grid.HemiEnable = false;
                    grid.Hemisphere = null;
                    //grid.CurrentHemisphere = new KeyValuePair<string, int>();
                    break;
                case 4:
                default:
                    grid.CenMeridianEnable = false;
                    grid.HemiEnable = false;
                    grid.Hemisphere = null;
                    //grid.CurrentHemisphere = new KeyValuePair<string, int>();
                    grid.ZoneEnable = true;
                    grid.LocationEnable = true;
                    break;
            }
            //SetSystemLocationZone(locationid, zoneid, utmHemisphereId);
        }

        private void CoordinateMapToGeo(Coordinates coordinates)
        {
            if (coordinates == null || string.IsNullOrWhiteSpace(coordinates.ProjectionGridSystem))
            {
                return;
            }
            BasicCoordInput bsi = new BasicCoordInput(coordinates.ProjectionGridSystem, coordinates.Northing, coordinates.Easting);
            Coordinate2D c2d = _coordService.CalculateGeographicCoordinates(bsi);
            coordinates.Latitude = c2d.Lat;
            coordinates.Longitude = c2d.Lng;

            Coordinate2D wgsCoordinates = _coordService.CalculateWgsCoordinates(bsi);
            coordinates.WgsLatitude = wgsCoordinates.Lat;
            coordinates.WgsLongitude = wgsCoordinates.Lng;
        }

        private void CoordinateGeoToMap(Coordinates coordinates)
        {
            if (coordinates == null || string.IsNullOrWhiteSpace(coordinates.ProjectionGridSystem))
            {
                return;
            }
            BasicCoordInput bsi = new BasicCoordInput(coordinates.ProjectionGridSystem, coordinates.Latitude, coordinates.Longitude);
            Coordinate2D c2d = _coordService.CalculateMapCoordinates(bsi);
            coordinates.Northing = c2d.Lat;
            coordinates.Easting = c2d.Lng;

            BasicCoordInput wgsBSI = new BasicCoordInput(coordinates.ProjectionGridSystem, coordinates.Northing, coordinates.Easting);
            Coordinate2D wgsCoordinates = _coordService.CalculateWgsCoordinates(wgsBSI);
            coordinates.WgsLatitude = wgsCoordinates.Lat;
            coordinates.WgsLongitude = wgsCoordinates.Lng;
        }

        #endregion

    }
}
