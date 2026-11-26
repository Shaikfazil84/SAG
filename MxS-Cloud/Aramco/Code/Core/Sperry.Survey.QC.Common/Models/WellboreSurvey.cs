using Sperry.Survey.QC.Common.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models
{
    public class WellboreSurvey
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid WellboreStateId { get; set; }

        public SurveyStatusEnum SurveyStatus { get; set; } = SurveyStatusEnum.Unknown;

        public List<SurveyQCError> Errors { get; set; } = new List<SurveyQCError>();

        public List<DataMissingEnum> MissingErrors { get; set; } = new List<DataMissingEnum>();

        public string Comment { get; set; } = "";

        public DatabaseMember<DateTime?> DTimStn { get; set; } = new DatabaseMember<DateTime?>();

        public DatabaseMember<string> TypeTrajStation { get; set; } = new DatabaseMember<string>("");

        public DatabaseMember<double?> MeasuredDepth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> TVD { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Inclination { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> CalculatedInclination { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DeltaInclination { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<string> SurveyType { get; set; } = new DatabaseMember<string>("Long Collar", "");

        public DatabaseMember<double?> Azimuth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> LongCollarAzimuth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> ShortCollarAzimuth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<string> ToolCode { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<double?> CalculatedAzimuth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DeltaAzimuth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagneticToolface { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> GravityToolface { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DispNS { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DispEW { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> VerticalSection { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DogLegSeverity { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> RateTurn { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> RateBuild { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<bool> GravAccelCorUsed { get; set; } = new DatabaseMember<bool>();

        public DatabaseMember<bool> MagXAxialCorUsed { get; set; } = new DatabaseMember<bool>();

        public DatabaseMember<bool> SagCorUsed { get; set; } = new DatabaseMember<bool>();

        public DatabaseMember<bool> MagDrlstrCorUsed { get; set; } = new DatabaseMember<bool>();

        public DatabaseMember<double?> GravTotalFieldReference { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagTotalFieldReference { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagDipAngleReference { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<string> StatusTrajStation { get; set; } = new DatabaseMember<string>();

        public DatabaseMember<string> SurveyAmbStat { get; set; } = new DatabaseMember<string>();

        public DatabaseMember<ushort> SurvDisplayStat { get; set; } = new DatabaseMember<ushort>();

        public DatabaseMember<double?> GravAxialRaw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> GravTran1Raw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> GravTran2Raw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagAxialRaw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagTran1Raw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagTran2Raw { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> BzCalc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> BtotalCalc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DipCalculated { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> StnMagDeclUsed { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> StnGridConUsed { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagTotalFieldCalc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DeltaMagTotalField { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> dBz { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MagDipAngleCalc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DeltaMagDipAngle { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> GravTotalFieldCalc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> DeltaGravTotalField { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Latitude { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Longitude { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Easting { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> Northing { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> LocalX { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> LocalY { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<DateTime?> DTimCreation { get; set; } = new DatabaseMember<DateTime?>();

        public DatabaseMember<DateTime?> DTimLastChange { get; set; } = new DatabaseMember<DateTime?>();

        public DatabaseMember<string> ItemState { get; set; } = new DatabaseMember<string>();

        public DatabaseMember<string> DefaultDatum { get; set; } = new DatabaseMember<string>();

        public DatabaseMember<double?> SCIZ { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> ArcSinMethAz1 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> ArcSinMethAz2 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> TriacMethAz1 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> TriacMethAz2 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> TriacMethAz3 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> TriacErrMeas1 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> TriacErrMeas2 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> TriacErrMeas3 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> AzimuthAmb1 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> ErrMeasAmb1 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> AzimuthAmb2 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> ErrMeasAmb2 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<string> LogName { get; set; } = new DatabaseMember<string>();

        //new Properties 

        public DatabaseMember<string> IFR1SurveyAmbStat { get; set; } = new DatabaseMember<string>();

        public DatabaseMember<ushort> IFR1SurvDisplayStat { get; set; } = new DatabaseMember<ushort>();

        public DatabaseMember<double?> IFR1ArcSinMethAz1 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1ArcSinMethAz2 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1TriacMethAz1 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1TriacErrMeas1 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1TriacMethAz2 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1TriacErrMeas2 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1TriacMethAz3 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1TriacErrMeas3 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1AzimuthAmb1 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1ErrMeasAmb1 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1AzimuthAmb2 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1ErrMeasAmb2 { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1ShortCollarAzimuth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1BzCalc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1BtotalCalc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1DipCalculated { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1dBz { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> IFR1CalculatedAzimuth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<string> IFR1SurveyType { get; set; } = new DatabaseMember<string>();

        public DatabaseMember<double?> IFR1LongCollarAzimuth { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<string> IFR1ToolCode { get; set; } = new DatabaseMember<string>("", "");

        public DatabaseMember<double?> MSASolutionAz { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MSASolutionInc { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MSASolutionBt { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MSASolutionGt { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<double?> MSASolutionDip { get; set; } = new DatabaseMember<double?>();

        public DatabaseMember<string> MSAService { get; set; } = new DatabaseMember<string>();

        public DatabaseMember<string> MSAComments { get; set; } = new DatabaseMember<string>();

        public UserSelectedToolCode OverrideToolCode { get; set; } = UserSelectedToolCode.Unknown;

    }
}
