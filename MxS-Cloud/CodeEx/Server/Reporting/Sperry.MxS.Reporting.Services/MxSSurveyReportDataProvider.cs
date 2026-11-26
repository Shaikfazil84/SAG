using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Reporting.Common.Constants;
using Sperry.MxS.Reporting.Common.Interfaces;
using Sperry.MxS.Reporting.Common.Models.XmlDataDefinition;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Hal.Core.XmlDocumentExtensions;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Reporting.Common.Extensions;
using Sperry.MxS.Reporting.Common.Models;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Models.CustomerReport;

namespace Sperry.MxS.Reporting.Services
{
    [Export(typeof(IMxSCustomerReportDataProvider))]
    public class MxSSurveyReportDataProvider : IMxSCustomerReportDataProvider
    {
        //TODO - There is no consolidated list of Charts. We need to figure out a better way to get list of Charts
        private List<string> _chartsSupported = new List<string>()
        {
            "CHART_IMAGE_Dip",
            "CHART_IMAGE_Inc",
            "CHART_IMAGE_Azimuth",
            "CHART_IMAGE_BTotal",
            "CHART_IMAGE_GtHsg",
            "CHART_IMAGE_GTotal",
            "CHART_IMAGE_Declination",
            "CHART_IMAGE_BtDip",
            "CHART_IMAGE_BgBhDepth",
            "CHART_IMAGE_IFS_IncSm",
            "CHART_IMAGE_IFS_IncComp",
            "CHART_IMAGE_IFS_NMeas",
            "CHART_IMAGE_IFS_IncRes",
            "CHART_IMAGE_IFS_TVDComp",
            "CHART_IMAGE_IFS_dPosition",
            "CHART_IMAGE_IFS_Displacement",
            "CHART_IMAGE_IFS_AziSm",
            "CHART_IMAGE_IFS_AziComp",
            "CHART_IMAGE_IFS_AziRes"
        };

        private Dictionary<string, PropertyInfo> _wellParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _correctedSurveyParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _rawSurveyParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _planSurveyParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _runParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _solutionParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _ifr1ParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _mfmParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _ifsInputParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _ifsFinalSurveyParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _ifsMwdSurveyParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _ifsFilteredCiParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _ifsSmoothedCiParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _ifsInterpolatedMwdParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _ifsTiedIncParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _ifsConfigurationParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();
        private Dictionary<string, PropertyInfo> _ifsMwdStationParametersToPropertyInfos = new Dictionary<string, PropertyInfo>();


        private List<string> _specialHandlingProperties = new List<string>() { "Latitude", "Longitude", "WgsLatitude", "WgsLongitude" };

        private string _reportMetaData = "";
        IMxSCustomerReportImageProvider customerReportImageProvider;

        private readonly ILogger _logger;

        [ImportingConstructor]
        public MxSSurveyReportDataProvider(IMxSCustomerReportImageProvider customerReportImageProvider,ILoggerFactory loggerFactory)
        {
            this.customerReportImageProvider = customerReportImageProvider;
            InitPropertiesCollection();
             _logger = loggerFactory.CreateLogger<MxSSurveyReportDataProvider>();
        }

        private void InitPropertiesCollection()
        {
            _wellParametersToPropertyInfos = typeof(Well).GetSimpleTypeProperties("", "");
            _correctedSurveyParametersToPropertyInfos = typeof(CorrectedSurvey).GetSimpleTypeProperties("", "");
            typeof(ShortSurvey).GetSimpleTypeProperties("", "");
            _rawSurveyParametersToPropertyInfos = typeof(RawSurvey).GetSimpleTypeProperties("", "");
            _planSurveyParametersToPropertyInfos = typeof(PlanSurvey).GetSimpleTypeProperties("", "");
            _runParametersToPropertyInfos = typeof(Run).GetSimpleTypeProperties("", "");
            _solutionParametersToPropertyInfos = typeof(Solution).GetSimpleTypeProperties("", "");
            _mfmParametersToPropertyInfos = typeof(Waypoint).GetSimpleTypeProperties("", "");
            _ifr1ParametersToPropertyInfos = typeof(Waypoint).GetSimpleTypeProperties("", "");
            _ifsInputParametersToPropertyInfos = typeof(IfsInput).GetSimpleTypeProperties("", "");
            _ifsFinalSurveyParametersToPropertyInfos = typeof(IfsFinalSurvey).GetSimpleTypeProperties("", "");
            _ifsMwdSurveyParametersToPropertyInfos = typeof(IfsMwdSurvey).GetSimpleTypeProperties("", "");
            _ifsFilteredCiParametersToPropertyInfos = typeof(IfsCalcFilteredCi).GetSimpleTypeProperties("", "");
            _ifsSmoothedCiParametersToPropertyInfos = typeof(IfsCalcSmoothedCi).GetSimpleTypeProperties("", "");
            _ifsInterpolatedMwdParametersToPropertyInfos = typeof(IfsCalcInterpolatedMwd).GetSimpleTypeProperties("", "");
            _ifsTiedIncParametersToPropertyInfos = typeof(IfsCalcTiedInc).GetSimpleTypeProperties("", "");
            _ifsConfigurationParametersToPropertyInfos = typeof(IfsSession).GetSimpleTypeProperties("", "");
            _ifsMwdStationParametersToPropertyInfos = typeof(IfsMwdStation).GetSimpleTypeProperties("", "");
        }

        public string GetMetaData(Well well, List<CustomerImages> customerImages = null)
        {
            Report reportData = new Report();
            var unitSystem = well.UnitSystem;
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.WELL_NAME, _wellParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_Run_NAME, _runParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_Solution_NAME, _solutionParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_CorrectedSurvey_NAME, _correctedSurveyParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_RawSurvey_NAME, _rawSurveyParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_PlanSurvey_NAME, _planSurveyParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_IFR1_NAME, _ifr1ParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_MFM_NAME, _mfmParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_IFSInput_NAME, _ifsInputParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats, limitToTwoDecimals: true));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_IFSFinalSurvey_NAME, _ifsFinalSurveyParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats, limitToTwoDecimals: true));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_IFSMWDSurvey_NAME, _ifsMwdSurveyParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats, limitToTwoDecimals: true));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_IFSFilteredCi_NAME, _ifsFilteredCiParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats, limitToTwoDecimals: true));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_IFSSmoothedCi_NAME, _ifsSmoothedCiParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats, limitToTwoDecimals: true));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_IFSInterpolatedMwd_NAME, _ifsInterpolatedMwdParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats, limitToTwoDecimals: true));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_IFSTiedInc_NAME, _ifsTiedIncParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats, limitToTwoDecimals: true));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_IFSConfiguration_NAME, _ifsConfigurationParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats, limitToTwoDecimals: true));
            reportData.MetaData.AddRange(GetMetaDataList(MxSSurveyReportDataProviderConstants.TABLE_IFSMWDStation_NAME, _ifsMwdStationParametersToPropertyInfos, unitSystem, SurveyFormatConstant.ReportFormats, limitToTwoDecimals: true));

            AddImagesMetaData(well, reportData, customerImages);
            return GetXMLString(reportData);
        }

        public bool CreateReportDataFile(Well well, string outputFilePath, ReportParameters reportParameters, List<CustomerImages> customerImages, IfsResultsResponse ifsResults = null)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                _reportMetaData = GetMetaData(well, customerImages);
                doc.LoadXmlString(_reportMetaData);
                AddDataNodesToXmlDoc(well, ref doc, reportParameters, ifsResults);
                doc.Save(outputFilePath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(0, ex, "Error on CreateReportDataFile");
            }
            return false;
        }

        public void ResetImageCacheForWell(Guid wellId)
        {
            customerReportImageProvider.ResetImageCacheForWell(wellId);
        }

        private void AddDataNodesToXmlDoc(Well well, ref XmlDocument doc, ReportParameters reportParameters, IfsResultsResponse ifsResults)
        {
            XmlNode reportNode = doc.SelectSingleNode("Report");
            XmlElement dataElement = doc.CreateElement("Data");
            AddWellData(well, doc, ref dataElement);
            AddCorrectedSurveyData(well, doc, ref dataElement, reportParameters);
            AddFullCorrectedSurveyData(well, doc, ref dataElement, reportParameters);
            AddShortCorrectedSurveyData(well, doc, ref dataElement, reportParameters);
            AddPlanSurveyData(well, doc, ref dataElement);
            AddRawSurveyData(well, doc, ref dataElement);
            AddRunData(well, doc, ref dataElement);
            AddSolutionData(well, doc, ref dataElement);
            AddMFMData(well, doc, ref dataElement);
            AddIFR1Data(well, doc, ref dataElement);
            // Start Depth is per run: on unless that run's IFS checkbox was unchecked.
            Guid? ifsRunId = ifsResults?.Configuration?.RunId;
            bool applyIfsStartDepth = !(ifsRunId.HasValue && (reportParameters?.IfsStartDepthDisabledRunIds?.Contains(ifsRunId.Value) ?? false));
            AddIfsData(ifsResults, doc, well.UnitSystem, ref dataElement, applyIfsStartDepth);
            reportNode?.AppendChild(dataElement);
        }

        private void AddIfsData(IfsResultsResponse ifsResults, XmlDocument doc, MxSUnitSystemEnum unitSystem, ref XmlElement dataElement, bool applyStartDepth)
        {
            if (ifsResults == null)
            {
                return;
            }

            // Same rule as the IFS Results tab "Start Depth" checkbox: hide rows above Configuration.StartDepth.
            double startDepth = applyStartDepth ? (ifsResults.Configuration?.StartDepth ?? double.MinValue) : double.MinValue;

            XmlElement ifsElement = doc.CreateElement(MxSSurveyReportDataProviderConstants.IFS_ELEMENT_NAME);
            foreach (var input in (ifsResults.Inputs ?? new List<IfsInput>()).Where(r => r.Depth >= startDepth))
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_IFSInput_NAME, input, _ifsInputParametersToPropertyInfos, doc, unitSystem, ref ifsElement, limitToTwoDecimals: true);
            }

            foreach (var survey in (ifsResults.Results?.FinalSurvey ?? new List<IfsFinalSurvey>()).Where(r => r.Depth >= startDepth))
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_IFSFinalSurvey_NAME, survey, _ifsFinalSurveyParametersToPropertyInfos, doc, unitSystem, ref ifsElement, limitToTwoDecimals: true);
            }

            foreach (var survey in (ifsResults.Results?.MwdSurvey ?? new List<IfsMwdSurvey>()).Where(r => r.Depth >= startDepth))
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_IFSMWDSurvey_NAME, survey, _ifsMwdSurveyParametersToPropertyInfos, doc, unitSystem, ref ifsElement, limitToTwoDecimals: true);
            }

            foreach (var row in (ifsResults.CalcOutput?.FilteredCi ?? new List<IfsCalcFilteredCi>()).Where(r => r.Depth >= startDepth))
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_IFSFilteredCi_NAME, row, _ifsFilteredCiParametersToPropertyInfos, doc, unitSystem, ref ifsElement, limitToTwoDecimals: true);
            }

            foreach (var row in (ifsResults.CalcOutput?.SmoothedCi ?? new List<IfsCalcSmoothedCi>()).Where(r => r.Depth >= startDepth))
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_IFSSmoothedCi_NAME, row, _ifsSmoothedCiParametersToPropertyInfos, doc, unitSystem, ref ifsElement, limitToTwoDecimals: true);
            }

            foreach (var row in (ifsResults.CalcOutput?.InterpolatedMwd ?? new List<IfsCalcInterpolatedMwd>()).Where(r => r.Depth >= startDepth))
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_IFSInterpolatedMwd_NAME, row, _ifsInterpolatedMwdParametersToPropertyInfos, doc, unitSystem, ref ifsElement, limitToTwoDecimals: true);
            }

            foreach (var row in (ifsResults.CalcOutput?.TiedInc ?? new List<IfsCalcTiedInc>()).Where(r => r.Depth >= startDepth))
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_IFSTiedInc_NAME, row, _ifsTiedIncParametersToPropertyInfos, doc, unitSystem, ref ifsElement, limitToTwoDecimals: true);
            }

            if (ifsResults.Configuration != null)
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_IFSConfiguration_NAME, ifsResults.Configuration, _ifsConfigurationParametersToPropertyInfos, doc, unitSystem, ref ifsElement, limitToTwoDecimals: true);
            }

            foreach (var station in ifsResults.MwdData ?? new List<IfsMwdStation>())
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_IFSMWDStation_NAME, station, _ifsMwdStationParametersToPropertyInfos, doc, unitSystem, ref ifsElement, limitToTwoDecimals: true);
            }

            AddIfsChartData(ifsResults, doc, ref ifsElement, applyStartDepth);

            if (ifsElement.HasChildNodes)
            {
                dataElement.AppendChild(ifsElement);
            }
        }

        // Emits one flat table per IFS chart (X = Depth), pre-joining/computing the same series the IFS Charts screen builds client-side.
        private void AddIfsChartData(IfsResultsResponse ifs, XmlDocument doc, ref XmlElement ifsElement, bool applyStartDepth)
        {
            XmlElement parent = ifsElement;

            // Match the UI's "Start Depth" checkbox — when on, drop data above the session StartDepth.
            double startDepth = applyStartDepth ? (ifs.Configuration?.StartDepth ?? 0.0) : double.MinValue;

            var filtered = ifs.CalcOutput?.FilteredCi ?? new List<IfsCalcFilteredCi>();
            var smoothed = ifs.CalcOutput?.SmoothedCi ?? new List<IfsCalcSmoothedCi>();
            var tied = ifs.CalcOutput?.TiedInc ?? new List<IfsCalcTiedInc>();
            var mwdStations = ifs.MwdData ?? new List<IfsMwdStation>();
            var finalSurvey = ifs.Results?.FinalSurvey ?? new List<IfsFinalSurvey>();
            var mwdSurvey = ifs.Results?.MwdSurvey ?? new List<IfsMwdSurvey>();

            void Put(Dictionary<double, double> map, double? depth, double? val)
            {
                if (depth.HasValue && val.HasValue && depth.Value >= startDepth) map[depth.Value] = val.Value;
            }

            var fInc = new Dictionary<double, double>();
            var fAz = new Dictionary<double, double>();
            foreach (var r in filtered) { Put(fInc, r.Depth, r.Inc); Put(fAz, r.Depth, r.Az); }

            var sInc = new Dictionary<double, double>();
            var sNMeas = new Dictionary<double, double>();
            var sAz = new Dictionary<double, double>();
            foreach (var r in smoothed) { Put(sInc, r.Depth, r.IncSm); Put(sNMeas, r.Depth, r.NMeas); Put(sAz, r.Depth, r.AzSm); }

            var tInc = new Dictionary<double, double>();
            var tAz = new Dictionary<double, double>();
            foreach (var r in tied) { Put(tInc, r.Depth, r.IncSmTie); Put(tAz, r.Depth, r.AzSmTie); }

            var mInc = new Dictionary<double, double>();
            var mAz = new Dictionary<double, double>();
            foreach (var r in mwdStations) { Put(mInc, r.Depth, r.Inc); Put(mAz, r.Depth, r.Az); }

            var finInc = new Dictionary<double, double>();
            var finAz = new Dictionary<double, double>();
            var finN = new Dictionary<double, double>();
            var finE = new Dictionary<double, double>();
            var finT = new Dictionary<double, double>();
            foreach (var r in finalSurvey) { Put(finInc, r.Depth, r.IncFinal); Put(finAz, r.Depth, r.AzFinal); Put(finN, r.Depth, r.North); Put(finE, r.Depth, r.East); Put(finT, r.Depth, r.TVD); }

            var msN = new Dictionary<double, double>();
            var msE = new Dictionary<double, double>();
            var msT = new Dictionary<double, double>();
            foreach (var r in mwdSurvey) { Put(msN, r.Depth, r.North); Put(msE, r.Depth, r.East); Put(msT, r.Depth, r.TVD); }

            double? Get(Dictionary<double, double> m, double d)
            {
                double v;
                return m.TryGetValue(d, out v) ? (double?)v : null;
            }

            IEnumerable<double> Depths(params Dictionary<double, double>[] maps)
            {
                var set = new SortedSet<double>();
                foreach (var m in maps)
                {
                    foreach (var k in m.Keys) set.Add(k);
                }
                return set;
            }

            void Emit(string table, double depth, params KeyValuePair<string, double?>[] cols)
            {
                XmlElement node = doc.CreateElement(table);
                node.SetAttribute(MxSSurveyReportDataProviderConstants.COLUMN_Depth, FormatChartValue(depth));
                foreach (var c in cols)
                {
                    if (c.Value.HasValue) node.SetAttribute(c.Key, FormatChartValue(c.Value.Value));
                }
                parent.AppendChild(node);
            }

            KeyValuePair<string, double?> KV(string k, double? v)
            {
                return new KeyValuePair<string, double?>(k, v);
            }

            double? Diff(double? a, double? b)
            {
                return (a.HasValue && b.HasValue) ? (double?)(a.Value - b.Value) : null;
            }

            // 1. Inc Sm
            foreach (var d in Depths(fInc, sInc))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartIncSm_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_FilteredInc, Get(fInc, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_SmoothedInc, Get(sInc, d)));

            // 2. Inc Comp
            foreach (var d in Depths(sInc, tInc, mInc))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartIncComp_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_Smoothed, Get(sInc, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_TiedToMWD, Get(tInc, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_MWDRawData, Get(mInc, d)));

            // 3. NMeas
            foreach (var d in Depths(sNMeas))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartNMeas_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_NMeasurements, Get(sNMeas, d)));

            // 4. Inc Res
            foreach (var d in Depths(finInc, mInc))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartIncRes_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_FinalInc, Get(finInc, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_MWDInc, Get(mInc, d)));

            // 5. TVD Comp
            foreach (var d in Depths(finT, msT))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartTVDComp_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_TVDFinal, Get(finT, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_TVDMWD, Get(msT, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_DeltaTVD, Diff(Get(finT, d), Get(msT, d))));

            // 6. North Comp
            foreach (var d in Depths(finN, msN))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartNorthComp_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_NorthFinal, Get(finN, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_NorthMWD, Get(msN, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_DeltaNorth, Diff(Get(finN, d), Get(msN, d))));

            // 7. East Comp
            foreach (var d in Depths(finE, msE))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartEastComp_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_EastFinal, Get(finE, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_EastMWD, Get(msE, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_DeltaEast, Diff(Get(finE, d), Get(msE, d))));

            // 8. dPosition
            foreach (var d in Depths(finN, finE, finT))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartdPosition_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_dNorth, Diff(Get(finN, d), Get(msN, d))), KV(MxSSurveyReportDataProviderConstants.COLUMN_dEast, Diff(Get(finE, d), Get(msE, d))), KV(MxSSurveyReportDataProviderConstants.COLUMN_dTVD, Diff(Get(finT, d), Get(msT, d))));

            // 9. Displacement
            foreach (var d in Depths(finN, finE, finT))
            {
                double? dN = Diff(Get(finN, d), Get(msN, d));
                double? dE = Diff(Get(finE, d), Get(msE, d));
                double? dT = Diff(Get(finT, d), Get(msT, d));
                double? horiz = (dN.HasValue && dE.HasValue) ? (double?)Math.Sqrt(dN.Value * dN.Value + dE.Value * dE.Value) : null;
                double? total = (dN.HasValue && dE.HasValue && dT.HasValue) ? (double?)Math.Sqrt(dN.Value * dN.Value + dE.Value * dE.Value + dT.Value * dT.Value) : null;
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartDisplacement_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_DeltaHorizontal, horiz), KV(MxSSurveyReportDataProviderConstants.COLUMN_DeltaTotal, total));
            }

            // 10. Azi Sm
            foreach (var d in Depths(fAz, sAz))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartAziSm_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_FilteredAzi, Get(fAz, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_SmoothedAzi, Get(sAz, d)));

            // 11. Azi Comp
            foreach (var d in Depths(sAz, tAz, mAz))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartAziComp_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_Smoothed, Get(sAz, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_TiedToMWD, Get(tAz, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_MWDRawData, Get(mAz, d)));

            // 12. Azi Res
            foreach (var d in Depths(finAz, mAz))
                Emit(MxSSurveyReportDataProviderConstants.TABLE_IFSChartAziRes_NAME, d, KV(MxSSurveyReportDataProviderConstants.COLUMN_FinalAzi, Get(finAz, d)), KV(MxSSurveyReportDataProviderConstants.COLUMN_MWDAzi, Get(mAz, d)));
        }

        private void AddWellData(Well well, XmlDocument doc, ref XmlElement dataElement)
        {
            AddDataNode(MxSSurveyReportDataProviderConstants.WELL_NAME, well, _wellParametersToPropertyInfos, doc, well.UnitSystem, ref dataElement);
        }

        private void AddCorrectedSurveyData(Well well, XmlDocument doc, ref XmlElement dataElement, ReportParameters reportParameters)
        {
            var allSurveys = new List<Tuple<double, DateTime, CorrectedSurvey>>();

            var correctedSurveys = reportParameters != null && reportParameters.IsDefinitiveSurveyOnly
                ? well.AllCorrectedSurveys.Where(cs => cs.SurveyType == MxSSurveyType.Definitive).ToList()
                : well.AllCorrectedSurveys.ToList();

            var shortSurveys = reportParameters != null && reportParameters.IsDefinitiveSurveyOnly
                ? well.AllShortSurveys.Where(cs => cs.SurveyType == MxSSurveyType.Definitive).ToList()
                : well.AllShortSurveys.ToList();

            if (correctedSurveys.Any())
            {
                allSurveys.AddRange(correctedSurveys.Select(correctedSurvey => new Tuple<double, DateTime, CorrectedSurvey>(correctedSurvey.Depth, correctedSurvey.DateTime, correctedSurvey)));
            }

            if (shortSurveys.Any())
            {
                allSurveys.AddRange(shortSurveys.Select(shortSurvey => new Tuple<double, DateTime, CorrectedSurvey>(shortSurvey.Depth, shortSurvey.DateTime, new CorrectedSurvey(shortSurvey))));
            }

            allSurveys = allSurveys.OrderBy(s => s.Item1).ThenBy(s => s.Item2).ToList();

            foreach (var survey in allSurveys)
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_CorrectedSurvey_NAME, survey.Item3, _correctedSurveyParametersToPropertyInfos, doc, well.UnitSystem, ref dataElement);
            }
        }

        private void AddFullCorrectedSurveyData(Well well, XmlDocument doc, ref XmlElement dataElement, ReportParameters reportParameters)
        {
            var allSurveys = new List<Tuple<double, DateTime, CorrectedSurvey>>();

            var correctedSurveys = reportParameters != null && reportParameters.IsDefinitiveSurveyOnly
                ? well.AllCorrectedSurveys.Where(cs => cs.SurveyType == MxSSurveyType.Definitive).ToList()
                : well.AllCorrectedSurveys.ToList();

            if (correctedSurveys.Any())
            {
                allSurveys.AddRange(correctedSurveys.Select(correctedSurvey => new Tuple<double, DateTime, CorrectedSurvey>(correctedSurvey.Depth, correctedSurvey.DateTime, correctedSurvey)));
            }

            allSurveys = allSurveys.OrderBy(s => s.Item1).ThenBy(s => s.Item2).ToList();
            foreach (var survey in allSurveys)
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_FullCorrectedSurvey_NAME, survey.Item3, _correctedSurveyParametersToPropertyInfos, doc, well.UnitSystem, ref dataElement);
            }
        }

        private void AddShortCorrectedSurveyData(Well well, XmlDocument doc, ref XmlElement dataElement, ReportParameters reportParameters)
        {
            var allSurveys = new List<Tuple<double, DateTime, CorrectedSurvey>>();

            var shortSurveys = reportParameters != null && reportParameters.IsDefinitiveSurveyOnly
                ? well.AllShortSurveys.Where(cs => cs.SurveyType == MxSSurveyType.Definitive).ToList()
                : well.AllShortSurveys.ToList();

            if (shortSurveys.Any())
            {
                allSurveys.AddRange(shortSurveys.Select(shortSurvey => new Tuple<double, DateTime, CorrectedSurvey>(shortSurvey.Depth, shortSurvey.DateTime, new CorrectedSurvey(shortSurvey))));
            }

            allSurveys = allSurveys.OrderBy(s => s.Item1).ThenBy(s => s.Item2).ToList();

            foreach (var survey in allSurveys)
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_ShortCorrectedSurvey_NAME, survey.Item3, _correctedSurveyParametersToPropertyInfos, doc, well.UnitSystem, ref dataElement);
            }
        }

        private void AddPlanSurveyData(Well well, XmlDocument doc, ref XmlElement dataElement)
        {
            foreach (PlanSurvey survey in well.AllPlanSurveys.OrderBy(s => s, new SurveyComparer()))
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_PlanSurvey_NAME, survey, _planSurveyParametersToPropertyInfos, doc, well.UnitSystem, ref dataElement);
            }
        }

        private void AddRawSurveyData(Well well, XmlDocument doc, ref XmlElement dataElement)
        {
            foreach (RawSurvey survey in well.AllRawSurveys.OrderBy(s => s, new SurveyComparer()))
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_RawSurvey_NAME, survey, _rawSurveyParametersToPropertyInfos, doc, well.UnitSystem, ref dataElement);
            }
        }

        private void AddRunData(Well well, XmlDocument doc, ref XmlElement dataElement)
        {
            foreach (Run run in well.Runs.OrderBy(r => r.RunNumber))
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_Run_NAME, run, _runParametersToPropertyInfos, doc, well.UnitSystem, ref dataElement);
            }
        }

        private void AddSolutionData(Well well, XmlDocument doc, ref XmlElement dataElement)
        {
            foreach (Solution solution in well.AllSolutions)
            {
                AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_Solution_NAME, solution, _solutionParametersToPropertyInfos, doc, well.UnitSystem, ref dataElement);
            }
        }

        private void AddMFMData(Well well, XmlDocument doc, ref XmlElement dataElement)
        {
            foreach (Waypoint waypoint in well.Waypoints.OrderBy(i => i, new SurveyComparer()))
            {
                if (waypoint.Type == MxSWaypointType.MFM)
                {
                    AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_MFM_NAME, waypoint, _mfmParametersToPropertyInfos, doc, well.UnitSystem, ref dataElement);
                }
            }
        }

        private void AddIFR1Data(Well well, XmlDocument doc, ref XmlElement dataElement)
        {
            foreach (Waypoint waypoint in well.Waypoints.OrderBy(i => i, new SurveyComparer()))
            {
                if (waypoint.Type == MxSWaypointType.IFR1)
                {
                    AddDataNode(MxSSurveyReportDataProviderConstants.TABLE_IFR1_NAME, waypoint, _ifr1ParametersToPropertyInfos, doc, well.UnitSystem, ref dataElement);
                }
            }
        }

        private void AddDataNode(string tableName, object data, Dictionary<string, PropertyInfo> propertyInfos, XmlDocument doc, MxSUnitSystemEnum unitSystem, ref XmlElement dataElement, bool limitToTwoDecimals = false)
        {
            XmlElement dataNode = doc.CreateElement(tableName);
            foreach (string parameter in propertyInfos.Keys)
            {
                if (IsSpecialHandling(parameter))
                {
                    dataNode.SetAttribute(parameter, GetValueFromSpecialHandling(parameter, propertyInfos[parameter].GetValue(data)));
                }
                else
                {
                    var actualValue = Convert.ToString(propertyInfos[parameter].GetValue(data));
                    var unitConvertedValue = FormatNumberHelper.ConvertAndFormatByTypeWhenNumber(actualValue, parameter, SurveyFormatConstant.ReportFormats, unitSystem, false);
                    var handledValue = HandleDecimalExponentialNotation(unitConvertedValue);
                    if (limitToTwoDecimals)
                    {
                        handledValue = LimitToTwoDecimals(handledValue);
                    }
                    dataNode.SetAttribute(parameter, handledValue);
                }
            }
            dataElement.AppendChild(dataNode);
        }

        private string LimitToTwoDecimals(string value)
        {
            if (double.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out double number) && !double.IsNaN(number))
            {
                return Math.Round(number, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture);
            }
            return value;
        }

        // Chart data columns are typed Decimal in the report DataSet, which can't parse exponential
        // notation (e.g. 9.99E-14). Emit chart values as plain fixed-point strings instead.
        private static string FormatChartValue(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value))
            {
                return "0";
            }
            try
            {
                return ((decimal)value).ToString(CultureInfo.InvariantCulture);
            }
            catch (OverflowException)
            {
                return value.ToString("0.######", CultureInfo.InvariantCulture);
            }
        }

        private bool IsSpecialHandling(string propertyName)
        {
            return _specialHandlingProperties.Contains(propertyName);
        }

        private string GetValueFromSpecialHandling(string propertyName, object value)
        {
            if (propertyName.Equals("Latitude") || propertyName.Equals("WgsLatitude"))
            {
                return CoordService.ToGeoLatitudeString(Convert.ToDouble(value));
            }
            else if (propertyName.Equals("Longitude") || propertyName.Equals("WgsLongitude"))
            {
                return CoordService.ToGeoLongitudeString(Convert.ToDouble(value));
            }
            return Convert.ToString(value);
        }

        private string HandleDecimalExponentialNotation(string unitConvertedValue)
        {
            double number;
            if (double.TryParse(unitConvertedValue, out number) && !double.IsNaN(number))
            {
                return Decimal.Parse(unitConvertedValue, NumberStyles.Any, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
            }
            return unitConvertedValue;
        }

        private List<ReportMetaData> GetMetaDataList(string tableWell, Dictionary<string, PropertyInfo> parametersToPropertyInfos, MxSUnitSystemEnum unitSystem, Dictionary<string, MxSFormatType> formatTypes, bool limitToTwoDecimals = false)
        {
            List<ReportMetaData> metaDataCollection = new List<ReportMetaData>();
            if (parametersToPropertyInfos != null)
            {
                foreach (string parameter in parametersToPropertyInfos.Keys)
                {
                    var metaData = new ReportMetaData() { Table = tableWell, Field = parameter, Label = parameter };
                    if (formatTypes != null && formatTypes.ContainsKey(parameter))
                    {
                        var unitInfo = FormatHelper.GetPrecision(formatTypes[parameter], unitSystem);
                        metaData.Unit_Label = unitInfo.UnitName;
                        // Metadata decimal_places drives the rendered precision; cap IFS tables at 2.
                        metaData.Decimal_Places = limitToTwoDecimals ? Math.Min(unitInfo.Precision, 2) : unitInfo.Precision;
                    }
                    metaDataCollection.Add(metaData);
                }
            }
            return metaDataCollection;
        }

        private void AddImagesMetaData(Well well, Report reportData, List<CustomerImages> customerImages = null)
        {
            reportData.From_App = new ReportFromApp();
            reportData.From_App.Plots = new List<ReportPlot>();
            foreach (string chart in _chartsSupported)
            {
                reportData.From_App.Plots.Add(new ReportPlot() { Name = chart, Path = "" });
            }

            foreach (var plot in customerReportImageProvider.GetAll(well.Id, customerImages))
            {
                reportData.From_App.Plots.Add(new ReportPlot() { Name = plot.Name.StripFileExtension(), Path = plot.FullName });
            }
        }

        private string GetXMLString(Report reportData)
        {
            var stringwriter = new System.IO.StringWriter();
            var serializer = new XmlSerializer(reportData.GetType());
            serializer.Serialize(stringwriter, reportData);
            return stringwriter.ToString();
        }
    }
}
