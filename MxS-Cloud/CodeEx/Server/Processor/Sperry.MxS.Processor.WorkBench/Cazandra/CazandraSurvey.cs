using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.ASA;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Processor.WorkBench.Cazandra
{
    [Serializable]
    [JsonObject(MemberSerialization.OptIn, IsReference = true)]
    public class CazandraSurvey : CorrectedSurvey
    {
        //TODO: Kiran - Copy constructor
        public CazandraSurvey(CorrectedSurvey surveyToCopy)
        {
            Id = surveyToCopy.Id;
            LastEditedTime = surveyToCopy.LastEditedTime;
            ErrorMessage = surveyToCopy.ErrorMessage;
            Expired = surveyToCopy.Expired;
            SurveyType = surveyToCopy.SurveyType;
            SurveyStatus = surveyToCopy.SurveyStatus;
            AzimuthSolution = surveyToCopy.AzimuthSolution;
            CalculationDateTime = surveyToCopy.CalculationDateTime;
            NomGt = surveyToCopy.NomGt;
            NomBt = surveyToCopy.NomBt;
            NomDip = surveyToCopy.NomDip;
            NomBtDip = surveyToCopy.NomBtDip;
            NomDeclination = surveyToCopy.NomDeclination;
            NomGrid = surveyToCopy.NomGrid;
            NomBv = surveyToCopy.NomBv;
            NomBh = surveyToCopy.NomBh;
            BtMeasured = surveyToCopy.BtMeasured;
            DipMeasured = surveyToCopy.DipMeasured;
            BvMeasured = surveyToCopy.BvMeasured;
            BhMeasured = surveyToCopy.BhMeasured;
            AzRssDynamicLimit = surveyToCopy.AzRssDynamicLimit;
            BtRssDynamicLimit = surveyToCopy.BtRssDynamicLimit;
            DipRssDynamicLimit = surveyToCopy.DipRssDynamicLimit;
            BtDipRssDynamicLimit = surveyToCopy.BtDipRssDynamicLimit;
            SolAzm = surveyToCopy.SolAzm;
            SolAzmSc = surveyToCopy.SolAzmSc;
            SolAzmLc = surveyToCopy.SolAzmLc;
            SolDec = surveyToCopy.SolDec;
            SolGridConv = surveyToCopy.SolGridConv;
            SolInc = surveyToCopy.SolInc;
            SolBz = surveyToCopy.SolBz;
            SolGt = surveyToCopy.SolGt;
            SolBt = surveyToCopy.SolBt;
            SolDip = surveyToCopy.SolDip;
            SolBtDip = surveyToCopy.SolBtDip;
            SolBv = surveyToCopy.SolBv;
            SolBh = surveyToCopy.SolBh;
            RigInclination = surveyToCopy.RigInclination;
            RigAzimuthSC = surveyToCopy.RigAzimuthSC;
            RigAzimuthLC = surveyToCopy.RigAzimuthLC;
            GravityToolFace = surveyToCopy.GravityToolFace;
            GxyzInclination = surveyToCopy.GxyzInclination;
            GxyInclination = surveyToCopy.GxyInclination;
            GzInclination = surveyToCopy.GzInclination;
            ReferenceInclination = surveyToCopy.ReferenceInclination;
            GTotal = surveyToCopy.GTotal;
            Goxy = surveyToCopy.Goxy;
            MWDShortCollar = surveyToCopy.MWDShortCollar;
            MWDLongCollar = surveyToCopy.MWDLongCollar;
            AzimuthType = surveyToCopy.AzimuthType;
            DateTime = surveyToCopy.DateTime;
            Depth = surveyToCopy.Depth;
            Enabled = surveyToCopy.Enabled;
            PumpStatus = surveyToCopy.PumpStatus;
            Gx = surveyToCopy.Gx;
            Gy = surveyToCopy.Gy;
            Gz = surveyToCopy.Gz;
            Bx = surveyToCopy.Bx;
            By = surveyToCopy.By;
            Bz = surveyToCopy.Bz;

            IcadGx = surveyToCopy.IcadGx;
            IcadGy = surveyToCopy.IcadGy;
            IcadGz = surveyToCopy.IcadGz;
            IcaSFGx = surveyToCopy.IcaSFGx;
            IcaSFGy = surveyToCopy.IcaSFGy;
            CazdBx = surveyToCopy.CazdBx;
            CazdBy = surveyToCopy.CazdBy;
            CazdBz = surveyToCopy.CazdBz;
            CazSFBx = surveyToCopy.CazSFBx;
            CazSFBy = surveyToCopy.CazSFBy;
            CourseLength = surveyToCopy.CourseLength;

            SoldBx = surveyToCopy.SoldBx;
            SoldBy = surveyToCopy.SoldBy;
            SoldBz = surveyToCopy.SoldBz;

            AppliedService = surveyToCopy.AppliedService;
            AppliedCazandraSolution = surveyToCopy.AppliedCazandraSolution;
            AppliedIcarusSolution = surveyToCopy.AppliedIcarusSolution;


            MWDInclination = surveyToCopy.MWDInclination;
            SagInclination = surveyToCopy.SagInclination;
            SurveyRecorded = surveyToCopy.SurveyRecorded;
            BtLimit = surveyToCopy.BtLimit;
            DipLimit = surveyToCopy.DipLimit;
            BtDipLimit = surveyToCopy.BtDipLimit;
            DipLimit = surveyToCopy.DipLimit;
            BtDipLimit = surveyToCopy.BtDipLimit;
            if (!string.IsNullOrWhiteSpace(surveyToCopy.TypeEditedBy))
            {
                TypeEditedBy = string.Intern(surveyToCopy.TypeEditedBy);
            }

            SISA = surveyToCopy.SISA;
            CazUsed = surveyToCopy.CazUsed;

            RigTimeOffset = surveyToCopy.RigTimeOffset;
            ManualTimeOffsetFlag = surveyToCopy.ManualTimeOffsetFlag;
            ObservatoryBTRaw = surveyToCopy.ObservatoryBTRaw;
            ObservatoryDateTimeRaw = surveyToCopy.ObservatoryDateTimeRaw;
            ObservatoryDecRaw = surveyToCopy.ObservatoryDecRaw;
            ObservatoryDipRaw = surveyToCopy.ObservatoryDipRaw;
            ObservatoryTimeOffset = surveyToCopy.ObservatoryTimeOffset;
            ASAMode = surveyToCopy.ASAMode;
            ASAStatusEnum = surveyToCopy.ASAStatusEnum;
            ASAResult = surveyToCopy.ASAResult;

            IcaUsed = surveyToCopy.IcaUsed;


            if (surveyToCopy.UncertaintyValues != null)
            {
                Uncertainty uncertainty = surveyToCopy.UncertaintyValues.FirstOrDefault();

                if (uncertainty != null)
                {
                    if (uncertainty.State != MxSState.Deleted)
                    {

                        Uncertainty copiedValues = new Uncertainty(uncertainty);
                        this.AddUncertaintyValues(copiedValues);
                    }
                }


            }

            if (surveyToCopy.Values != null)
            {
                foreach (var values in surveyToCopy.Values)
                {
                    if (values.State == MxSState.Deleted)
                        continue;

                    CorrectedSurveyValues copiedValues = new CorrectedSurveyValues(values);
                    this.AddCorrectedSurveyValue(copiedValues);

                }
            }

            if (surveyToCopy.BgsDataPoints != null)
            {
                foreach (var bgsDataPoint in surveyToCopy.BgsDataPoints)
                {
                    //if (bgsDataPoint.State == State.Deleted)
                    //    continue;
                    BGSDataPoint copiedDataPoint = new BGSDataPoint(bgsDataPoint);
                    this.AddBgsDatapoint(copiedDataPoint);
                }
            }

            if (surveyToCopy.MaxSurveyRuleSetResponse != null)
            {
                foreach (var rulesetResponse in surveyToCopy.MaxSurveyRuleSetResponse)
                {
                    //if (rulesetResponse.State == State.Deleted)
                    //    continue;
                    this.AddMaxSurveyRuleSetResponse(new MaxSurveyRuleSetResponse(rulesetResponse));
                }
            }

            LCBtQCDelta = surveyToCopy.LCBtQCDelta;
            SCBtQCDelta = surveyToCopy.SCBtQCDelta;
            CazBtQCDelta = surveyToCopy.CazBtQCDelta;
            LCDipQCDelta = surveyToCopy.LCDipQCDelta;
            SCDipQCDelta = surveyToCopy.SCDipQCDelta;
            CazDipQCDelta = surveyToCopy.CazDipQCDelta;

            NorthSouth = surveyToCopy.NorthSouth;
            EastWest = surveyToCopy.EastWest;
            Northing = surveyToCopy.Northing;
            Easting = surveyToCopy.Easting;
            TVD = surveyToCopy.TVD;
            TVDss = surveyToCopy.TVDss;
            Latitude = surveyToCopy.Latitude;
            Longitude = surveyToCopy.Longitude;

            NorthReference = surveyToCopy.NorthReference;

            RawSurvey = surveyToCopy.RawSurvey;

            DCLatitude = surveyToCopy.DCLatitude;
            DCLongitude = surveyToCopy.DCLongitude;
            DCTVDss = surveyToCopy.DCTVDss;
            Comment = surveyToCopy.Comment;

            ReceiveTime = surveyToCopy.ReceiveTime;
            ProcessedTime = surveyToCopy.ProcessedTime;
            SetDefinitiveTime = surveyToCopy.SetDefinitiveTime;
        }

        [JsonProperty]
        CorrectedSurveyValues InputValues
        {
            get { return this.GetMagneticParameters(); }
        }

        public double? Dipe
        {
            get { return InputValues != null ? InputValues.Dip : new double?(); }
        }

        public double? Be
        {
            get { return InputValues != null ? InputValues.BTotal : new double?(); }
        }


        public double? Decle
        {
            get { return InputValues != null ? InputValues.Declination : new double?(); }
        }

        public double? Conve
        {
            get { return InputValues != null ? InputValues.GridConvergence : new double?(); }
        }

        public void NotifyDeltaChanges()
        {
            //RaisePropertyChanged("Dipe");
            //RaisePropertyChanged("Be");
        }
    }
}
