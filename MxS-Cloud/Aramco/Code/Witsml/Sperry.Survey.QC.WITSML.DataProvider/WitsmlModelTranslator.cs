using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Witsml.DataProvider.Interfaces;
using Sperry.Survey.QC.WitsmlDataProvider.Models;
using System;
using System.Linq;

namespace Sperry.Survey.QC.Witsml.DataProvider
{
    public class WitsmlModelTranslator : IWitsmlModelTranslator
    {
        public WellboreInfo GetWellboreState(Trajectory trajectory)
        {
            WellboreInfo wellboreInfo = new WellboreInfo();
            wellboreInfo.WellboreId.Value = trajectory.NameWellbore;
            wellboreInfo.WellId.Value = trajectory.NameWell;
            if (trajectory.TrajectoryStation != null && trajectory.TrajectoryStation.Count > 0)
            {
                Location location = trajectory.TrajectoryStation[0]?.Location?.FirstOrDefault(l => l.Latitude != null && l.Latitude.Value.HasValue);
                if (location != null)
                {
                    wellboreInfo.Latitude.Value = location.Latitude.Value;
                    wellboreInfo.Longitude.Value = location.Longitude.Value;
                }
            }
            return wellboreInfo;
        }

        public WellboreServiceCompanyInfo GetWellboreServiceCompanyInfo(Trajectory trajectory)
        {
            WellboreServiceCompanyInfo wellboreServiceCompanyInfo = new WellboreServiceCompanyInfo();
            wellboreServiceCompanyInfo.ServiceCompany.Value = trajectory.ServiceCompany;
            wellboreServiceCompanyInfo.AzimuthReference.Value = trajectory.AziRef;
            wellboreServiceCompanyInfo.MagneticDeclinationUsed.Value = trajectory.MagDeclUsed?.Value;
            wellboreServiceCompanyInfo.GridConvergenceUsed.Value = trajectory.GridConUsed?.Value;
            wellboreServiceCompanyInfo.AzimuthVerticalSection.Value = trajectory.AziVertSect?.Value;
            return wellboreServiceCompanyInfo;
        }

        public WellboreSurvey GetWellboreSurvey(TrajectoryStation trajectoryStation)
        {
            WellboreSurvey wellboreSurvey = new WellboreSurvey();
            wellboreSurvey.DTimStn.Value = trajectoryStation.DTimStn != null ? DateTime.Parse(trajectoryStation.DTimStn) : DateTime.MinValue;
            wellboreSurvey.TypeTrajStation.Value = trajectoryStation.TypeTrajStation;

            wellboreSurvey.MeasuredDepth.Value = trajectoryStation.Md?.Value;
            wellboreSurvey.MeasuredDepth.ValueUnit = trajectoryStation.Md?.Uom;

            wellboreSurvey.TVD.Value = trajectoryStation.Tvd?.Value;
            wellboreSurvey.TVD.ValueUnit = trajectoryStation.Tvd?.Uom;

            wellboreSurvey.Inclination.Value = trajectoryStation.Incl?.Value;
            wellboreSurvey.Inclination.ValueUnit = trajectoryStation.Incl?.Uom;

            wellboreSurvey.Azimuth.Value = trajectoryStation.Azi?.Value;
            wellboreSurvey.Azimuth.ValueUnit = trajectoryStation.Azi?.Uom;

            wellboreSurvey.MagneticToolface.Value = trajectoryStation.Mtf?.Value;
            wellboreSurvey.MagneticToolface.ValueUnit = trajectoryStation.Mtf?.Uom;

            wellboreSurvey.GravityToolface.Value = trajectoryStation.Gtf?.Value;
            wellboreSurvey.GravityToolface.ValueUnit = trajectoryStation.Gtf?.Uom;

            wellboreSurvey.DispNS.Value = trajectoryStation.DispNs?.Value;
            wellboreSurvey.DispNS.ValueUnit = trajectoryStation.DispNs?.Uom;

            wellboreSurvey.DispEW.Value = trajectoryStation.DispEw?.Value;
            wellboreSurvey.DispEW.ValueUnit = trajectoryStation.DispEw?.Uom;

            wellboreSurvey.VerticalSection.Value = trajectoryStation.VertSect?.Value;
            wellboreSurvey.VerticalSection.ValueUnit = trajectoryStation.VertSect?.Uom;

            wellboreSurvey.DogLegSeverity.Value = trajectoryStation.Dls?.Value;
            wellboreSurvey.DogLegSeverity.ValueUnit = trajectoryStation.Dls?.Uom;

            wellboreSurvey.RateTurn.Value = trajectoryStation.RateTurn?.Value;
            wellboreSurvey.RateTurn.ValueUnit = trajectoryStation.RateTurn?.Uom;

            wellboreSurvey.RateBuild.Value = trajectoryStation.RateBuild?.Value;
            wellboreSurvey.RateBuild.ValueUnit = trajectoryStation.RateBuild?.Uom;

            wellboreSurvey.GravAccelCorUsed.Value = bool.Parse(trajectoryStation.GravAccelCorUsed ?? "false");
            wellboreSurvey.MagXAxialCorUsed.Value = bool.Parse(trajectoryStation.MagXAxialCorUsed ?? "false");
            wellboreSurvey.SagCorUsed.Value = bool.Parse(trajectoryStation.SagCorUsed ?? "false");
            wellboreSurvey.MagDrlstrCorUsed.Value = bool.Parse(trajectoryStation.MagDrlstrCorUsed ?? "false");

            wellboreSurvey.GravTotalFieldReference.Value = trajectoryStation.GravTotalFieldReference?.Value;
            wellboreSurvey.GravTotalFieldReference.ValueUnit = trajectoryStation.GravTotalFieldReference?.Uom;

            wellboreSurvey.MagTotalFieldReference.Value = trajectoryStation.MagTotalFieldReference?.Value;
            wellboreSurvey.MagTotalFieldReference.ValueUnit = trajectoryStation.MagTotalFieldReference?.Uom;

            wellboreSurvey.MagDipAngleReference.Value = trajectoryStation.MagDipAngleReference?.Value;
            wellboreSurvey.MagDipAngleReference.ValueUnit = trajectoryStation.MagDipAngleReference?.Uom;

            wellboreSurvey.StatusTrajStation.Value = trajectoryStation.StatusTrajStation;

            wellboreSurvey.GravAxialRaw.Value = trajectoryStation.RawData?.GravAxialRaw?.Value;
            wellboreSurvey.GravAxialRaw.ValueUnit = trajectoryStation.RawData?.GravAxialRaw?.Uom;

            wellboreSurvey.GravTran1Raw.Value = trajectoryStation.RawData?.GravTran1Raw?.Value;
            wellboreSurvey.GravTran1Raw.ValueUnit = trajectoryStation.RawData?.GravTran1Raw?.Uom;

            wellboreSurvey.GravTran2Raw.Value = trajectoryStation.RawData?.GravTran2Raw?.Value;
            wellboreSurvey.GravTran2Raw.ValueUnit = trajectoryStation.RawData?.GravTran2Raw?.Uom;

            wellboreSurvey.MagAxialRaw.Value = trajectoryStation.RawData?.MagAxialRaw?.Value;
            wellboreSurvey.MagAxialRaw.ValueUnit = trajectoryStation.RawData?.MagAxialRaw?.Uom;

            wellboreSurvey.MagTran1Raw.Value = trajectoryStation.RawData?.MagTran1Raw?.Value;
            wellboreSurvey.MagTran1Raw.ValueUnit = trajectoryStation.RawData?.MagTran1Raw?.Uom;

            wellboreSurvey.MagTran2Raw.Value = trajectoryStation.RawData?.MagTran2Raw?.Value;
            wellboreSurvey.MagTran2Raw.ValueUnit = trajectoryStation.RawData?.MagTran2Raw?.Uom;

            wellboreSurvey.StnMagDeclUsed.Value = trajectoryStation.CorUsed?.StnMagDeclUsed?.Value;
            wellboreSurvey.StnMagDeclUsed.ValueUnit = trajectoryStation.CorUsed?.StnMagDeclUsed?.Uom;

            wellboreSurvey.StnGridConUsed.Value = trajectoryStation.CorUsed?.StnGridConUsed?.Value;
            wellboreSurvey.StnGridConUsed.ValueUnit = trajectoryStation.CorUsed?.StnGridConUsed?.Uom;

            wellboreSurvey.MagTotalFieldCalc.Value = trajectoryStation.Valid?.MagTotalFieldCalc?.Value;
            wellboreSurvey.MagTotalFieldCalc.ValueUnit = trajectoryStation.Valid?.MagTotalFieldCalc?.Uom;

            wellboreSurvey.MagDipAngleCalc.Value = trajectoryStation.Valid?.MagDipAngleCalc?.Value;
            wellboreSurvey.MagDipAngleCalc.ValueUnit = trajectoryStation.Valid?.MagDipAngleCalc?.Uom;

            wellboreSurvey.GravTotalFieldCalc.Value = trajectoryStation.Valid?.GravTotalFieldCalc?.Value;
            wellboreSurvey.GravTotalFieldCalc.ValueUnit = trajectoryStation.Valid?.GravTotalFieldCalc?.Uom;

            wellboreSurvey.DTimCreation.Value = trajectoryStation.CommonData?.DTimCreation != null ? DateTime.Parse(trajectoryStation.CommonData.DTimCreation) : DateTime.MinValue;
            wellboreSurvey.DTimLastChange.Value = trajectoryStation.CommonData?.DTimLastChange != null ? DateTime.Parse(trajectoryStation.CommonData.DTimLastChange) : DateTime.MinValue;
            wellboreSurvey.ItemState.Value = trajectoryStation.CommonData?.ItemState;
            wellboreSurvey.DefaultDatum.Value = trajectoryStation.CommonData?.DefaultDatum?.Value;

            Location localLocation = trajectoryStation?.Location?.FirstOrDefault(l => l.LocalX != null && l.LocalX.Value.HasValue);
            if (localLocation != null)
            {
                wellboreSurvey.LocalY.Value = localLocation.LocalY.Value;
                wellboreSurvey.LocalX.Value = localLocation.LocalX.Value;
            }

            Location latitudeLocation = trajectoryStation.Location?.FirstOrDefault(l => l.Latitude != null && l.Latitude.Value.HasValue);
            if (latitudeLocation != null)
            {
                wellboreSurvey.Latitude.Value = latitudeLocation.Latitude.Value;
                wellboreSurvey.Longitude.Value = latitudeLocation.Longitude.Value;
            }

            Location enLocation = trajectoryStation.Location?.FirstOrDefault(l => l.Easting != null && l.Easting.Value.HasValue);
            if (enLocation != null)
            {
                wellboreSurvey.Easting.Value = enLocation.Easting.Value;
                wellboreSurvey.Northing.Value = enLocation.Northing.Value;
            }

            return wellboreSurvey;
        }

    }
}
