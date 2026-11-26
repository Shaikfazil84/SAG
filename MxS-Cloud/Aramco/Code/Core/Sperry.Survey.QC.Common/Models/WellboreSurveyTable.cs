using Sperry.Survey.QC.Common.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class WellboreSurveyTable
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid WellboreStateId { get; set; }

        public string WellboreId { get; set; }

        public SurveyStatusEnum SurveyStatus { get; set; } = SurveyStatusEnum.Unknown;
        [NotMapped]
        public List<SurveyQCError> Errors { get; set; } = new List<SurveyQCError>();
        public string Comment { get; set; } = "";

        public DateTime? DTimStn { get; set; }

        public string TypeTrajStation { get; set; } = "";

        public double? MeasuredDepth { get; set; }

        public double? TVD { get; set; }

        public double? Inclination { get; set; }

        public double? CalculatedInclination { get; set; }

        public double? DeltaInclination { get; set; }

        public string SurveyType { get; set; } = "Long Collar";

        public double? Azimuth { get; set; }

        public double? LongCollarAzimuth { get; set; }

        public double? ShortCollarAzimuth { get; set; }

        public string ToolCode { get; set; } = "";

        public double? CalculatedAzimuth { get; set; }

        public double? DeltaAzimuth { get; set; }

        public double? MagneticToolface { get; set; }

        public double? GravityToolface { get; set; }

        public double? DispNS { get; set; }

        public double? DispEW { get; set; }

        public double? VerticalSection { get; set; }

        public double? DogLegSeverity { get; set; }

        public double? RateTurn { get; set; }

        public double? RateBuild { get; set; }

        public bool GravAccelCorUsed { get; set; }

        public bool MagXAxialCorUsed { get; set; }

        public bool SagCorUsed { get; set; }

        public bool MagDrlstrCorUsed { get; set; }

        public double? GravTotalFieldReference { get; set; }

        public double? MagTotalFieldReference { get; set; }

        public double? MagDipAngleReference { get; set; }

        public string StatusTrajStation { get; set; }

        public string SurveyAmbStat { get; set; }

        public ushort SurvDisplayStat { get; set; }

        public double? GravAxialRaw { get; set; }

        public double? GravTran1Raw { get; set; }

        public double? GravTran2Raw { get; set; }

        public double? MagAxialRaw { get; set; }

        public double? MagTran1Raw { get; set; }

        public double? MagTran2Raw { get; set; }

        public double? StnMagDeclUsed { get; set; }

        public double? StnGridConUsed { get; set; }

        public double? MagTotalFieldCalc { get; set; }

        public double? DeltaMagTotalField { get; set; }

        public double? MagDipAngleCalc { get; set; }

        public double? DeltaMagDipAngle { get; set; }

        public double? GravTotalFieldCalc { get; set; }

        public double? DeltaGravTotalField { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public double? Easting { get; set; }

        public double? Northing { get; set; }

        public double? LocalX { get; set; }

        public double? LocalY { get; set; }

        public DateTime? DTimCreation { get; set; }

        public DateTime? DTimLastChange { get; set; }

        public string ItemState { get; set; }

        public string DefaultDatum { get; set; }

        public double? ArcSinMethAz1 { get; set; }

        public double? ArcSinMethAz2 { get; set; }

        public double? TriacMethAz1 { get; set; }

        public double? TriacMethAz2 { get; set; }

        public double? TriacMethAz3 { get; set; }

        public double? TriacErrMeas1 { get; set; }

        public double? TriacErrMeas2 { get; set; }

        public double? TriacErrMeas3 { get; set; }

        public double? AzimuthAmb1 { get; set; }

        public double? ErrMeasAmb1 { get; set; }

        public double? AzimuthAmb2 { get; set; }

        public double? ErrMeasAmb2 { get; set; }

        public string LogName { get; set; }

        public double? BzCalc { get; set; } = new double?();

        public double? BtotalCalc { get; set; } = new double?();

        public double? DipCalculated { get; set; } = new double?();

        public double? SCIZ { get; set; } =  new double?();
        public double? dBz { get; set; } = new double?();

        public string IFR1SurveyAmbStat { get; set; }

        public ushort IFR1SurvDisplayStat { get; set; }

        public double? IFR1ArcSinMethAz1 { get; set; }

        public double? IFR1ArcSinMethAz2 { get; set; }

        public double? IFR1TriacMethAz1 { get; set; }

        public double? IFR1TriacErrMeas1 { get; set; }

        public double? IFR1TriacMethAz2 { get; set; }

        public double? IFR1TriacErrMeas2 { get; set; }

        public double? IFR1TriacMethAz3 { get; set; }

        public double? IFR1TriacErrMeas3 { get; set; }

        public double? IFR1AzimuthAmb1 { get; set; }

        public double? IFR1ErrMeasAmb1 { get; set; }

        public double? IFR1AzimuthAmb2 { get; set; }

        public double? IFR1ErrMeasAmb2 { get; set; }

        public double? IFR1ShortCollarAzimuth { get; set; }

        public double? IFR1BzCalc { get; set; }

        public double? IFR1BtotalCalc { get; set; }

        public double? IFR1DipCalculated { get; set; }

        public double? IFR1dBz { get; set; }

        public double? IFR1CalculatedAzimuth { get; set; }

        public string IFR1SurveyType { get; set; }

        public double? IFR1LongCollarAzimuth { get; set; }

        public string IFR1ToolCode { get; set; }

        public double? MSASolutionAz { get; set; } = new double?();

        public double? MSASolutionInc { get; set; } = new double?();

        public double? MSASolutionBt { get; set; } = new double?();

        public double? MSASolutionGt { get; set; } = new double?();

        public double? MSASolutionDip { get; set; } = new double?();

        public string MSAService { get; set; } = "";

        public string MSAComments { get; set; } = "";

        public UserSelectedToolCode OverrideToolCode { get; set; } = UserSelectedToolCode.Unknown;

    }

}
