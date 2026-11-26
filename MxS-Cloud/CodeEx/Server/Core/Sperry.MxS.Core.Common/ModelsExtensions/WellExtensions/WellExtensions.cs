using System.Linq.Expressions;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.ASA;
using Newtonsoft.Json.Linq;
using Sperry.MxS.Core.Common.Models.RulesEngine;

namespace Sperry.MxS.Core.Common.Models
{
    public static class WellExtensions
    {
        public static JObject GetJObject(this Well well, bool isConvertCompleteWell)
        {
            JObject jWell = new JObject();
            jWell["APINumber"] = well?.APINumber;
            jWell["BtDipQcLimit"] = well?.BtDipQcLimit;
            jWell["BTotal"] = well?.BTotal;
            jWell["BtQcLimit"] = well?.BtQcLimit;
            jWell["CalculatedTimeOffset"] = well?.CalculatedTimeOffset;
            jWell["CartesianCordsUnitOption"] = (int)well.CartesianCordsUnitOption;
            jWell["Company"] = well?.Company;
            jWell["CoordinateSystem"] = well?.CoordinateSystem;
            jWell["Country"] = well?.Country;
            jWell["Customer"] = well?.Customer;
            jWell["Declination"] = well?.Declination;
            jWell["Dip"] = well?.Dip;
            jWell["DipQcLimit"] = well?.DipQcLimit;
            jWell["District"] = well?.District;
            jWell["Easting"] = well?.Easting;
            jWell["Elevation"] = well?.Elevation;
            jWell["FieldName"] = well?.FieldName;
            jWell["GridConvergence"] = well?.GridConvergence;
            jWell["GtQcLimit"] = well?.GtQcLimit;
            jWell["HighAzimuthQcLimit"] = well?.HighAzimuthQcLimit;
            jWell["InsiteWellId"] = well?.InsiteWellId;
            jWell["IpAddress"] = well?.IpAddress;
            jWell["ImportADIServer"] = well?.ImportADIServer;
            jWell["IsEnableStaticQc"] = well?.IsEnableStaticQc;
            jWell["JobNumber"] = well?.JobNumber;
            jWell["Latitude"] = well?.Latitude;
            jWell["Locked"] = well?.Locked;
            jWell["Archived"] = well?.Archived;
            jWell["LockedBy"] = well?.LockedBy;
            jWell["Longitude"] = well?.Longitude;
            jWell["WgsLongitude"] = well?.WgsLongitude;
            jWell["WgsLatitude"] = well?.WgsLatitude;
            jWell["LowAzimuthQcLimit"] = well?.LowAzimuthQcLimit;
            jWell["MagDataSource"] = well?.MagDataSource;
            jWell["MagneticCalcDate"] = well?.MagneticCalcDate;
            jWell["MagneticModel"] = well?.MagneticModel;
            jWell["Name"] = well?.Name;
            jWell["Northing"] = well?.Northing;
            jWell["NorthReference"] = (int)well.NorthReference;
            jWell["OriginalInsiteWellId"] = well?.OriginalInsiteWellId;
            jWell["ProjectionCentralMeridian"] = well?.ProjectionCentralMeridian;
            jWell["ProjectionDescription"] = well?.ProjectionDescription;
            jWell["ProjectionGridSystem"] = well?.ProjectionGridSystem;
            jWell["GeodeticScaleFactorEnum"] = (int)well.GeodeticScaleFactorEnum;
            jWell["GeodeticScaleFactorValue"] = well?.GeodeticScaleFactorValue;
            jWell["OverrideGeodeticScaleFactor"] = well?.OverrideGeodeticScaleFactor;
            jWell["ProjectionGroup"] = well?.ProjectionGroup;
            jWell["ProjectionMethod"] = well?.ProjectionMethod;
            jWell["ProjectionReference"] = well?.ProjectionReference;
            jWell["Region"] = well?.Region;
            jWell["ResetTime"] = well?.ResetTime;
            jWell["Rig"] = well?.Rig;
            jWell["ROC"] = (int)well.ROC;
            jWell["Status"] = (int)well.Status;
            jWell["TimeOffsetInterval"] = well?.TimeOffsetInterval;
            jWell["TimeZone"] = well?.TimeZone;
            jWell["UnitSystem"] = (int)well.UnitSystem;
            jWell["UOM"] = well?.UOM;
            jWell["WellType"] = (int)well.WellType;
            jWell["Deleted"] = well?.Deleted;
            jWell["Comments"] = well?.Comments;
            jWell["MeasuredDepth"] = well?.MeasuredDepth;
            jWell["Inclination"] = well?.Inclination;
            jWell["Azimuth"] = well?.Azimuth;
            jWell["TVD"] = well?.TVD;
            jWell["NSDeparture"] = well?.NSDeparture;
            jWell["EWDeparture"] = well?.EWDeparture;
            jWell["ImportTemplateId"] = well?.ImportTemplateId;
            jWell["ExportTemplateId"] = well?.ExportTemplateId;
            jWell["IFSImportTemplateId"] = well?.IFSImportTemplateId;
            jWell["IFSExportTemplateId"] = well?.IFSExportTemplateId;
            jWell["IsForceUpdateHypercubeBGS"] = well?.IsForceUpdateHypercubeBGS;
            jWell["AutoCalcPosition"] = well?.AutoCalcPosition;
            jWell["Toolface"] = (int)well.Toolface;
            jWell["RigType"] = (int)well.RigType;
            jWell["SigmaValue"] = well?.SigmaValue;
            jWell["GTotal"] = well?.GTotal;
            jWell["CreatedBy"] = well?.CreatedBy;
            jWell["CreatedTime"] = well?.CreatedTime;
            jWell["LastEditedBy"] = well?.LastEditedBy;
            jWell["LastEditedTime"] = well?.LastEditedTime;
            jWell["Id"] = well?.Id;

            if (isConvertCompleteWell)
            {
                // Suhail - This is added here just to maintain the asa count when edit window is open
                jWell["ASAMode"] = (int)well.ASAMode;
                jWell["ASASessionCount"] = well?.ASASessionCount;
                jWell["ASAPendingSessionCount"] = well?.ASAPendingSessionCount;
                jWell["ASAStatusEnum"] = (int)well.ASAStatusEnum;

                Task[] tasks = new Task[3];
                //Runs
                tasks[0] = Task.Run(() =>
                {
                    JArray runsArray = new JArray();
                    foreach (Run run in well.Runs)
                    {
                        JObject runObj = new JObject();
                        runObj["AzimuthLongCollarTolerance"] = run?.AzimuthLongCollarTolerance;
                        runObj["DistanceToBit"] = run?.DistanceToBit;
                        runObj["EndDepth"] = run?.EndDepth;
                        runObj["EndTime"] = run?.EndTime;
                        runObj["InclinationTolerance"] = run?.InclinationTolerance;
                        runObj["IsPending"] = run?.IsPending;
                        runObj["NonMagAboveSensor"] = run?.NonMagAboveSensor;
                        runObj["NonMagBelowSensor"] = run?.NonMagBelowSensor;
                        runObj["PrimaryOrSecondary"] = (int)run.PrimaryOrSecondary;
                        runObj["RunNumber"] = run?.RunNumber;
                        runObj["SerialNumber"] = run?.SerialNumber;
                        runObj["StartDepth"] = run?.StartDepth;
                        runObj["StartTime"] = run?.StartTime;
                        runObj["SurveyDescription"] = run?.SurveyDescription;
                        runObj["ToolfaceOffset"] = run?.ToolfaceOffset;
                        runObj["ToolType"] = (int)run.ToolType;
                        runObj["WellId"] = run?.WellId;
                        runObj["Deleted"] = run?.Deleted;
                        runObj["SagCorrectionLevel"] = (int)run.SagCorrectionLevel;
                        runObj["Comments"] = run?.Comments;
                        runObj["CreatedBy"] = run?.CreatedBy;
                        runObj["CreatedTime"] = run?.CreatedTime;
                        runObj["LastEditedBy"] = run?.LastEditedBy;
                        runObj["LastEditedTime"] = run?.LastEditedTime;
                        runObj["Id"] = run?.Id;

                        //Solutions
                        JArray solutionArray = new JArray();
                        foreach (Solution solution in run.Solutions)
                        {
                            //PlanSurveys
                            JArray planSurveysArray = new JArray();
                            foreach (PlanSurvey planSurvey in solution.PlanSurveys)
                            {
                                planSurveysArray.Add(new JObject
                                {
                                    ["DateTime"] = planSurvey?.DateTime,
                                    ["Depth"] = planSurvey?.Depth,
                                    ["MWDInclination"] = planSurvey?.MWDInclination,
                                    ["MWDShortCollar"] = planSurvey?.MWDShortCollar,
                                    ["NomBt"] = planSurvey?.NomBt,
                                    ["NomDeclination"] = planSurvey?.NomDeclination,
                                    ["NomDip"] = planSurvey?.NomDip,
                                    ["NomGrid"] = planSurvey?.NomGrid,
                                    ["SolutionId"] = planSurvey?.SolutionId,
                                    ["Deleted"] = planSurvey.Deleted,
                                    ["CreatedTime"] = planSurvey?.CreatedTime,
                                    ["Id"] = planSurvey.Id,
                                });
                            }

                            //MaxSurveyPreConditionRule
                            JArray PreConditionRuleArray = new JArray();
                            foreach (var preRule in solution.ASAPreconditionRules)
                            {
                                JObject preRuleObj = new JObject();
                                preRuleObj["SolutionId"] = preRule.SolutionId;
                                preRuleObj["IsMandatory"] = preRule.IsMandatory;
                                preRuleObj["PreConditionMapId"] = preRule.PreConditionMapId;
                                preRuleObj["IsEnabled"] = preRule.IsEnabled;
                                preRuleObj["IsValidRule"] = preRule.IsValidRule;
                                preRuleObj["LHS"] = preRule.LHS;
                                preRuleObj["RHS"] = preRule.RHS;
                                preRuleObj["LogicalCondition"] = (int)preRule.LogicalCondition;
                                preRuleObj["Operator"] = (int)preRule.Operator;
                                preRuleObj["RuleName"] = preRule?.RuleName;
                                preRuleObj["UnitSystem"] = preRule.UnitSystem;
                                preRuleObj["Deleted"] = preRule.Deleted;
                                preRuleObj["CreatedBy"] = preRule?.CreatedBy;
                                preRuleObj["CreatedTime"] = preRule.CreatedTime;
                                preRuleObj["LastEditedBy"] = preRule?.LastEditedBy;
                                preRuleObj["LastEditedTime"] = preRule.LastEditedTime;
                                preRuleObj["Id"] = preRule.Id;

                                PreConditionRuleArray.Add(preRuleObj);
                            }

                            //MaxSurveyRule
                            JArray ruleArray = new JArray();
                            foreach (var rule in solution.ASARules)
                            {
                                JObject ruleObj = new JObject();
                                ruleObj["SolutionId"] = rule.SolutionId;
                                ruleObj["IsMandatory"] = rule.IsMandatory;
                                ruleObj["IsEnabled"] = rule.IsEnabled;
                                ruleObj["PreConditionMapId"] = rule.PreConditionMapId;
                                ruleObj["IsValidRule"] = rule.IsValidRule;
                                ruleObj["LHS"] = rule.LHS;
                                ruleObj["RHS"] = rule.RHS;
                                ruleObj["LogicalCondition"] = (int)rule.LogicalCondition;
                                ruleObj["Operator"] = (int)rule.Operator;
                                ruleObj["RuleName"] = rule.RuleName;
                                ruleObj["UnitSystem"] = rule.UnitSystem;
                                ruleObj["Deleted"] = rule.Deleted;
                                ruleObj["CreatedBy"] = rule.CreatedBy;
                                ruleObj["CreatedTime"] = rule.CreatedTime;
                                ruleObj["LastEditedBy"] = rule.LastEditedBy;
                                ruleObj["LastEditedTime"] = rule.LastEditedTime;
                                ruleObj["Id"] = rule.Id;

                                ruleArray.Add(ruleObj);
                            }

                            JObject solutionObj = new JObject();
                            solutionObj["PlanSurveys"] = planSurveysArray;
                            solutionObj["ASAPreconditionRules"] = PreConditionRuleArray;
                            solutionObj["ASARules"] = ruleArray;
                            solutionObj["EndDepth"] = solution?.EndDepth;
                            solutionObj["EndTime"] = solution?.EndTime;
                            solutionObj["InclinationSolution"] = (int)solution.InclinationSolution;
                            solutionObj["UseSagInc"] = solution?.UseSagInc;
                            solutionObj["NorthReference"] = (int)solution.NorthReference;
                            solutionObj["ObservatoryStationId"] = solution?.ObservatoryStationId;
                            solutionObj["PumpStatusFilter"] = (int)solution.PumpStatusFilter;
                            solutionObj["QCType"] = (int)solution.QCType;
                            solutionObj["RunCazandra"] = solution?.RunCazandra;
                            solutionObj["RunIcarus"] = solution?.RunIcarus;
                            solutionObj["RunId"] = solution?.RunId;
                            solutionObj["Service"] = (int)solution.Service;
                            solutionObj["SolutionType"] = (int)solution.SolutionType;
                            solutionObj["StartDepth"] = solution?.StartDepth;
                            solutionObj["StartTime"] = solution.StartTime;
                            solutionObj["ToolTypeOptions"] = (int)solution.ToolTypeOptions;
                            solutionObj["Deleted"] = solution?.Deleted;
                            solutionObj["RigMagValueType"] = (int)solution.RigMagValueType;
                            solutionObj["SelectedWayPoint"] = solution?.SelectedWayPoint;
                            solutionObj["MfmMagneticFieldStrength"] = solution?.MfmMagneticFieldStrength;
                            solutionObj["MfmMagneticDipAngle"] = solution?.MfmMagneticDipAngle;
                            solutionObj["MfmDeclination"] = solution?.MfmDeclination;
                            solutionObj["MfmGridConvergence"] = solution?.MfmGridConvergence;
                            solutionObj["MfmTotalCorrection"] = solution?.MfmTotalCorrection;
                            solutionObj["IfrMagneticFieldStrength"] = solution?.IfrMagneticFieldStrength;
                            solutionObj["IfrMagneticDipAngle"] = solution?.IfrMagneticDipAngle;
                            solutionObj["IfrDeclination"] = solution?.IfrDeclination;
                            solutionObj["IfrGridConvergence"] = solution?.IfrGridConvergence;
                            solutionObj["IfrTotalCorrection"] = solution?.IfrTotalCorrection;
                            solutionObj["ObsDataType"] = (int)solution.ObsDataType;
                            solutionObj["MagneticModel"] = solution?.MagneticModel;
                            solutionObj["CalculationDate"] = solution?.CalculationDate;
                            solutionObj["ObsSiteDeclination"] = solution?.ObsSiteDeclination;
                            solutionObj["ObsSiteDip"] = solution?.ObsSiteDip;
                            solutionObj["ObsSiteBTotal"] = solution?.ObsSiteBTotal;
                            solutionObj["RigTimeOffset"] = solution?.RigTimeOffset;
                            solutionObj["ForceManualTimeOffset"] = solution?.ForceManualTimeOffset;
                            solutionObj["CazandraSolution"] = (int)solution.CazandraSolution;
                            solutionObj["CazandraMagneticValsType"] = (int)solution.CazandraMagneticValsType;
                            solutionObj["ConsecutiveStation"] = solution?.ConsecutiveStation;
                            solutionObj["RawdataQuadrant"] = (int)solution.RawdataQuadrant;
                            solutionObj["TFCQuadrant"] = (int)solution.TFCQuadrant;
                            solutionObj["TransXYQuadrant"] = (int)solution.TransXYQuadrant;
                            solutionObj["SFEQuadrant"] = (int)solution.SFEQuadrant;
                            solutionObj["DIYQuadrant"] = (int)solution.DIYQuadrant;
                            solutionObj["TriacSelectionMode"] = (int)solution.TriacSelectionMode;
                            solutionObj["ApplyBGMisalignment"] = solution?.ApplyBGMisalignment;
                            solutionObj["ApplyBzOffset"] = solution?.ApplyBzOffset;
                            solutionObj["UseIcarusGz"] = solution?.UseIcarusGz;
                            solutionObj["IFRData"] = solution?.IFRData;
                            solutionObj["ApplyIcarusCalculations"] = solution?.ApplyIcarusCalculations;
                            solutionObj["CalculateAndApplyBzMisalignment"] = solution?.CalculateAndApplyBzMisalignment;
                            solutionObj["BGMisalignment"] = solution?.BGMisalignment;
                            solutionObj["BzOffset"] = solution?.BzOffset;
                            solutionObj["DBx"] = solution?.DBx;
                            solutionObj["DBy"] = solution?.DBy;
                            solutionObj["DBz"] = solution?.DBz;
                            solutionObj["SFBx"] = solution?.SFBx;
                            solutionObj["SFBy"] = solution?.SFBy;
                            solutionObj["OffsetAngle"] = solution?.OffsetAngle;
                            solutionObj["Direction"] = solution?.Direction;
                            solutionObj["IcarusSolution"] = (int)solution.IcarusSolution;
                            solutionObj["IcarusVersion"] = solution?.IcarusVersion;
                            solutionObj["IcarusStationsCount"] = solution?.IcarusStationsCount;
                            solutionObj["IcarusToolType"] = solution?.IcarusToolType;
                            solutionObj["IcarusLatitudeType"] = (int)solution.IcarusLatitudeType;
                            solutionObj["TheoreticGravity"] = solution?.TheoreticGravity;
                            solutionObj["IcarusCalibrationLatitude"] = solution?.IcarusCalibrationLatitude;
                            solutionObj["IcarusWellLatitude"] = solution?.IcarusWellLatitude;
                            solutionObj["IcarusDGx"] = solution?.IcarusDGx;
                            solutionObj["IcarusDGy"] = solution?.IcarusDGy;
                            solutionObj["IcarusDGz"] = solution?.IcarusDGz;
                            solutionObj["IcarusSFGx"] = solution?.IcarusSFGx;
                            solutionObj["IcarusSFGy"] = solution?.IcarusSFGy;
                            solutionObj["IcarusIngoredSurveys"] = solution?.IcarusIngoredSurveys;
                            solutionObj["IcarusExcludedSurveys"] = solution?.IcarusExcludedSurveys;
                            solutionObj["CazandraIngoredSurveys"] = solution?.CazandraIngoredSurveys;
                            solutionObj["CazandraExcludedSurveys"] = solution?.CazandraExcludedSurveys;
                            solutionObj["RunDynamicQC"] = solution?.RunDynamicQC;
                            solutionObj["IsAdvancedMode"] = solution?.IsAdvancedMode;
                            solutionObj["MagneticReference"] = (int)solution.MagneticReference;
                            solutionObj["AziType"] = (int)solution.AziType;
                            solutionObj["MSA"] = (int)solution.MSA;
                            solutionObj["IPMToolCode"] = solution?.IPMToolCode;
                            solutionObj["Sigma"] = solution?.Sigma;
                            solutionObj["DGxyz"] = solution?.DGxyz;
                            solutionObj["DBxyz"] = solution?.DBxyz;
                            solutionObj["DBzMod"] = solution?.DBzMod;
                            solutionObj["DDipe"] = solution?.DDipe;
                            solutionObj["DBe"] = solution?.DBe;
                            solutionObj["DEC"] = solution?.DEC;
                            solutionObj["DBH"] = solution?.DBH;
                            solutionObj["DBNoise"] = solution?.DBNoise;
                            solutionObj["DDipNoise"] = solution?.DDipNoise;
                            solutionObj["Sxy"] = solution?.Sxy;
                            solutionObj["Mode"] = (int)solution.Mode;
                            solutionObj["CreatedBy"] = solution?.CreatedBy;
                            solutionObj["CreatedTime"] = solution?.CreatedTime;
                            solutionObj["LastEditedBy"] = solution?.LastEditedBy;
                            solutionObj["LastEditedTime"] = solution?.LastEditedTime;
                            solutionObj["Id"] = solution.Id;

                            solutionArray.Add(solutionObj);
                        }
                        runObj["Solutions"] = solutionArray;

                        //RawSurveys
                        JArray rawSurveyArray = new JArray();
                        foreach (var rawSurvey in run.RawSurveys)
                        {
                            //CorrectedSurvey
                            CorrectedSurvey correctedSurvey = rawSurvey.CorrectedSurvey;

                            JObject correctedSurveyObj = new JObject();
                            if (correctedSurvey != null)
                            {
                                JArray bGSDataPointArray = new JArray();
                                JArray valuesArray = new JArray();
                                JArray uncertaintyArray = new JArray();
                                JArray mxsRuleSetResponseArray = new JArray();

                                //BgsDataPoints
                                foreach (var bGSDataPoint in correctedSurvey.BgsDataPoints)
                                {
                                    bGSDataPointArray.Add(new JObject
                                    {
                                        ["CorrectedSurveyId"] = bGSDataPoint?.CorrectedSurveyId,
                                        ["TVDss"] = bGSDataPoint?.TVDss,
                                        ["Date"] = bGSDataPoint?.Date,
                                        ["Latitude"] = bGSDataPoint?.Latitude,
                                        ["Longitude"] = bGSDataPoint?.Longitude,
                                        ["Declination"] = bGSDataPoint?.Declination,
                                        ["Inclination"] = bGSDataPoint?.Inclination,
                                        ["TotalIntensity"] = bGSDataPoint?.TotalIntensity,
                                        ["Id"] = bGSDataPoint.Id
                                    });
                                }

                                //Values
                                foreach (var value in correctedSurvey.Values)
                                {
                                    valuesArray.Add(new JObject
                                    {
                                        ["CalculationType"] = (int)value.CalculationType,
                                        ["CorrectedSurveyId"] = value.CorrectedSurveyId,
                                        ["Gx"] = value?.Gx,
                                        ["Gy"] = value?.Gy,
                                        ["Gz"] = value?.Gz,
                                        ["Bx"] = value?.Bx,
                                        ["By"] = value?.By,
                                        ["Bz"] = value?.Bz,
                                        ["GTotal"] = value?.GTotal,
                                        ["GxyzInclination"] = value?.GxyzInclination,
                                        ["Goxy"] = value?.Goxy,
                                        ["Boxy"] = value?.Boxy,
                                        ["BTotal"] = value?.BTotal,
                                        ["BTotalDip"] = value?.BTotalDip,
                                        ["BTotalCalc"] = value?.BTotalCalc,
                                        ["BTotalBzCalc"] = value?.BTotalBzCalc,
                                        ["BTotalDipBzCalc"] = value?.BTotalDipBzCalc,
                                        ["BTotalDipBzMeasured"] = value?.BTotalDipBzMeasured,
                                        ["Bv"] = value?.Bv,
                                        ["BvBzCalc"] = value?.BvBzCalc,
                                        ["BvCalc"] = value?.BvCalc,
                                        ["Bh"] = value?.Bh,
                                        ["BhCalc"] = value?.BhCalc,
                                        ["BhBzCalc"] = value?.BhBzCalc,
                                        ["BzCalc"] = value?.BzCalc,
                                        ["Dip"] = value?.Dip,
                                        ["DipCalc"] = value?.DipCalc,
                                        ["DipBzCalc"] = value?.DipBzCalc,
                                        ["Azimuth"] = value?.Azimuth,
                                        ["LongCollarAzimuth"] = value?.LongCollarAzimuth,
                                        ["ShortCollarAzimuth"] = value?.ShortCollarAzimuth,
                                        ["NSDeparture"] = value?.NSDeparture,
                                        ["EWDeparture"] = value?.EWDeparture,
                                        ["TVD"] = value?.TVD,
                                        ["HighSide"] = value?.HighSide,
                                        ["Declination"] = value?.Declination,
                                        ["Inclination"] = value?.Inclination,
                                        ["GridConvergence"] = value?.GridConvergence,
                                        ["Expired"] = value?.Expired,
                                        ["Deleted"] = value?.Deleted,
                                        ["Id"] = value.Id,
                                    });
                                }

                                //UncertaintyValues
                                foreach (var uncertainty in correctedSurvey.UncertaintyValues)
                                {
                                    uncertaintyArray.Add(new JObject
                                    {
                                        ["CorrectedSurveyId"] = uncertainty?.CorrectedSurveyId,
                                        ["SigmaN"] = uncertainty?.SigmaN,
                                        ["SigmaE"] = uncertainty?.SigmaE,
                                        ["SigmaV"] = uncertainty?.SigmaV,
                                        ["SigmaL"] = uncertainty?.SigmaL,
                                        ["SigmaH"] = uncertainty?.SigmaH,
                                        ["SigmaA"] = uncertainty?.SigmaA,
                                        ["BiasN"] = uncertainty?.BiasN,
                                        ["BiasE"] = uncertainty?.BiasE,
                                        ["BiasV"] = uncertainty?.BiasV,
                                        ["BiasH"] = uncertainty?.BiasH,
                                        ["BiasL"] = uncertainty?.BiasL,
                                        ["BiasA"] = uncertainty?.BiasA,
                                        ["CorrHL"] = uncertainty?.CorrHL,
                                        ["CorrHA"] = uncertainty?.CorrHA,
                                        ["CorrLA"] = uncertainty?.CorrLA,
                                        ["HMajSA"] = uncertainty?.HMajSA,
                                        ["HMinSA"] = uncertainty?.HMinSA,
                                        ["RotAng"] = uncertainty?.RotAng,
                                        ["SemiAx1"] = uncertainty?.SemiAx1,
                                        ["SemiAx2"] = uncertainty?.SemiAx2,
                                        ["SemiAx3"] = uncertainty?.SemiAx3,
                                        ["CovNN"] = uncertainty?.CovNN,
                                        ["CovNE"] = uncertainty?.CovNE,
                                        ["CovNV"] = uncertainty?.CovNV,
                                        ["CovEE"] = uncertainty?.CovEE,
                                        ["CovEV"] = uncertainty?.CovEV,
                                        ["CovVV"] = uncertainty?.CovVV,
                                        ["ToolCode"] = uncertainty?.ToolCode,
                                        ["Id"] = uncertainty.Id,

                                    });
                                }

                                //MaxSurveyRuleSetResponse
                                foreach (var ruleSetResponse in correctedSurvey.MaxSurveyRuleSetResponse)
                                {
                                    //RulesResponse
                                    JArray ruleResponseArray = new JArray();
                                    foreach (MaxSurveyRuleResponse ruleResponse in ruleSetResponse?.RulesResponse)
                                    {
                                        ruleResponseArray.Add(new JObject
                                        {
                                            ["Deleted"] = ruleResponse.Deleted,
                                            ["MaxSurveyRuleSetResponseId"] = ruleResponse?.MaxSurveyRuleSetResponseId,
                                            ["RuleName"] = ruleResponse?.RuleName,
                                            ["RuleExpression"] = ruleResponse?.RuleExpression,
                                            ["EvaluatedRuleExpression"] = ruleResponse?.EvaluatedRuleExpression,
                                            ["PreConditionExpression"] = ruleResponse?.PreConditionExpression,
                                            ["EvaluatedPreConditionExpression"] = ruleResponse?.EvaluatedPreConditionExpression,
                                            ["PreConditionResult"] = ruleResponse.PreConditionResult,
                                            ["PreConditionUnit"] = ruleResponse?.PreConditionUnit,
                                            ["Result"] = (int)ruleResponse.Result,
                                            ["Message"] = ruleResponse?.Message,
                                            ["Unit"] = ruleResponse?.Unit,
                                            ["Id"] = ruleResponse?.Id

                                        });
                                    }

                                    //ActionResults
                                    JArray actionResultArray = new JArray();
                                    foreach (var actionResult in ruleSetResponse?.ActionResults)
                                    {
                                        actionResultArray.Add(new JObject
                                        {
                                            ["Deleted"] = actionResult.Deleted,
                                            ["MaxSurveyRuleSetResponseId"] = actionResult.MaxSurveyRuleSetResponseId,
                                            ["ActionName"] = actionResult?.ActionName,
                                            ["Result"] = (int)actionResult.Result,
                                            ["Message"] = actionResult?.Message,
                                            ["Id"] = actionResult.Id

                                        });
                                    }

                                    JObject ruleSetResponseObj = new JObject();
                                    ruleSetResponseObj["RulesResponse"] = ruleResponseArray;
                                    ruleSetResponseObj["ActionResults"] = actionResultArray;
                                    ruleSetResponseObj["Deleted"] = ruleSetResponse.Deleted;
                                    ruleSetResponseObj["CorrectedSurveyId"] = ruleSetResponse.CorrectedSurveyId;
                                    ruleSetResponseObj["Message"] = ruleSetResponse?.Message;
                                    ruleSetResponseObj["Result"] = (int)ruleSetResponse.Result;
                                    ruleSetResponseObj["Id"] = ruleSetResponse.Id;

                                    mxsRuleSetResponseArray.Add(ruleSetResponseObj);
                                }
                                
                                correctedSurveyObj["MaxSurveyRuleSetResponse"] = mxsRuleSetResponseArray;
                                correctedSurveyObj["UncertaintyValues"] = uncertaintyArray;
                                correctedSurveyObj["BgsDataPoints"] = bGSDataPointArray;
                                correctedSurveyObj["Values"] = valuesArray;
                                correctedSurveyObj["RawSurveyId"] = correctedSurvey?.RawSurveyId;
                                correctedSurveyObj["DateTime"] = correctedSurvey?.DateTime;
                                correctedSurveyObj["RigTimeOffset"] = correctedSurvey?.RigTimeOffset;
                                correctedSurveyObj["ManualTimeOffsetFlag"] = correctedSurvey?.ManualTimeOffsetFlag;
                                correctedSurveyObj["Depth"] = correctedSurvey?.Depth;
                                correctedSurveyObj["Enabled"] = correctedSurvey?.Enabled;
                                correctedSurveyObj["PumpStatus"] = (int)correctedSurvey.PumpStatus;
                                correctedSurveyObj["Gx"] = correctedSurvey?.Gx;
                                correctedSurveyObj["Gy"] = correctedSurvey?.Gy;
                                correctedSurveyObj["Gz"] = correctedSurvey?.Gz;
                                correctedSurveyObj["Bx"] = correctedSurvey?.Bx;
                                correctedSurveyObj["By"] = correctedSurvey?.By;
                                correctedSurveyObj["Bz"] = correctedSurvey?.Bz;
                                correctedSurveyObj["MWDInclination"] = correctedSurvey?.MWDInclination;
                                correctedSurveyObj["SagInclination"] = correctedSurvey?.SagInclination;
                                correctedSurveyObj["MWDShortCollar"] = correctedSurvey?.MWDShortCollar;
                                correctedSurveyObj["MWDLongCollar"] = correctedSurvey?.MWDLongCollar;
                                correctedSurveyObj["AzimuthType"] = (int)correctedSurvey.AzimuthType;
                                correctedSurveyObj["GravityToolFace"] = correctedSurvey?.GravityToolFace;
                                correctedSurveyObj["GxyzInclination"] = correctedSurvey?.GxyzInclination;
                                correctedSurveyObj["GxyInclination"] = correctedSurvey?.GxyInclination;
                                correctedSurveyObj["GzInclination"] = correctedSurvey?.GzInclination;
                                correctedSurveyObj["ReferenceInclination"] = correctedSurvey?.ReferenceInclination;
                                correctedSurveyObj["GTotal"] = correctedSurvey?.GTotal;
                                correctedSurveyObj["Goxy"] = correctedSurvey?.Goxy;
                                correctedSurveyObj["RigInclination"] = correctedSurvey?.RigInclination;
                                correctedSurveyObj["RigAzimuthSC"] = correctedSurvey?.RigAzimuthSC;
                                correctedSurveyObj["RigAzimuthLC"] = correctedSurvey?.RigAzimuthLC;
                                correctedSurveyObj["SolAzm"] = correctedSurvey?.SolAzm;
                                correctedSurveyObj["SolAzmSc"] = correctedSurvey?.SolAzmSc;
                                correctedSurveyObj["SolAzmLc"] = correctedSurvey?.SolAzmLc;
                                correctedSurveyObj["SolDec"] = correctedSurvey?.SolDec;
                                correctedSurveyObj["SolGridConv"] = correctedSurvey?.SolGridConv;
                                correctedSurveyObj["SolInc"] = correctedSurvey?.SolInc;
                                correctedSurveyObj["SolBz"] = correctedSurvey?.SolBz;
                                correctedSurveyObj["SolGt"] = correctedSurvey?.SolGt;
                                correctedSurveyObj["SolBt"] = correctedSurvey?.SolBt;
                                correctedSurveyObj["SolDip"] = correctedSurvey?.SolDip;
                                correctedSurveyObj["SolBtDip"] = correctedSurvey?.SolBtDip;
                                correctedSurveyObj["SolBv"] = correctedSurvey?.SolBv;
                                correctedSurveyObj["SolBh"] = correctedSurvey?.SolBh;
                                correctedSurveyObj["BtLimit"] = correctedSurvey?.BtLimit;
                                correctedSurveyObj["DipLimit"] = correctedSurvey?.DipLimit;
                                correctedSurveyObj["BtDipLimit"] = correctedSurvey?.BtDipLimit;
                                correctedSurveyObj["AzRssDynamicLimit"] = correctedSurvey?.AzRssDynamicLimit;
                                correctedSurveyObj["BtRssDynamicLimit"] = correctedSurvey?.BtRssDynamicLimit;
                                correctedSurveyObj["DipRssDynamicLimit"] = correctedSurvey?.DipRssDynamicLimit;
                                correctedSurveyObj["BtDipRssDynamicLimit"] = correctedSurvey?.BtDipRssDynamicLimit;
                                correctedSurveyObj["BtMeasured"] = correctedSurvey?.BtMeasured;
                                correctedSurveyObj["DipMeasured"] = correctedSurvey?.DipMeasured;
                                correctedSurveyObj["BvMeasured"] = correctedSurvey?.BvMeasured;
                                correctedSurveyObj["BhMeasured"] = correctedSurvey?.BhMeasured;
                                correctedSurveyObj["NomGt"] = correctedSurvey?.NomGt;
                                correctedSurveyObj["NomBt"] = correctedSurvey?.NomBt;
                                correctedSurveyObj["NomDip"] = correctedSurvey?.NomDip;
                                correctedSurveyObj["NomBtDip"] = correctedSurvey?.NomBtDip;
                                correctedSurveyObj["NomDeclination"] = correctedSurvey?.NomDeclination;
                                correctedSurveyObj["NomGrid"] = correctedSurvey?.NomGrid;
                                correctedSurveyObj["IcaUsed"] = correctedSurvey?.IcaUsed;
                                correctedSurveyObj["CazUsed"] = correctedSurvey?.CazUsed;
                                correctedSurveyObj["Comment"] = correctedSurvey?.Comment;
                                correctedSurveyObj["NomBv"] = correctedSurvey?.NomBv;
                                correctedSurveyObj["NomBh"] = correctedSurvey?.NomBh;
                                correctedSurveyObj["ObservatoryDipRaw"] = correctedSurvey?.ObservatoryDipRaw;
                                correctedSurveyObj["ObservatoryBTRaw"] = correctedSurvey?.ObservatoryBTRaw;
                                correctedSurveyObj["ObservatoryDecRaw"] = correctedSurvey?.ObservatoryDecRaw;
                                correctedSurveyObj["ObservatoryTimeOffset"] = correctedSurvey?.ObservatoryTimeOffset;
                                correctedSurveyObj["ObservatoryDateTimeRaw"] = correctedSurvey?.ObservatoryDateTimeRaw;
                                correctedSurveyObj["AppliedIcarusSolution"] = correctedSurvey?.AppliedIcarusSolution;
                                correctedSurveyObj["AppliedCazandraSolution"] = correctedSurvey?.AppliedCazandraSolution;
                                correctedSurveyObj["AppliedService"] = correctedSurvey?.AppliedService;
                                correctedSurveyObj["NorthReference"] = (bool)(correctedSurvey?.NorthReference.HasValue) ? (int)correctedSurvey.NorthReference.Value : (int?)null;
                                correctedSurveyObj["AzimuthSolution"] = correctedSurvey?.AzimuthSolution;
                                correctedSurveyObj["CalculationDateTime"] = correctedSurvey?.CalculationDateTime;
                                correctedSurveyObj["SurveyStatus"] = (int)correctedSurvey.SurveyStatus;
                                correctedSurveyObj["SurveyType"] = (int)correctedSurvey.SurveyType;
                                correctedSurveyObj["Expired"] = correctedSurvey?.Expired;
                                correctedSurveyObj["TypeEditedBy"] = correctedSurvey?.TypeEditedBy;
                                correctedSurveyObj["ASAStatusEnum"] = (int)correctedSurvey.ASAStatusEnum;
                                correctedSurveyObj["ASAMode"] = (int)correctedSurvey.ASAMode;
                                correctedSurveyObj["ErrorMessage"] = correctedSurvey?.ErrorMessage;
                                correctedSurveyObj["ASAResult"] = (int)correctedSurvey.ASAResult;
                                correctedSurveyObj["SISA"] = correctedSurvey?.SISA;
                                correctedSurveyObj["IcadGx"] = correctedSurvey?.IcadGx;
                                correctedSurveyObj["IcadGy"] = correctedSurvey?.IcadGy;
                                correctedSurveyObj["IcadGz"] = correctedSurvey?.IcadGz;
                                correctedSurveyObj["IcaSFGx"] = correctedSurvey?.IcaSFGx;
                                correctedSurveyObj["IcaSFGy"] = correctedSurvey?.IcaSFGy;
                                correctedSurveyObj["CazdBx"] = correctedSurvey?.CazdBx;
                                correctedSurveyObj["CazdBy"] = correctedSurvey?.CazdBy;
                                correctedSurveyObj["CazdBz"] = correctedSurvey?.CazdBz;
                                correctedSurveyObj["SoldBx"] = correctedSurvey?.SoldBx;
                                correctedSurveyObj["SoldBy"] = correctedSurvey?.SoldBy;
                                correctedSurveyObj["SoldBz"] = correctedSurvey?.SoldBz;
                                correctedSurveyObj["CazSFBx"] = correctedSurvey?.CazSFBx;
                                correctedSurveyObj["CazSFBy"] = correctedSurvey?.CazSFBy;
                                correctedSurveyObj["CourseLength"] = correctedSurvey?.CourseLength;
                                correctedSurveyObj["LCBtQCDelta"] = correctedSurvey?.LCBtQCDelta;
                                correctedSurveyObj["SCBtQCDelta"] = correctedSurvey?.SCBtQCDelta;
                                correctedSurveyObj["CazBtQCDelta"] = correctedSurvey?.CazBtQCDelta;
                                correctedSurveyObj["LCDipQCDelta"] = correctedSurvey?.LCDipQCDelta;
                                correctedSurveyObj["SCDipQCDelta"] = correctedSurvey?.SCDipQCDelta;
                                correctedSurveyObj["CazDipQCDelta"] = correctedSurvey?.CazDipQCDelta;
                                correctedSurveyObj["NorthSouth"] = correctedSurvey?.NorthSouth;
                                correctedSurveyObj["EastWest"] = correctedSurvey?.EastWest;
                                correctedSurveyObj["Northing"] = correctedSurvey?.Northing;
                                correctedSurveyObj["Easting"] = correctedSurvey?.Easting;
                                correctedSurveyObj["DCLatitude"] = correctedSurvey?.DCLatitude;
                                correctedSurveyObj["DCLongitude"] = correctedSurvey?.DCLongitude;
                                correctedSurveyObj["DCTVDss"] = correctedSurvey?.DCTVDss;
                                correctedSurveyObj["Latitude"] = correctedSurvey?.Latitude;
                                correctedSurveyObj["Longitude"] = correctedSurvey?.Longitude;
                                correctedSurveyObj["TVD"] = correctedSurvey?.TVD;
                                correctedSurveyObj["TVDss"] = correctedSurvey?.TVDss;
                                correctedSurveyObj["Deleted"] = correctedSurvey.Deleted;
                                correctedSurveyObj["ReceiveTime"] = correctedSurvey?.ReceiveTime;
                                correctedSurveyObj["ProcessedTime"] = correctedSurvey?.ProcessedTime;
                                correctedSurveyObj["SetDefinitiveTime"] = correctedSurvey?.SetDefinitiveTime;
                                correctedSurveyObj["CreatedBy"] = correctedSurvey?.CreatedBy;
                                correctedSurveyObj["CreatedTime"] = correctedSurvey?.CreatedTime;
                                correctedSurveyObj["LastEditedBy"] = correctedSurvey?.LastEditedBy;
                                correctedSurveyObj["LastEditedTime"] = correctedSurvey?.LastEditedTime;
                                correctedSurveyObj["Id"] = correctedSurvey?.Id;

                            }
                            else
                            {
                                correctedSurveyObj = null;
                            }

                            JObject rawSurveyObj = new JObject();
                            rawSurveyObj["CorrectedSurvey"] = correctedSurveyObj;
                            rawSurveyObj["Azimuth"] = rawSurvey?.Azimuth;
                            rawSurveyObj["AzimuthType"] = (int)rawSurvey.AzimuthType;
                            rawSurveyObj["Bg"] = rawSurvey?.Bg;
                            rawSurveyObj["Bh"] = rawSurvey?.Bh;
                            rawSurveyObj["BhMeasured"] = rawSurvey?.BhMeasured;
                            rawSurveyObj["BtMeasured"] = rawSurvey?.BtMeasured;
                            rawSurveyObj["BTotal"] = rawSurvey?.BTotal;
                            rawSurveyObj["BTotalQcDelta"] = rawSurvey?.BTotalQcDelta;
                            rawSurveyObj["BvMeasured"] = rawSurvey?.BvMeasured;
                            rawSurveyObj["Bx"] = rawSurvey?.Bx;
                            rawSurveyObj["By"] = rawSurvey?.By;
                            rawSurveyObj["Bz"] = rawSurvey?.Bz;
                            rawSurveyObj["Declination"] = rawSurvey?.Declination;
                            rawSurveyObj["Dip"] = rawSurvey?.Dip;
                            rawSurveyObj["DipMeasured"] = rawSurvey?.DipMeasured;
                            rawSurveyObj["DipQcDelta"] = rawSurvey?.DipQcDelta;
                            rawSurveyObj["Enabled"] = rawSurvey?.Enabled;
                            rawSurveyObj["Error1"] = rawSurvey?.Error1;
                            rawSurveyObj["Error2"] = rawSurvey?.Error2;
                            rawSurveyObj["Error3"] = rawSurvey?.Error3;
                            rawSurveyObj["GridConvergence"] = rawSurvey?.GridConvergence;
                            rawSurveyObj["GTotal"] = rawSurvey?.GTotal;
                            rawSurveyObj["GTotalQcDelta"] = rawSurvey?.GTotalQcDelta;
                            rawSurveyObj["Gx"] = rawSurvey?.Gx;
                            rawSurveyObj["Gy"] = rawSurvey?.Gy;
                            rawSurveyObj["Gz"] = rawSurvey?.Gz;
                            rawSurveyObj["ImportSource"] = (int)rawSurvey.ImportSource;
                            rawSurveyObj["Inclination"] = rawSurvey?.Inclination;
                            rawSurveyObj["ManualTimeOffsetFlag"] = rawSurvey?.ManualTimeOffsetFlag;
                            rawSurveyObj["MWDInclination"] = rawSurvey?.MWDInclination;
                            rawSurveyObj["MWDLongCollar"] = rawSurvey?.MWDLongCollar;
                            rawSurveyObj["MWDShortCollar"] = rawSurvey?.MWDShortCollar;
                            rawSurveyObj["PumpStatus"] = (int)rawSurvey.PumpStatus;
                            rawSurveyObj["SagInclination"] = rawSurvey?.SagInclination;
                            rawSurveyObj["Source"] = rawSurvey?.Source;
                            rawSurveyObj["Temperature"] = rawSurvey?.Temperature;
                            rawSurveyObj["Triac1"] = rawSurvey?.Triac1;
                            rawSurveyObj["Triac2"] = rawSurvey?.Triac2;
                            rawSurveyObj["Triac3"] = rawSurvey?.Triac3;
                            rawSurveyObj["Depth"] = rawSurvey?.Depth;
                            rawSurveyObj["Deleted"] = rawSurvey?.Deleted;
                            rawSurveyObj["DateTime"] = rawSurvey?.DateTime;
                            rawSurveyObj["RigTimeOffset"] = rawSurvey?.RigTimeOffset;
                            rawSurveyObj["GxyzInclination"] = rawSurvey?.GxyzInclination;
                            rawSurveyObj["GxyInclination"] = rawSurvey?.GxyInclination;
                            rawSurveyObj["GzInclination"] = rawSurvey?.GzInclination;
                            rawSurveyObj["RunId"] = rawSurvey?.RunId;
                            rawSurveyObj["SolutionId"] = rawSurvey?.SolutionId;
                            rawSurveyObj["CreatedTime"] = rawSurvey?.CreatedTime;
                            rawSurveyObj["LastEditedBy"] = rawSurvey?.LastEditedBy;
                            rawSurveyObj["Id"] = rawSurvey?.Id;

                            rawSurveyArray.Add(rawSurveyObj);
                        }
                        runObj["RawSurveys"] = new JArray(rawSurveyArray); ;

                        //ShortSurveys
                        JArray shortSurveyArray = new JArray();
                        foreach (var shortSurvey in run.ShortSurveys)
                        {
                            shortSurveyArray.Add(new JObject
                            {
                                ["Enabled"] = shortSurvey?.Enabled,
                                ["AzimuthType"] = (int)shortSurvey.AzimuthType,
                                ["DateTime"] = shortSurvey?.DateTime,
                                ["Depth"] = shortSurvey?.Depth,
                                ["Azimuth"] = shortSurvey?.Azimuth,
                                ["Inclination"] = shortSurvey?.Inclination,
                                ["BTotal"] = shortSurvey?.BTotal,
                                ["GTotal"] = shortSurvey?.GTotal,
                                ["SurveyType"] = (int)shortSurvey.SurveyType,
                                ["NorthSouth"] = shortSurvey?.NorthSouth,
                                ["EastWest"] = shortSurvey?.EastWest,
                                ["Northing"] = shortSurvey?.Northing,
                                ["Easting"] = shortSurvey?.Easting,
                                ["Latitude"] = shortSurvey?.Latitude,
                                ["Longitude"] = shortSurvey?.Longitude,
                                ["TVD"] = shortSurvey?.TVD,
                                ["TVDss"] = shortSurvey?.TVDss,
                                ["RunId"] = shortSurvey?.RunId,
                                ["ImportSource"] = (int)shortSurvey.ImportSource,
                                ["CourseLength"] = shortSurvey?.CourseLength,
                                ["SigmaN"] = shortSurvey?.SigmaN,
                                ["SigmaE"] = shortSurvey?.SigmaE,
                                ["SigmaV"] = shortSurvey?.SigmaV,
                                ["SigmaL"] = shortSurvey?.SigmaL,
                                ["SigmaH"] = shortSurvey?.SigmaH,
                                ["SigmaA"] = shortSurvey?.SigmaA,
                                ["BiasN"] = shortSurvey?.BiasN,
                                ["BiasE"] = shortSurvey?.BiasE,
                                ["BiasV"] = shortSurvey?.BiasV,
                                ["BiasH"] = shortSurvey?.BiasH,
                                ["BiasL"] = shortSurvey?.BiasL,
                                ["BiasA"] = shortSurvey?.BiasA,
                                ["CorrHL"] = shortSurvey?.CorrHL,
                                ["CorrHA"] = shortSurvey?.CorrHA,
                                ["CorrLA"] = shortSurvey?.CorrLA,
                                ["HMajSA"] = shortSurvey?.HMajSA,
                                ["HMinSA"] = shortSurvey?.HMinSA,
                                ["RotAng"] = shortSurvey?.RotAng,
                                ["SemiAx1"] = shortSurvey?.SemiAx1,
                                ["SemiAx2"] = shortSurvey?.SemiAx2,
                                ["SemiAx3"] = shortSurvey?.SemiAx3,
                                ["CovNN"] = shortSurvey?.CovNN,
                                ["CovNE"] = shortSurvey?.CovNE,
                                ["CovNV"] = shortSurvey?.CovNV,
                                ["CovEE"] = shortSurvey?.CovEE,
                                ["CovEV"] = shortSurvey?.CovEV,
                                ["CovVV"] = shortSurvey?.CovVV,
                                ["ToolCode"] = shortSurvey?.ToolCode,
                                ["CreatedBy"] = shortSurvey?.CreatedBy,
                                ["CreatedTime"] = shortSurvey?.CreatedTime,
                                ["LastEditedBy"] = shortSurvey?.LastEditedBy,
                                ["LastEditedTime"] = shortSurvey?.LastEditedTime,
                                ["Id"] = shortSurvey?.Id
                            });
                        }
                        runObj["ShortSurveys"] = shortSurveyArray;

                        runsArray.Add(runObj);
                    }
                    jWell["Runs"] = runsArray;
                });

                //Waypoints
                tasks[1] = Task.Run(() =>
                {
                    JArray waypointArray = new JArray();
                    foreach (var waypoint in well.Waypoints)
                    {
                        waypointArray.Add(new JObject
                        {
                            ["WellId"] = waypoint?.WellId,
                            ["Name"] = waypoint?.Name,
                            ["StartDepth"] = waypoint?.StartDepth,
                            ["EndDepth"] = waypoint?.EndDepth,
                            ["Elevation"] = waypoint?.Elevation,
                            ["Type"] = (int)waypoint.Type,
                            ["WaypointMode"] = (int)waypoint.WaypointMode,
                            ["IFR1WaypointMode"] = (int)waypoint.IFR1WaypointMode,
                            ["MeasuredDepth"] = waypoint?.MeasuredDepth,
                            ["VerticalDepth"] = waypoint?.VerticalDepth,
                            ["Latitude"] = waypoint?.Latitude,
                            ["Longitude"] = waypoint?.Longitude,
                            ["Gravity"] = waypoint?.Gravity,
                            ["CalculatedDate"] = waypoint?.CalculatedDate,
                            ["Source"] = waypoint?.Source,
                            ["GridConvergence"] = waypoint?.GridConvergence,
                            ["BGGMDeclination"] = waypoint?.BGGMDeclination,
                            ["BGGMDip"] = waypoint?.BGGMDip,
                            ["BGGMBTotal"] = waypoint?.BGGMBTotal,
                            ["IFRDeclination"] = waypoint?.IFRDeclination,
                            ["IFRDip"] = waypoint?.IFRDip,
                            ["IFRBTotal"] = waypoint?.IFRBTotal,
                            ["CADecOffset"] = waypoint?.CADecOffset,
                            ["CADipOffset"] = waypoint?.CADipOffset,
                            ["CABtOffset"] = waypoint?.CABtOffset,
                            ["RefDeclination"] = waypoint?.RefDeclination,
                            ["RefDip"] = waypoint?.RefDip,
                            ["RefBTotal"] = waypoint?.RefBTotal,
                            ["MagneticModel"] = waypoint?.MagneticModel,
                            ["IsForceMagDate"] = waypoint?.IsForceMagDate,
                            ["HyperCube"] = waypoint?.HyperCube,
                            ["BGGMTotalCorrection"] = waypoint?.BGGMTotalCorrection,
                            ["IFRTotalCorrection"] = waypoint?.IFRTotalCorrection,
                            ["Deleted"] = waypoint?.Deleted,
                            ["CreatedBy"] = waypoint?.CreatedBy,
                            ["CreatedTime"] = waypoint?.CreatedTime,
                            ["LastEditedBy"] = waypoint?.LastEditedBy,
                            ["LastEditedTime"] = waypoint?.LastEditedTime,
                            ["Id"] = waypoint?.Id
                        });
                    }
                    jWell["Waypoints"] = waypointArray;
                });

                //OdisseusToolCodeSections Still need to review this
                tasks[2] = Task.Run(() =>
                {
                    JArray odisseusToolCodeSectionsArray = new JArray();

                    foreach (var toolCodeSection in well.OdisseusToolCodeSections)
                    {
                        JObject toolCodeSectionObj = new JObject();
                        toolCodeSectionObj["WellId"] = toolCodeSection?.WellId;
                        toolCodeSectionObj["ToolCodeName"] = toolCodeSection?.ToolCodeName;
                        toolCodeSectionObj["OdisseusToolCodeParamsId"] = toolCodeSection?.OdisseusToolCodeParamsId;
                        toolCodeSectionObj["StartDepth"] = toolCodeSection?.StartDepth;
                        toolCodeSectionObj["EndDepth"] = toolCodeSection?.EndDepth;
                        toolCodeSectionObj["Customer"] = toolCodeSection?.Customer;
                        toolCodeSectionObj["CreatedBy"] = toolCodeSection?.CreatedBy;
                        toolCodeSectionObj["CreatedTime"] = toolCodeSection?.CreatedTime;
                        toolCodeSectionObj["LastEditedBy"] = toolCodeSection?.LastEditedBy;
                        toolCodeSectionObj["LastEditedTime"] = toolCodeSection?.LastEditedTime;
                        toolCodeSectionObj["Id"] = toolCodeSection?.Id;

                        odisseusToolCodeSectionsArray.Add(toolCodeSectionObj);
                    }
                    jWell["OdisseusToolCodeSections"] = odisseusToolCodeSectionsArray;
                });
                Task.WaitAll(tasks);
            }

            return jWell;
        }
        //Rick: hack method to add missing observatory readings to support IFR2 calcs.
        //Added to support code in the WaitObservatoryProcessor.cs for the MaxSurvey.Server.ObservatoryService
        //The well object is not the place to be storing observatory readings to support calcualtions.
        public static void AddObservatoryReadings(this Well well, Guid observatoryStationId, List<ObservatoryReading> observatoryReadings)
        {
            if (!well.Observatories.ContainsKey(observatoryStationId))
            {
                well.Observatories.Add(observatoryStationId, new List<ObservatoryReading>());
            }

            var readings = well.Observatories[observatoryStationId];
            var existingReadingDateHash = new HashSet<DateTime>(readings.Select(i => i.DateTime));
            foreach (var observatoryReading in observatoryReadings)
            {
                if (!existingReadingDateHash.Contains(observatoryReading.DateTime))
                {
                    readings.Add(observatoryReading);
                }
            }
        }

        public static void ReplaceRun(this Well well, Run existingRun, Run newRun)
        {
            well.Runs.Replace(existingRun, newRun);
        }

        public static void UpdateScaleFactorValue(this Well well, double? previousScaleValue)
        {
            if (!well.OverrideGeodeticScaleFactor)
            {
                if (well.GeodeticScaleFactorValue.Equals(previousScaleValue))
                    return;
                well.GeodeticScaleFactorValue = previousScaleValue;
            }
        }

        public static TimeSpan? GetAverageTimeSpanForWell(this Well well)
        {
            long averageTicks = 0;
            TimeSpan? averageTimeSpan = null;
            if (well.Runs.Any())
            {
                var ticks = well.Runs.Where(r => r.AverageReturnTimeForRun.HasValue).Select(ts => ts.AverageReturnTimeForRun.Value.Ticks);
                if (ticks.Any())
                {
                    averageTicks = (long)ticks.Average();
                }
                averageTimeSpan = TimeSpan.FromTicks(averageTicks);
            }
            return averageTimeSpan;
        }

        public static void AddRun(this Well well, Run run)
        {
            run.Well = well;
            well.Runs.Add(run);
            // ReSharper disable once ExplicitCallerInfoArgument
        }

        public static bool DeleteRun(this Well well, Run run)
        {
            run.Well = null;
            return well.Runs.Remove(run);
        }

        public static void AddWaypoint(this Well well, Waypoint waypoint)
        {
            waypoint.Well = well;
            well.Waypoints.Add(waypoint);
            // ReSharper disable once ExplicitCallerInfoArgument
        }

        public static bool DeleteWaypoint(this Well well, Waypoint waypoint)
        {
            //waypoint.Well = null;
            return well.Waypoints.Remove(waypoint);
        }

        public static bool DeleteOdisseusToolCodeSection(this Well well, OdisseusToolCodeSection odisseusToolCodeSection)
        {
            odisseusToolCodeSection.Well = null;
            return well.OdisseusToolCodeSections.Remove(odisseusToolCodeSection);
        }

        public static Run GetRun(this Well well, string runNumber)
        {
            return well.Runs.Where(run => run.State != MxSState.Deleted && string.Compare(run.RunNumber, runNumber, StringComparison.OrdinalIgnoreCase) == 0)
                .FirstOrDefault();
        }

        //moved external domain logic back into domain object.
        public static List<CorrectedSurvey> GetCorrectedSurveys(this Well well)
        {
            List<CorrectedSurvey> correctedSurveys = new List<CorrectedSurvey>();
            foreach (Run run in well.Runs)
            {
                correctedSurveys.AddRange(run.GetCorrectedSurveys());
            }
            return correctedSurveys.OrderBy(a => a.Depth).ThenBy(a => a.DateTime).ToList();
        }

        public static CorrectedSurvey GetPreviousSurvey(this Well well, CorrectedSurvey survey, bool skipExcludedIgnoredSurveys = false, bool skipRotationCheckShot = false, bool includeOnlyProcessesSurvey = false)
        {
            List<CorrectedSurvey> allCorrectedSurveys = well.GetCorrectedSurveys();
            if (allCorrectedSurveys != null && allCorrectedSurveys.Count > 0)
            {
                int correctedSurveyIndex = GetNearestIndex(allCorrectedSurveys, survey);
                if (correctedSurveyIndex > 0)
                {
                    for (int i = correctedSurveyIndex - 1; i >= 0; i--)
                    {
                        if (skipRotationCheckShot && allCorrectedSurveys[i].SurveyType == MxSSurveyType.RotCheckshot)
                            continue;
                        if (skipExcludedIgnoredSurveys && allCorrectedSurveys[i].IsIgnoreOrExcludeSurvey())
                            continue;
                        if (includeOnlyProcessesSurvey && (allCorrectedSurveys[i].SurveyStatus != MxSSurveyStatus.Processed || allCorrectedSurveys[i].SurveyStatus != MxSSurveyStatus.BackCorrected))
                            continue;
                        return allCorrectedSurveys[i];
                    }
                }
            }
            return null;
        }

        public static CorrectedSurvey GetPreviousDefinitiveSurvey(this Well well, CorrectedSurvey survey)
        {
            List<CorrectedSurvey> allCorrectedSurveys = well.GetCorrectedSurveys();
            if (allCorrectedSurveys != null && allCorrectedSurveys.Count > 0)
            {
                int correctedSurveyIndex = GetNearestIndex(allCorrectedSurveys, survey);
                if (correctedSurveyIndex > 0)
                {
                    for (int i = correctedSurveyIndex - 1; i >= 0; i--)
                    {
                        if (allCorrectedSurveys[i].SurveyType == MxSSurveyType.Definitive)
                            return allCorrectedSurveys[i];
                    }
                }
            }
            return null;
        }

        public static CorrectedSurvey GetPreviousSurveyIncludingShortSurvey(this Well well, CorrectedSurvey correctedSurvey, bool skipExcludedIgnoredSurveys = false, bool skipRotationCheckShot = false, bool includeOnlyProcessesSurvey = false)
        {
            CorrectedSurvey previousSurvey = well.GetPreviousSurvey(correctedSurvey, skipExcludedIgnoredSurveys, skipRotationCheckShot, includeOnlyProcessesSurvey);
            return well.HandleShortSurveysForPreviousSurvey(correctedSurvey, previousSurvey);
        }

        public static CorrectedSurvey GetPreviousDefinitiveSurveyIncludingShortSurvey(this Well well, CorrectedSurvey correctedSurvey)
        {
            CorrectedSurvey previousSurvey = well.GetPreviousDefinitiveSurvey(correctedSurvey);
            return well.HandleShortSurveysForPreviousSurvey(correctedSurvey, previousSurvey);
        }

        public static List<ShortSurvey> GetShortSurveys(this Well well)
        {
            var shortSurvey = new List<ShortSurvey>();
            foreach (var run in well.Runs)
            {
                shortSurvey.AddRange(run.GetAllShortSurveys());
            }
            return shortSurvey.OrderBy(a => a.Depth).ThenBy(a => a.DateTime).ToList();
        }

        public static Run CreateRun(this Well well, string runNumber = MxSConstant.DefaultRunNumber, MxSPrimaryOrSecondary primaryOrSecondary = MxSPrimaryOrSecondary.Primary, MxSToolTypeOptions toolType = MxSToolTypeOptions.DM)
        {
            Run run = well.GetRun(runNumber);
            if (run == null)
            {
                run = new Run();
                run.RunNumber = runNumber;
                run.PrimaryOrSecondary = primaryOrSecondary;
                run.ToolType = toolType;
                run.StartDepth = 0;
                run.EndDepth = MxSConstant.MaximumDepth;
                run.ShowEnd = true;
                well.AddRun(run);
            }
            return run;
        }

        public static Waypoint CreateEmptyDefaultWaypoint(this Well well)
        {
            Waypoint wayPoint = new Waypoint
            {
                Well = well,
                Source = "Operator",
                Type = MxSWaypointType.MFM,
                EndDepth = MxSConstant.MaximumDepth,
                ShowEnd = true,
                Elevation = well.Elevation,
                Latitude = well.Latitude,
                Longitude = well.Longitude,
                CalculatedDate = well.MagneticCalcDate,
                MagneticModel = well.MagneticModel,
                BGGMBTotal = well.BTotal,
                BGGMDip = well.Dip,
                BGGMDeclination = well.Declination,
                GridConvergence = well.GridConvergence,
                WaypointMode = MxSWaypointMode.WayPoint,
                IFR1WaypointMode = MxSIFR1WaypointMode.WayPoint
            };
            wayPoint.Name = GenerateWayPointName(well, MxSConstant.NewWaypointPrefix);
            wayPoint.CalculateTotalCorrection(well.NorthReference);
            well.Waypoints.Add(wayPoint);
            return wayPoint;
        }

        public static OdisseusToolCodeSection CreateEmptyDefaultOdisseusToolCodeSection(this Well well)
        {
            var toolCodeSection = new OdisseusToolCodeSection
            {
                Well = well,
                StartDepth = 0.0,
                ShowEnd = true,
                EndDepth = MxSConstant.MaximumDepth,
                OdisseusToolCodeParams = null,
                IsEndDepthEnabled = true,
            };
            toolCodeSection.Customer = well.GenerateOdisseusToolCodeSectionName(MxSConstant.NewOdisseusToolCodeSectionPrefix);
            well.OdisseusToolCodeSections.Add(toolCodeSection);
            return toolCodeSection;
        }

        public static void SetRunFilters(this Well well)
        {
            SortedSet<string> runs = new SortedSet<string>();

            well.Runs.Where(r => r.RunNumber != MxSConstant.DefaultPlanRunNumber && r.State != MxSState.Deleted)
             .ToList().ForEach(run =>
             {
                 runs.Add(well.GetRunFilter(run));
             });

            well.RunsFilters = new List<string>(runs);
            well.AdjustFilterIndex();
        }

        public static void AdjustFilterIndex(this Well well)
        {
            if (well.RunsFilters.Count <= well.FilterIndex)
            {
                well.FilterIndex = 0;
            }
            if (!well.RunsFilters.Contains(well.SelectedRunFilter))
            {
                well.FilterIndex = 0;
            }
            else
            {
                well.FilterIndex = well.RunsFilters.IndexOf(well.SelectedRunFilter);
            }
        }

        public static void UpdateStationIdsForSolutions(this Well well, List<ObservatoryStation> allDestinationObservatoryStaions)
        {
            if (allDestinationObservatoryStaions != null)
            {
                well.Runs.ForEach(run => run.Solutions.ForEach(solution =>
                {
                    if (solution != null && solution.ObservatoryStation != null)
                    {

                        ObservatoryStation destinationStation = allDestinationObservatoryStaions.FirstOrDefault(
                                             obs => obs != null && !string.IsNullOrWhiteSpace(obs.Description) && obs.Description.Equals(solution.ObservatoryStation.Description));


                        solution.ObservatoryStationId = destinationStation != null ? destinationStation.Id : (Guid?)null;
                        solution.ObservatoryStation = destinationStation;

                    }
                }));
            }

        }

        //HACK: rick; very bad hack to get around the mag calcs being called multiple times
        //Pulled code from MagneticValuesControl for the implementation.
        //so much wrong with this implementation.
        public static void CalculateMagneticInfomation(this Well well)
        {
            // Commented In MxS_Core
            //if (!MagneticValuesNeedsUpdating)
            //{
            //    return;
            //}

            if (string.IsNullOrWhiteSpace(well.ProjectionGridSystem) || string.IsNullOrWhiteSpace(well.MagneticModel))
            {
                return;
            }

            if (well.ValidateNorthingEasting() && ValidateDateTime(well.MagneticCalcDate))
            {
                var clientAci = new AdvancedCoordInput(well.ProjectionGridSystem, well.MagneticModel, well.MagneticCalcDate, -well.Elevation * MxSConstant.FEETTOMETRIC, well.Latitude, well.Longitude, well.Northing, well.Easting);
                //TODO: Suhail - Removed TypeConverter
                //MagCoordResults magR = TypeConverter.DynamicMap<MagCoordResults>(CoordService.CalculateMagneticParameters(clientAci));
                MagCoordResults magR = CoordService.CalculateMagneticParameters(clientAci);
                well.MagneticFieldStrength = magR.MagFieldStrength;
                well.MagneticDipAngle = Math.Round(magR.MagDip, 3, MidpointRounding.AwayFromZero);
                well.MagneticDeclination = Math.Round(magR.MagDeclination, 3, MidpointRounding.AwayFromZero);
                well.MagneticValuesNeedsUpdating = false;
            }

        }

        //TODO: Suhail - Related to State
        //Kiran - This is not the best implementation but at the moment this is the only way to resolve the save issue.
        public static void PreProcessWellBeforeSave(this Well well, MxSSaveCallerEnum saveCallerEnum = MxSSaveCallerEnum.Client)
        {
            try
            {
                if (well.Runs != null)
                {
                    foreach (Run run in well.Runs)
                    {
                        if (run.RawSurveys != null)
                        {
                            foreach (RawSurvey rawSurvey in run.RawSurveys)
                            {
                                if (rawSurvey != null && rawSurvey.CorrectedSurvey != null)
                                {
                                    if (rawSurvey.CorrectedSurvey.State == MxSState.Deleted)
                                    {
                                        //rawSurvey.CorrectedSurvey.Values.Delete();
                                        //rawSurvey.CorrectedSurvey.UncertaintyValues.Delete();
                                        rawSurvey.DeleteCorrectedSurvey();
                                    }
                                }
                            }
                        }
                    }
                }
                if (well.OdisseusToolCodeSections != null)
                {
                    foreach (OdisseusToolCodeSection section in well.OdisseusToolCodeSections)
                    {
                        if (section != null)
                        {
                            section.Well?.UpdateToolCodeParamsToSameReference();
                            if (section.State == MxSState.Deleted)
                            {
                                //section.Delete();
                            }
                        }
                    }
                }
            }
            catch { }
        }

        public static Expression<Func<Well, object>>[] GetIncludes()
        {
            Expression<Func<Well, object>>[] result =
            {
                well => well.Runs,
                well => well.Waypoints,
                well=>well.OdisseusToolCodeSections,

                well=>well.OdisseusToolCodeSections.Select(p=>p.OdisseusToolCodeParams),
                well => well.Runs.Select(r => r.Solutions),
                well => well.Runs.Select(r => r.Solutions.Select(s => s.ASAPreconditionRules)),
                well => well.Runs.Select(r => r.Solutions.Select(s => s.ASARules)),
                well => well.Runs.Select(r => r.Solutions.Select(s => s.PlanSurveys)),
                well => well.Runs.Select(r => r.Solutions.Select(s => s.ObservatoryStation)),

                well => well.Runs.Select(r => r.ShortSurveys),
                well => well.Runs.Select(r => r.RawSurveys),
                well => well.Runs.Select(r => r.RawSurveys.Select(x => x.CorrectedSurvey)),
                well => well.Runs.Select(r => r.RawSurveys.Select(x => x.CorrectedSurvey.BgsDataPoints)),

                well => well.Runs.Select(r => r.RawSurveys.Select(x => x.CorrectedSurvey.Values)),
                well => well.Runs.Select(r => r.RawSurveys.Select(x => x.CorrectedSurvey.UncertaintyValues)),
                well => well.Runs.Select(r => r.RawSurveys.Select(x => x.CorrectedSurvey.MaxSurveyRuleSetResponse.Select(z => z.ActionResults))),
                well => well.Runs.Select(r => r.RawSurveys.Select(x => x.CorrectedSurvey.MaxSurveyRuleSetResponse.Select(z => z.RulesResponse))),

            };
            return result;
        }

        public static void UpdateToolCodeParamsToSameReference(this Well well)
        {
            Dictionary<Guid, OdisseusToolCodeParams> toolCodeParams = new Dictionary<Guid, OdisseusToolCodeParams>();
            foreach (OdisseusToolCodeSection section in well.OdisseusToolCodeSections)
            {
                if (section.OdisseusToolCodeParams != null)
                {
                    if (toolCodeParams.ContainsKey(section.OdisseusToolCodeParams.Id))
                    {
                        section.OdisseusToolCodeParams = toolCodeParams[section.OdisseusToolCodeParams.Id];
                    }
                    else
                    {
                        toolCodeParams.Add(section.OdisseusToolCodeParams.Id, section.OdisseusToolCodeParams);
                    }
                }
            }
        }

        public static void UpdatePreConditionToSameReference(this Well well)
        {
            foreach (Solution solution in well.AllSolutions)
            {
                if (solution.ASARules != null && solution.ASAPreconditionRules != null)
                {
                    foreach (MaxSurveyRule rule in solution.ASARules)
                    {
                        rule.PreConditionRule = solution.ASAPreconditionRules.FirstOrDefault(r => r.PreConditionMapId == rule.PreConditionMapId);
                    }
                }
            }
        }

        public static void UpdateObservatoryStationToSameReference(this Well well)
        {
            Dictionary<Guid, ObservatoryStation> stations = new Dictionary<Guid, ObservatoryStation>();
            foreach (Solution solution in well.AllSolutions)
            {
                if (solution.ObservatoryStation != null)
                {
                    if (stations.ContainsKey(solution.ObservatoryStation.Id))
                    {
                        solution.ObservatoryStation = stations[solution.ObservatoryStation.Id];
                    }
                    else
                    {
                        stations.Add(solution.ObservatoryStation.Id, solution.ObservatoryStation);
                    }
                }
            }
        }

        private static string GetRunFilter(this Well well, Run run)
        {
            if (string.IsNullOrEmpty(run.SerialNumber))
            {
                return run.RunNumber;
            }
            return run.RunNumber + MxSConstants.RunFilterSplitterChar + run.SerialNumber;
        }

        public static string GenerateWayPointName(this Well well, string prefix)
        {
            string fullname;
            bool found = false;
            int index = 1;

            do
            {
                fullname = string.Format("{0} {1}", prefix, index);
                Waypoint wayPoint = well.Waypoints.Find(x => x.Name == fullname);
                found = wayPoint != null;
                index++;
            } while (found);
            string result = !found ? fullname : string.Empty;
            return result;
        }

        private static int GetNearestIndex(List<CorrectedSurvey> correctedSurveys, CorrectedSurvey survey)
        {
            List<CorrectedSurvey> filteredList = correctedSurveys.Where(c => c.Depth < survey.Depth).ToList();
            if (filteredList.Count > 0)
            {
                return filteredList.Count;
            }
            return -1;
        }

        private static CorrectedSurvey HandleShortSurveysForPreviousSurvey(this Well well, CorrectedSurvey correctedSurvey, CorrectedSurvey previousSurvey)
        {
            double startDepth = previousSurvey == null ? double.MinValue : previousSurvey.Depth;
            List<ShortSurvey> potentialShortSurveys = well.AllShortSurveys.Where(s => s.Depth > startDepth &&
                                                                                    s.Depth < correctedSurvey.Depth &&
                                                                                        s.Latitude.HasValue && s.Longitude.HasValue &&
                                                                                            s.SurveyType == MxSSurveyType.Definitive).OrderBy(x => x.Depth).ToList();
            if (potentialShortSurveys.Any())
            {
                previousSurvey = new CorrectedSurvey(potentialShortSurveys.Last());
                previousSurvey.AziErrorAzimuth = previousSurvey.SolAzm.Value;
                previousSurvey.AziErrorInclination = previousSurvey.SolInc.Value;
            }

            return previousSurvey;
        }

        private static string GenerateOdisseusToolCodeSectionName(this Well well, string prefix)
        {
            string fullname;
            bool found = false;
            int index = 1;

            do
            {
                fullname = string.Format("{0} {1}", prefix, index);
                OdisseusToolCodeSection wayPoint = well.OdisseusToolCodeSections.Find(x => x.Customer == fullname && x.State != MxSState.Deleted);
                found = wayPoint != null;
                index++;
            } while (found);
            string result = !found ? fullname : string.Empty;
            return result;
        }

        private static bool ValidateNorthingEasting(this Well well)
        {
            return !double.IsNaN(well.Northing) && !double.IsNaN(well.Easting);
        }

        private static bool ValidateDateTime(DateTime toVali)
        {
            return Math.Abs(toVali.Year - DateTime.Now.Year) < 150;
        }

        public static void AddForeignKey(this Well well)
        {
            if (well.Waypoints.Any() && well.Waypoints.Count > 0)
            {
                foreach (var waypoint in well.Waypoints)
                {
                    waypoint.AddForeignKey(well);
                }
            }
            if (well.Runs.Any() && well.Runs.Count > 0)
            {
                foreach (var run in well.Runs)
                {
                    run.AddForeignKey(well);
                }
            }
            if (well.OdisseusToolCodeSections.Any() && well.OdisseusToolCodeSections.Count > 0)
            {
                foreach (var odisseus in well.OdisseusToolCodeSections)
                {
                    odisseus.AddForeignKey(well);
                }
            }
        }
    }
}
