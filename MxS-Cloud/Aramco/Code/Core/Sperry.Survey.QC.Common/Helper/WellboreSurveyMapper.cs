using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Helper
{
    public static class WellboreSurveyMapper
    {
        public static WellboreSurveyTable ToTableEntity(WellboreSurvey source)
        {
            if (source == null) return null;

            return new WellboreSurveyTable
            {
                Id = source.Id,
                WellboreStateId = source.WellboreStateId,
                SurveyStatus = source.SurveyStatus,
                Comment = source.Comment,
                DTimStn = source.DTimStn.Value,
                TypeTrajStation = source.TypeTrajStation.Value,
                MeasuredDepth = source.MeasuredDepth?.Value,
                TVD = source.TVD?.Value,
                Inclination = source.Inclination?.Value,
                CalculatedInclination = source.CalculatedInclination?.Value,
                DeltaInclination = source.DeltaInclination?.Value,
                SurveyType = source.SurveyType?.Value,
                Azimuth = source.Azimuth?.Value,
                LongCollarAzimuth = source.LongCollarAzimuth?.Value,
                ShortCollarAzimuth = source.ShortCollarAzimuth?.Value,
                ToolCode = source.ToolCode?.Value,
                CalculatedAzimuth = source.CalculatedAzimuth?.Value,
                DeltaAzimuth = source.DeltaAzimuth?.Value,
                MagneticToolface = source.MagneticToolface?.Value,
                GravityToolface = source.GravityToolface?.Value,
                DispNS = source.DispNS?.Value,
                DispEW = source.DispEW?.Value,
                VerticalSection = source.VerticalSection?.Value,
                DogLegSeverity = source.DogLegSeverity?.Value,
                RateTurn = source.RateTurn?.Value,
                RateBuild = source.RateBuild?.Value,
                Latitude = source.Latitude?.Value,
                Longitude = source.Longitude?.Value,
                Easting = source.Easting?.Value,
                Northing = source.Northing?.Value,
                LocalX = source.LocalX?.Value,
                LocalY = source.LocalY?.Value,
                DTimCreation = source.DTimCreation.Value,
                DTimLastChange = source.DTimLastChange.Value,
                ItemState = source.ItemState.Value,
                DefaultDatum = source.DefaultDatum.Value,
                LogName = source.LogName.Value,
                BzCalc = source.BzCalc.Value,
                BtotalCalc = source.BtotalCalc.Value,
                DipCalculated = source.DipCalculated.Value,
                SCIZ = source.SCIZ.Value,
                dBz = source.dBz.Value,
                IFR1SurveyAmbStat = source.IFR1SurveyAmbStat.Value,
                IFR1SurvDisplayStat = source.IFR1SurvDisplayStat.Value,
                IFR1ArcSinMethAz1 = source.IFR1ArcSinMethAz1.Value,
                IFR1ArcSinMethAz2 = source.IFR1ArcSinMethAz2.Value,
                IFR1TriacMethAz1 = source.IFR1TriacMethAz1.Value,
                IFR1TriacErrMeas1 = (source.IFR1TriacErrMeas1.Value),
                IFR1TriacMethAz2 = (source.IFR1TriacMethAz2.Value),
                IFR1TriacErrMeas2 = (source.IFR1TriacErrMeas2.Value),
                IFR1TriacMethAz3 = source.IFR1TriacMethAz3.Value,
                IFR1TriacErrMeas3 = (source.IFR1TriacErrMeas3.Value),
                IFR1AzimuthAmb1 = source.IFR1AzimuthAmb1.Value,
                IFR1ErrMeasAmb1 = source.IFR1ErrMeasAmb1.Value,
                IFR1AzimuthAmb2 = source.IFR1AzimuthAmb2.Value,
                IFR1ErrMeasAmb2 = source.IFR1ErrMeasAmb2.Value,
                IFR1ShortCollarAzimuth = source.IFR1ShortCollarAzimuth.Value,
                IFR1BzCalc = source.IFR1BzCalc.Value,
                IFR1BtotalCalc = source.IFR1BtotalCalc.Value,
                IFR1DipCalculated = source.IFR1DipCalculated.Value,
                IFR1dBz = source.IFR1dBz.Value,
                IFR1CalculatedAzimuth = source.IFR1CalculatedAzimuth.Value,
                IFR1SurveyType = source.IFR1SurveyType.Value,
                IFR1LongCollarAzimuth = source.IFR1LongCollarAzimuth.Value,
                IFR1ToolCode = source.IFR1ToolCode.Value,
                MSASolutionAz = source.MSASolutionAz.Value,
                MSASolutionInc = source.MSASolutionInc.Value,
                MSASolutionBt = source.MSASolutionBt.Value,
                MSASolutionGt = source.MSASolutionGt.Value,
                MSASolutionDip = source.MSASolutionDip.Value,
                MSAService = source.MSAService.Value,
                MSAComments = source.MSAComments.Value,
                OverrideToolCode = source.OverrideToolCode

            };
        }

        public static WellboreSurvey ToDomainModel(WellboreSurveyTable source)
        {
            if (source == null) return null;

            return new WellboreSurvey
            {
                Id = source.Id,
                WellboreStateId = source.WellboreStateId,
                SurveyStatus = source.SurveyStatus,
                Comment = source.Comment,
                DTimStn = MapDatabaseMember(source.DTimStn),
                TypeTrajStation = MapDatabaseMember(source.TypeTrajStation),
                MeasuredDepth = MapDatabaseMember(source.MeasuredDepth),
                TVD = MapDatabaseMember(source.TVD),
                Inclination = MapDatabaseMember(source.Inclination),
                CalculatedInclination = MapDatabaseMember(source.CalculatedInclination),
                DeltaInclination = MapDatabaseMember(source.DeltaInclination),
                SurveyType = MapDatabaseMember(source.SurveyType),
                Azimuth = MapDatabaseMember(source.Azimuth),
                LongCollarAzimuth = MapDatabaseMember(source.LongCollarAzimuth),
                ShortCollarAzimuth = MapDatabaseMember(source.ShortCollarAzimuth),
                ToolCode = MapDatabaseMember(source.ToolCode),
                CalculatedAzimuth = MapDatabaseMember(source.CalculatedAzimuth),
                DeltaAzimuth = MapDatabaseMember(source.DeltaAzimuth),
                MagneticToolface = MapDatabaseMember(source.MagneticToolface),
                GravityToolface = MapDatabaseMember(source.GravityToolface),
                DispNS = MapDatabaseMember(source.DispNS),
                DispEW = MapDatabaseMember(source.DispEW),
                VerticalSection = MapDatabaseMember(source.VerticalSection),
                DogLegSeverity = MapDatabaseMember(source.DogLegSeverity),
                RateTurn = MapDatabaseMember(source.RateTurn),
                RateBuild = MapDatabaseMember(source.RateBuild),
                Latitude = MapDatabaseMember(source.Latitude),
                Longitude = MapDatabaseMember(source.Longitude),
                Easting = MapDatabaseMember(source.Easting),
                Northing = MapDatabaseMember(source.Northing),
                LocalX = MapDatabaseMember(source.LocalX),
                LocalY = MapDatabaseMember(source.LocalY),
                DTimCreation = MapDatabaseMember(source.DTimCreation),
                DTimLastChange = MapDatabaseMember(source.DTimLastChange),
                ItemState = MapDatabaseMember(source.ItemState),
                DefaultDatum = MapDatabaseMember(source.DefaultDatum),
                LogName = MapDatabaseMember(source.LogName),
                BzCalc = MapDatabaseMember(source.BzCalc),
                BtotalCalc = MapDatabaseMember(source.BtotalCalc),
                DipCalculated = MapDatabaseMember(source.DipCalculated),
                SCIZ = MapDatabaseMember(source.SCIZ),
                dBz = MapDatabaseMember(source.dBz),
                IFR1SurveyAmbStat = MapDatabaseMember(source.IFR1SurveyAmbStat),
                IFR1SurvDisplayStat = MapDatabaseMember(source.IFR1SurvDisplayStat),
                IFR1ArcSinMethAz1 = MapDatabaseMember(source.IFR1ArcSinMethAz1),
                IFR1ArcSinMethAz2 = MapDatabaseMember(source.IFR1ArcSinMethAz2),
                IFR1TriacMethAz1 = MapDatabaseMember(source.IFR1TriacMethAz1),
                IFR1TriacErrMeas1 = MapDatabaseMember(source.IFR1TriacErrMeas1),
                IFR1TriacMethAz2 = MapDatabaseMember(source.IFR1TriacMethAz2),
                IFR1TriacErrMeas2 = MapDatabaseMember(source.IFR1TriacErrMeas2),
                IFR1TriacMethAz3 = MapDatabaseMember(source.IFR1TriacMethAz3),
                IFR1TriacErrMeas3 = MapDatabaseMember(source.IFR1TriacErrMeas3),
                IFR1AzimuthAmb1 = MapDatabaseMember(source.IFR1AzimuthAmb1),
                IFR1ErrMeasAmb1 = MapDatabaseMember(source.IFR1ErrMeasAmb1),
                IFR1AzimuthAmb2 = MapDatabaseMember(source.IFR1AzimuthAmb2),
                IFR1ErrMeasAmb2 = MapDatabaseMember(source.IFR1ErrMeasAmb2),
                IFR1ShortCollarAzimuth = MapDatabaseMember(source.IFR1ShortCollarAzimuth),
                IFR1BzCalc = MapDatabaseMember(source.IFR1BzCalc),
                IFR1BtotalCalc = MapDatabaseMember(source.IFR1BtotalCalc),
                IFR1DipCalculated = MapDatabaseMember(source.IFR1DipCalculated),
                IFR1dBz = MapDatabaseMember(source.IFR1dBz),
                IFR1CalculatedAzimuth = MapDatabaseMember(source.IFR1CalculatedAzimuth),
                IFR1SurveyType = MapDatabaseMember(source.IFR1SurveyType),
                IFR1LongCollarAzimuth = MapDatabaseMember(source.IFR1LongCollarAzimuth),
                IFR1ToolCode = MapDatabaseMember(source.IFR1ToolCode),
                MSASolutionAz = MapDatabaseMember(source.MSASolutionAz),
                MSASolutionInc = MapDatabaseMember(source.MSASolutionInc),
                MSASolutionBt = MapDatabaseMember(source.MSASolutionBt),
                MSASolutionGt = MapDatabaseMember(source.MSASolutionGt),
                MSASolutionDip = MapDatabaseMember(source.MSASolutionDip),
                MSAService = MapDatabaseMember(source.MSAService),
                MSAComments = MapDatabaseMember(source.MSAComments),
                OverrideToolCode = source.OverrideToolCode
            };
        }

        private static DatabaseMember<T> MapDatabaseMember<T>(T value)
        {
            return value != null ? new DatabaseMember<T>(value, "") : new DatabaseMember<T>();
        }
    }

}
