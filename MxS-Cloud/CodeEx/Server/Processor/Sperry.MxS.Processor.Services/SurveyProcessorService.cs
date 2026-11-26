using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Sperry.MxS.Processor.ASA.Interfaces;
using Sperry.MxS.Processor.Odisseus.Modules;
using Sperry.MxS.Processor.Services.AlgorithmProcessors;
using Sperry.MxS.Processor.Services.Helpers;
using Sperry.MxS.Processor.Common.Helpers;
using Sperry.MxS.Processor.Common.Helper;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Extensions;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Workbench.Icarus.Base;
using Sperry.MxS.Core.Common.Models.Workbench;
using Sperry.MxS.Core.Common.Models.Workbench.Cazandra;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Processor.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.Processor.Common.Extensions;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Utilities;
using Sperry.MxS.Core.Common.Models.ASA;
using MaxSurvey.Core.Common.Enums;
using Sperry.MxS.Core.Common.Results;
using Microsoft.AspNetCore.Http;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using NPOI.SS.Formula.Functions;
using Sperry.MxS.Core.Common.Models.Template;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Interfaces.ISurveyImporter;
using System.Data;
using DocumentFormat.OpenXml.Spreadsheet;
using Run = Sperry.MxS.Core.Common.Models.Run;
using DocumentFormat.OpenXml.Drawing.Charts;
using DataTable = System.Data.DataTable;
using Sperry.MxS.Core.Common.Models.Security;
using Microsoft.Extensions.Logging;

namespace MaxSurvey.Core.SurveyProcessor
{
    public class SurveyProcessorService : ISurveyProcessorService
    {
        private readonly IMxSBgsHyperCubeService _bgsHyperCubeService;

        private SurveyValidator _surveyValidator = new SurveyValidator();
        private RawProcessor _rawProcessor;
        private MFMProcessor _mfmProcessor;
        private IFRProcessor _ifrProcessor;
        private IFR2Processor _ifr2Processor;
        private IcaProcessor _icaProcessor;
        private CazProcessor _cazProcessor;
        private AziErrorProcessor _aziErrorProcessor;
        private UncertProcessor _uncertProcessor;
        private readonly IAsaRuleEngineProvider _ruleEngineProvider;
        private readonly IMxSObservatoryRepository _observatoryService;
        private const int MinimumRequiredReferenceCount = 3;
        private readonly ILogger<SurveyProcessorService> _logger;

        private IHttpContextAccessor _httpContextAccessor;
        private readonly IMxSProcessorTokenService _tokenService;
        private IMxSWebAppCommunicator _mxSWebAppCommunicator;
        private IMxSCoordSysCommunicator _mxSCoordSysCommunicator;
        private IMxSServerExcelImportService _serverExcelImportService;
        private IMxSPreviewHelperService _previewHelperService;
        private IMxSImportTemplateDataFormatter _importTemplateDataFormatter;
        private IMxSExportImportRepository _mxSExportImportRepository;
        private ICloudObservatoryService _cloudObservatoryService;
        private object _lock = new object();

        //public SurveyProcessorService(IAsaRuleEngineProvider ruleEngineProvider, IMxSBgsHyperCubeService bgsHyperCubeService)
        //{
        //    _ruleEngineProvider = ruleEngineProvider;
        //    _bgsHyperCubeService = bgsHyperCubeService;
        //    InitializeProcessors();
        //}

        //ToDo: Kiran - The above constructor needs to be enabled with IMxSBgsHyperCubeService
        public SurveyProcessorService(IAsaRuleEngineProvider ruleEngineProvider, IHttpContextAccessor httpContextAccessor, IMxSWebAppCommunicator mxSWebAppCommunicator, IMxSServerExcelImportService serverExcelImportService, IMxSPreviewHelperService previewHelperService, IMxSImportTemplateDataFormatter importTemplateDataFormatter, IMxSExportImportRepository mxSExportImportRepository, IMxSObservatoryRepository mxSObservatoryRepository, ILogger<SurveyProcessorService> logger,IMxSCoordSysCommunicator mxSCoordSysCommunicator, ICloudObservatoryService cloudObservatoryService, IMxSProcessorTokenService tokenService)
        {
            _ruleEngineProvider = ruleEngineProvider;
            _bgsHyperCubeService = null;
            _httpContextAccessor = httpContextAccessor;
            _mxSWebAppCommunicator = mxSWebAppCommunicator;
            _mxSCoordSysCommunicator = mxSCoordSysCommunicator;
            _serverExcelImportService = serverExcelImportService;
            _previewHelperService = previewHelperService;
            _importTemplateDataFormatter = importTemplateDataFormatter;
            _mxSExportImportRepository = mxSExportImportRepository;
            _observatoryService = mxSObservatoryRepository;
            _tokenService = tokenService;
            _logger = logger;

            // Initialize processors AFTER all dependencies are assigned
            InitializeProcessors();
            _cloudObservatoryService = cloudObservatoryService;
        }

        private void InitializeProcessors()
        {
            _rawProcessor = new RawProcessor();
            _mfmProcessor = new MFMProcessor();
            _ifrProcessor = new IFRProcessor(_bgsHyperCubeService, _mxSCoordSysCommunicator);
            _ifr2Processor = new IFR2Processor();
            _icaProcessor = new IcaProcessor();
            _cazProcessor = new CazProcessor();
            _aziErrorProcessor = new AziErrorProcessor(_mxSCoordSysCommunicator);
            _uncertProcessor = new UncertProcessor();
        }
        public void ProcessSurveys(IList<CorrectedSurvey> unfilteredCorrectedSurveys, IMxSProcessingOptions processingOptions, CancellationTokenSource cancellationTokenSource = null)
        {
            if (unfilteredCorrectedSurveys == null)
            {
                throw new ArgumentNullException("Invalid parameters to process surveys");
            }
            if (unfilteredCorrectedSurveys.Count == 0)
            {
                return;
            }
            SortTheSurveys(unfilteredCorrectedSurveys);
            IList<CorrectedSurvey> processedCorrectedSurveys = null;
            List<CorrectedSurvey> filteredCorrectedSurveys = unfilteredCorrectedSurveys.Where(c => c.RawSurvey != null && !c.RawSurvey.IsShortSurvey()).ToList();

            if (processingOptions.IsProcessPositionOnly)
            {
                if (unfilteredCorrectedSurveys != null && unfilteredCorrectedSurveys.Any())
                {
                    ClearPositionValues(unfilteredCorrectedSurveys);
                    PopulateSolutionValuesForShortSurveys(unfilteredCorrectedSurveys);
                    UpdatePositionCalculations(unfilteredCorrectedSurveys.Where(cs => cs.SurveyType == MxSSurveyType.Definitive).ToList(), processingOptions);
                }
            }
            else if (processingOptions.IsProcessUncertainityOnly)
            {
                if (unfilteredCorrectedSurveys != null && unfilteredCorrectedSurveys.Any())
                {
                    ClearUncertainityValues(unfilteredCorrectedSurveys);
                    CalculateUncertaintyValues(unfilteredCorrectedSurveys.Where(cs => cs.SurveyType == MxSSurveyType.Definitive).ToList());
                }
            }
            else
            {
                if (filteredCorrectedSurveys.Count > 0)
                {
                    UpdateSolutionAndNFInCorrectedSurveys(filteredCorrectedSurveys);
                    processedCorrectedSurveys = ProcessSurveysWithBasicAlgorithms(filteredCorrectedSurveys, processingOptions, cancellationTokenSource);
                    ProcessMSACalculations(processedCorrectedSurveys, processingOptions, cancellationTokenSource);
                    CalculateDeltaQCValues(processedCorrectedSurveys, processingOptions, cancellationTokenSource);
                    if (processingOptions.RunASA)
                    {
                        RunASAAction(processedCorrectedSurveys);
                    }
                }

                ClearPositionValues(unfilteredCorrectedSurveys);
                ClearUncertainityValues(unfilteredCorrectedSurveys);

                if (unfilteredCorrectedSurveys != null && unfilteredCorrectedSurveys.Any())
                {
                    PopulateSolutionValuesForShortSurveys(unfilteredCorrectedSurveys);
                    UpdatePositionCalculations(unfilteredCorrectedSurveys.Where(cs => cs.SurveyType == MxSSurveyType.Definitive).ToList(), processingOptions);
                    CalculateUncertaintyValues(unfilteredCorrectedSurveys.Where(cs => cs.SurveyType == MxSSurveyType.Definitive).ToList());
                }


            }
            foreach (var correctedSurvey in unfilteredCorrectedSurveys)
            {
                correctedSurvey.ProcessedTime = DateTime.Now.ToUniversalTime();
            }
        }

        private void ClearPositionValues(IList<CorrectedSurvey> unfilteredCorrectedSurveys)
        {
            Well well = unfilteredCorrectedSurveys.FirstOrDefault().GetWell();
            foreach (CorrectedSurvey correctedSurvey in unfilteredCorrectedSurveys)
            {
                correctedSurvey.ResetPositionValues();
                if (correctedSurvey.RawSurvey != null && correctedSurvey.RawSurvey.IsShortSurvey())
                {
                    var matchedShortSurvey = well.AllShortSurveys.FirstOrDefault(s => s.Depth.CompareDouble(correctedSurvey.Depth));
                    if (matchedShortSurvey != null)
                    {
                        matchedShortSurvey.ResetPositionValues();
                    }
                }
            }
        }

        private void ClearUncertainityValues(IList<CorrectedSurvey> unfilteredCorrectedSurveys)
        {
            Well well = unfilteredCorrectedSurveys.FirstOrDefault().GetWell();
            foreach (CorrectedSurvey correctedSurvey in unfilteredCorrectedSurveys)
            {
                correctedSurvey.ResetUncertainityValues();
                if (correctedSurvey.RawSurvey != null && correctedSurvey.RawSurvey.IsShortSurvey())
                {
                    var matchedShortSurvey = well.AllShortSurveys.FirstOrDefault(s => s.Depth.CompareDouble(correctedSurvey.Depth));
                    if (matchedShortSurvey != null)
                    {
                        matchedShortSurvey.ResetUncertainityValues();
                    }
                }
            }
        }

        private void PopulateSolutionValuesForShortSurveys(IList<CorrectedSurvey> unfilteredCorrectedSurveys)
        {
            try
            {
                foreach (CorrectedSurvey correctedSurvey in unfilteredCorrectedSurveys)
                {
                    if (correctedSurvey.RawSurvey != null && correctedSurvey.RawSurvey.IsShortSurvey())
                    {
                        if (correctedSurvey.RawSurvey.Inclination.HasValue && correctedSurvey.RawSurvey.Azimuth.HasValue)
                        {
                            correctedSurvey.SolInc = correctedSurvey.RawSurvey.Inclination;
                            correctedSurvey.SolAzm = correctedSurvey.RawSurvey.Azimuth;
                        }
                        else
                        {
                            Well well = correctedSurvey.GetWell();
                            if (well != null)
                            {
                                var matchedShortSurvey = well.AllShortSurveys.FirstOrDefault(s => s.Depth.CompareDouble(correctedSurvey.Depth));
                                if (matchedShortSurvey != null)
                                {
                                    correctedSurvey.SolInc = matchedShortSurvey.Inclination;
                                    correctedSurvey.SolAzm = matchedShortSurvey.Azimuth;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        public CorrectedSurvey CalculateUncertaintyValues(IList<CorrectedSurvey> correctedSurveys)
        {
            try
            {
                if (correctedSurveys != null && correctedSurveys.Any())
                {
                    var sortedCorrectedSurveys = correctedSurveys.OrderBy(s => s.Depth).ThenBy(s => s.DateTime).ToList();
                    _uncertProcessor.CalculateUncert(sortedCorrectedSurveys);
                    PopulateUncertaintyValuesForShortSurveys(sortedCorrectedSurveys);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return null;
        }

        private void PopulateUncertaintyValuesForShortSurveys(IList<CorrectedSurvey> correctedSurveys)
        {
            var well = correctedSurveys.FirstOrDefault().GetWell();
            if (well != null)
            {
                List<ShortSurvey> shortSurveys = well.AllShortSurveys.Where(s => s.Enabled && s.SurveyType == MxSSurveyType.Definitive).ToList();
                foreach (CorrectedSurvey correctedSurvey in correctedSurveys)
                {
                    if (correctedSurvey.RawSurvey.IsShortSurvey())
                    {
                        var matchedShortSurvey = shortSurveys.FirstOrDefault(s => s.Depth.CompareDouble(correctedSurvey.Depth));
                        if (matchedShortSurvey != null)
                        {
                            matchedShortSurvey.SigmaN = correctedSurvey.UncertaintySigmaN;
                            matchedShortSurvey.SigmaE = correctedSurvey.UncertaintySigmaE;
                            matchedShortSurvey.SigmaV = correctedSurvey.UncertaintySigmaV;
                            matchedShortSurvey.SigmaL = correctedSurvey.UncertaintySigmaL;
                            matchedShortSurvey.SigmaH = correctedSurvey.UncertaintySigmaH;
                            matchedShortSurvey.SigmaA = correctedSurvey.UncertaintySigmaA;
                            matchedShortSurvey.BiasN = correctedSurvey.UncertaintyBiasN;
                            matchedShortSurvey.BiasE = correctedSurvey.UncertaintyBiasE;
                            matchedShortSurvey.BiasV = correctedSurvey.UncertaintyBiasV;
                            matchedShortSurvey.BiasH = correctedSurvey.UncertaintyBiasH;
                            matchedShortSurvey.BiasL = correctedSurvey.UncertaintyBiasL;
                            matchedShortSurvey.BiasA = correctedSurvey.UncertaintyBiasA;
                            matchedShortSurvey.CorrHL = correctedSurvey.UncertaintyCorrHL;
                            matchedShortSurvey.CorrHA = correctedSurvey.UncertaintyCorrHA;
                            matchedShortSurvey.CorrLA = correctedSurvey.UncertaintyCorrLA;
                            matchedShortSurvey.HMajSA = correctedSurvey.UncertaintyHMajSA;
                            matchedShortSurvey.HMinSA = correctedSurvey.UncertaintyHMinSA;
                            matchedShortSurvey.RotAng = correctedSurvey.UncertaintyRotAng;
                            matchedShortSurvey.SemiAx1 = correctedSurvey.UncertaintySemiAx1;
                            matchedShortSurvey.SemiAx2 = correctedSurvey.UncertaintySemiAx2;
                            matchedShortSurvey.SemiAx3 = correctedSurvey.UncertaintySemiAx3;
                            matchedShortSurvey.CovNN = correctedSurvey.UncertaintyCovNN;
                            matchedShortSurvey.CovNE = correctedSurvey.UncertaintyCovNE;
                            matchedShortSurvey.CovNV = correctedSurvey.UncertaintyCovNV;
                            matchedShortSurvey.CovEE = correctedSurvey.UncertaintyCovEE;
                            matchedShortSurvey.CovEV = correctedSurvey.UncertaintyCovEV;
                            matchedShortSurvey.CovVV = correctedSurvey.UncertaintyCovVV;
                            matchedShortSurvey.ToolCode = correctedSurvey.UncertaintyToolCode;
                        }
                    }
                }
            }
        }

        private void UpdatePositionCalculations(IList<CorrectedSurvey> processedCorrectedSurveys, IMxSProcessingOptions processingOptions)
        {
            if (processedCorrectedSurveys.Any())
            {
                IList<CorrectedSurvey> sortedCorrectedSurveys = processedCorrectedSurveys.OrderBy(s => s.Depth).ThenBy(s => s.DateTime).ToList();
                _aziErrorProcessor.CalculatePositions(processingOptions, MxSDownwardContinuationOptions.None, ref sortedCorrectedSurveys);
            }
        }

        private void CalculateDeltaQCValues(IList<CorrectedSurvey> processedCorrectedSurveys, IMxSProcessingOptions processingOptions, CancellationTokenSource cancellationTokenSource = null)
        {
            if (processedCorrectedSurveys != null && processedCorrectedSurveys.Any())
            {
                foreach (CorrectedSurvey correctedSurvey in processedCorrectedSurveys)
                {
                    var processingEssentials = SurveyProcessingHelper.GetSurveyProcessingEssentials(correctedSurvey, processedCorrectedSurveys, processingOptions);
                    SetBtQCDeltaValues(correctedSurvey, processingEssentials);
                    SetDipQCDeltaValues(correctedSurvey, processingEssentials);
                }
            }
        }


        private void SetBtQCDeltaValues(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {

            correctedSurvey.LCBtQCDelta = correctedSurvey.BtMeasured - correctedSurvey.NomBt;

            correctedSurvey.SCBtQCDelta = SolutionValuesPicker.GetSolutionBtotalForQCDelta(correctedSurvey, processingEssentials) - correctedSurvey.NomBt;

            correctedSurvey.CazBtQCDelta = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.Caz).BTotal - correctedSurvey.NomBt;
        }

        private void SetDipQCDeltaValues(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            correctedSurvey.LCDipQCDelta = correctedSurvey.DipMeasured - correctedSurvey.NomDip;

            correctedSurvey.SCDipQCDelta = SolutionValuesPicker.GetSolutionDipForQCDelta(correctedSurvey, processingEssentials) - correctedSurvey.NomDip;

            correctedSurvey.CazDipQCDelta = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.Caz).Dip - correctedSurvey.NomDip;
        }

        public CorrectedSurvey RunASAAction(IList<CorrectedSurvey> correctedSurveys, bool isBroadCast = false)
        {
            try
            {
                foreach (var correctedsurvey in correctedSurveys)
                {
                    var survey = correctedsurvey;
                    if (survey != null && (survey.SurveyStatus == MxSSurveyStatus.Processed || survey.SurveyStatus == MxSSurveyStatus.BackCorrected))
                    {
                        var currentwell = correctedsurvey.Run.Well;
                        //The rules execution depends on both current and previous survey
                        var previousCorrectedSurvey = correctedsurvey.Run?.GetPreviousSurvey(survey, true);
                        if (previousCorrectedSurvey != null)
                        {
                            var asaEngine = _ruleEngineProvider.GetRuleEngine(currentwell);
                            if (asaEngine != null)
                            {
                                asaEngine.SetupRulesEngine(survey.Solution, true);
                                survey.AddMaxSurveyRuleSetResponse(asaEngine.RunRulesEngine(previousCorrectedSurvey, ref survey, ref currentwell, isBroadCast));
                            }
                        }
                    }
                }
            }
            catch (Exception exp)
            {

            }
            return null;
        }

        public void ProcessSurveys(IList<RawSurvey> rawSurveys, IMxSProcessingOptions processingOptions, CancellationTokenSource cancellationTokenSource = null)
        {
            List<CorrectedSurvey> correctedSurveys = new List<CorrectedSurvey>();
            foreach (RawSurvey rawSurvey in rawSurveys)
            {
                CorrectedSurvey correctedSurvey = GetCorrectedSurvey(rawSurvey);
                if (correctedSurvey != null)
                {
                    correctedSurveys.Add(correctedSurvey);
                }
                else
                {
                    if (rawSurvey.IsShortSurvey() && rawSurvey.Enabled && rawSurvey.CorrectedSurvey != null)
                    {
                        correctedSurveys.Add(rawSurvey.CorrectedSurvey);
                    }
                }
            }
            ProcessSurveys(correctedSurveys, processingOptions, cancellationTokenSource);
        }

        public WorkBenchCalculationResult ProcessWorkbenchResult(IList<CorrectedSurvey> correctedSurveys, SurveyProcessingEssentials processingEssentials, MxSWorkbenchCalculationType calculationType)
        {
            if (correctedSurveys == null || correctedSurveys.Count == 0)
                throw new ArgumentNullException("Invalid parameters to process surveys");

            SortTheSurveys(correctedSurveys);
            if (calculationType == MxSWorkbenchCalculationType.Ica)
            {
                return _icaProcessor.WorkBenchCalculate(correctedSurveys, correctedSurveys.LastOrDefault(), processingEssentials);
            }
            if (calculationType == MxSWorkbenchCalculationType.Caz)
            {
                return _cazProcessor.WorkBenchCalculate(correctedSurveys, correctedSurveys.LastOrDefault(), processingEssentials);
            }
            if (calculationType == MxSWorkbenchCalculationType.AziError)
            {
                return _aziErrorProcessor.WorkBenchCalculate(correctedSurveys, correctedSurveys.LastOrDefault(), processingEssentials);
            }
            return null;
        }

        public WorkBenchCalculationResult ProcessWorkbenchResultForPlanSurvey(IList<PlanSurvey> planSurveys, SurveyProcessingEssentials processingEssentials, MxSWorkbenchCalculationType calculationType)
        {
            if (planSurveys == null || planSurveys.Count == 0)
                throw new ArgumentNullException("Invalid parameters to process surveys");


            planSurveys.OrderBy(survey => survey, new SurveyComparer()).ToList();
            if (calculationType == MxSWorkbenchCalculationType.AziError)
            {
                return _aziErrorProcessor.WorkBenchCalculateforPlansurvey(planSurveys, planSurveys.LastOrDefault(), processingEssentials);
            }
            return null;
        }

        private void UpdateSolutionAndNFInCorrectedSurveys(IList<CorrectedSurvey> correctedSurveys)
        {
            if (correctedSurveys != null && correctedSurveys.Count > 0)
            {
                foreach (var correctedSurvey in correctedSurveys)
                {
                    correctedSurvey.UpdateSolution();
                    if (correctedSurvey.Run != null)
                        correctedSurvey.NorthReference = correctedSurvey.Run.Well.NorthReference;
                }
            }
        }

        private CorrectedSurvey GetCorrectedSurvey(RawSurvey rawSurvey)
        {
            var correctedSurvey = rawSurvey.CorrectedSurvey;
            //here should make sure each raw survey has related correct survey
            if (correctedSurvey == null)
                correctedSurvey = rawSurvey.CreateDefaultCorrectedSurvey();
            try
            {
                if (!_surveyValidator.ValidateRawSurvey(rawSurvey))
                    return null;
            }
            catch (Exception ex)
            {
                if (correctedSurvey != null)
                {
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                    correctedSurvey.ErrorMessage = "Exception: " + ex.Message;
                    return null;
                }
            }
            if (correctedSurvey != null && rawSurvey != null && rawSurvey.IsShortSurvey())
            {
                var allShortSurveys = rawSurvey.Solution?.Run?.Well?.AllShortSurveys;
                var matchedShortSurvey = allShortSurveys.FirstOrDefault(s => s.DateTime == correctedSurvey.DateTime && s.Depth.CompareDouble(correctedSurvey.Depth));
                if (matchedShortSurvey != null)
                {
                    correctedSurvey.SurveyType = matchedShortSurvey.SurveyType;
                }
            }
            return correctedSurvey;

        }

        private string GetErrorMessage(Exception ex)
        {
            string message = "";
            if (ex != null)
            {
                if (!string.IsNullOrEmpty(ex.Message))
                    message += ex.Message;
                if (ex.InnerException != null)
                {
                    if (!string.IsNullOrEmpty(ex.InnerException.Message))
                        message += ex.InnerException.Message;
                }
            }
            return message;
        }

        private void ProcessMSACalculations(IList<CorrectedSurvey> processedCorrectedSurveys, IMxSProcessingOptions processingOptions, CancellationTokenSource cancellationTokenSource = null)
        {
            foreach (var processedSurvey in processedCorrectedSurveys)
            {
                try
                {
                    var originalCorrectedSurvey = new CorrectedSurvey(processedSurvey);
                    originalCorrectedSurvey.RawSurvey = processedSurvey.RawSurvey;
                    var processingEssentials = SurveyProcessingHelper.GetSurveyProcessingEssentials(processedSurvey, processedCorrectedSurveys, processingOptions);

                    ComputeIcaResult(processedSurvey, processingEssentials);
                    ComputeCazResult(processedSurvey, processingEssentials);

                    UpdateAppliedServiceAndSolutionValues(processedSurvey, processingEssentials);

                    SolutionValuesPicker.PickingSolution(processedSurvey, processingEssentials);

                    CorrectAzimuth(processedSurvey);
                    SetSurveyStatus(processedSurvey, (CorrectedSurvey)originalCorrectedSurvey);
                    processedSurvey.CalculationDateTime = DateTime.UtcNow;

                    if (cancellationTokenSource != null && cancellationTokenSource.IsCancellationRequested)
                    {
                        cancellationTokenSource.Token.ThrowIfCancellationRequested();
                    }
                }
                catch (OperationCanceledException ex)
                {
                    throw ex;
                }
                catch (Exception ex)
                {
                    processedSurvey.ErrorMessage += GetErrorMessage(ex) + Environment.NewLine;
                    processedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                }
            }

            UpdateCazandraDifferentialValues(processedCorrectedSurveys.ToList(), processingOptions);
            UpdateDifferentialSolutionValues(processedCorrectedSurveys.ToList(), processingOptions);
        }

        private void UpdateDifferentialSolutionValues(List<CorrectedSurvey> correctedSurveys, IMxSProcessingOptions processingOptions)
        {
            foreach (CorrectedSurvey correctedSurvey in correctedSurveys)
            {
                var processingEssentials = SurveyProcessingHelper.GetSurveyProcessingEssentials(correctedSurvey, correctedSurveys, processingOptions);
                if (processingEssentials.AssociatedSolution.SolutionType == MxSSolutionType.Cazandra)
                {
                    var cazValues = SurveyProcessingHelper.FindCorrectedSurveyValues(correctedSurvey, MxSCalculationType.Caz);
                    if (cazValues != null)
                    {
                        correctedSurvey.SoldBx = correctedSurvey.CazdBx.HasValue ? correctedSurvey.CazdBx : 0.0;
                        correctedSurvey.SoldBy = correctedSurvey.CazdBy.HasValue ? correctedSurvey.CazdBy : 0.0;
                        correctedSurvey.SoldBz = correctedSurvey.CazdBz.HasValue ? correctedSurvey.CazdBz : 0.0;
                    }
                }
                else
                {
                    correctedSurvey.SoldBx = 0.0;
                    correctedSurvey.SoldBy = 0.0;
                    correctedSurvey.SoldBz = correctedSurvey.Bz - correctedSurvey.SolBz;
                }
            }
        }

        private void SetSurveyStatus(CorrectedSurvey correctedSurvey, CorrectedSurvey originalCorrectedSurvey)
        {
            if (correctedSurvey.SurveyStatus == MxSSurveyStatus.Error ||
                correctedSurvey.SurveyStatus == MxSSurveyStatus.WaitObs ||
                correctedSurvey.SurveyStatus == MxSSurveyStatus.BackCorrected)
                return;
            if (correctedSurvey.SurveyType == MxSSurveyType.Definitive &&
                correctedSurvey.SurveyStatus == MxSSurveyStatus.Processed &&
                !SurveyProcessingHelper.CompareResult(correctedSurvey, originalCorrectedSurvey))
                correctedSurvey.SurveyStatus = MxSSurveyStatus.BackCorrected;
            else
                correctedSurvey.SurveyStatus = MxSSurveyStatus.Processed;
        }

        private void CorrectAzimuth(CorrectedSurvey correctedSurvey)
        {
            var surveyStatus = correctedSurvey.SurveyStatus;
            //ToDO: Swaroop - Need to handle this
            //if (correctedSurvey.State == MxSState.Added || correctedSurvey.State == MxSState.Modified)
            {
                correctedSurvey.RigAzimuthLC = correctedSurvey.RigAzimuthLC.Limit360();
                correctedSurvey.RigAzimuthSC = correctedSurvey.RigAzimuthSC.Limit360();
                correctedSurvey.SolAzmLc = correctedSurvey.SolAzmLc.Limit360();
                correctedSurvey.SolAzmSc = correctedSurvey.SolAzmSc.Limit360();
                correctedSurvey.SolAzm = correctedSurvey.SolAzm.Limit360();
                correctedSurvey.MWDLongCollar = correctedSurvey.MWDLongCollar.Limit360();
                correctedSurvey.MWDShortCollar = correctedSurvey.MWDShortCollar.Limit360();
                if (correctedSurvey.Values != null)
                    correctedSurvey.Values.ForEach
                      (value =>
                      {
                          //if (value.State == MxSState.Added || value.State == MxSState.Modified)
                          {
                              value.Azimuth = value.Azimuth.Limit360();
                              value.LongCollarAzimuth = value.LongCollarAzimuth.Limit360();
                              value.ShortCollarAzimuth = value.ShortCollarAzimuth.Limit360();
                          }
                      }
                      );
            }
            correctedSurvey.SurveyStatus = surveyStatus;
        }

        private void ComputeIcaResult(CorrectedSurvey processedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            try
            {
                if (!processingEssentials.ProcessingOptions.IsProcessMSA)
                {
                    _icaProcessor.BuildEmptyIcarusResult(processedSurvey, processingEssentials);
                }
                else
                {
                    _icaProcessor.ComputeIca(processedSurvey, processingEssentials);
                }
            }
            catch (Exception ex)
            {
                processedSurvey.ErrorMessage += GetErrorMessage(ex) + Environment.NewLine;
                processedSurvey.SurveyStatus = MxSSurveyStatus.Error;
            }
        }

        private void ComputeCazResult(CorrectedSurvey processedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            try
            {
                if (!processingEssentials.ProcessingOptions.IsProcessMSA)
                {
                    _cazProcessor.BuildEmptyCazandraResult(processedSurvey, processingEssentials);
                }
                else
                {
                    _cazProcessor.ComputeCaz(processedSurvey, processingEssentials);
                }
            }
            catch (Exception ex)
            {
                processedSurvey.ErrorMessage += GetErrorMessage(ex) + Environment.NewLine;
                processedSurvey.SurveyStatus = MxSSurveyStatus.Error;
            }
        }

        private static void UpdateAppliedServiceAndSolutionValues(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            correctedSurvey.AppliedCazandraSolution = GetAzimuthSolutionName(processingEssentials.AssociatedSolution);
            correctedSurvey.AppliedIcarusSolution = GetInclinationSolutionName(processingEssentials.AssociatedSolution);
            correctedSurvey.AppliedService = GetServiceTypeName(processingEssentials.AssociatedSolution);
        }

        private static string GetAzimuthSolutionName(Solution solution)
        {
            if (solution != null)
            {
                if (solution.SolutionType == MxSSolutionType.Cazandra)
                {
                    return solution.CazandraSolution.GetDescription();
                }
                return solution.SolutionType.GetDescription();
            }
            return string.Empty;
        }

        private static string GetInclinationSolutionName(Solution solution)
        {
            if (solution != null)
            {
                if (solution.InclinationSolution == MxSInclinationSolutionType.Icarus)
                {
                    return solution.IcarusSolution.GetDescription();
                }
                return solution.InclinationSolution.GetDescription();
            }
            return string.Empty;
        }

        private static string GetServiceTypeName(Solution solution)
        {
            if (solution != null)
            {
                return solution.Service.GetDescription();
            }
            return string.Empty;
        }

        private IList<CorrectedSurvey> ProcessSurveysWithBasicAlgorithms(IList<CorrectedSurvey> correctedSurveys, IMxSProcessingOptions processingOptions, CancellationTokenSource cancellationTokenSource = null)
        {
            correctedSurveys = correctedSurveys.Where(survey => ProcessSurveyWithBasicAlgorithms(survey, SurveyProcessingHelper.GetSurveyProcessingEssentials(survey, correctedSurveys, processingOptions), cancellationTokenSource)).ToList();
            return correctedSurveys;
        }

        private bool ProcessSurveyWithBasicAlgorithms(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials, CancellationTokenSource cancellationTokenSource = null)
        {
            if (!_surveyValidator.ValidateCorrectedSurvey(correctedSurvey))
                return false;
            try
            {
                DeleteSurveyCorrectionValues(correctedSurvey);
                ComputeBasicAlgorithmResults(correctedSurvey, processingEssentials);
                return true;
            }
            catch (OperationCanceledException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                correctedSurvey.ErrorMessage += GetErrorMessage(ex) + Environment.NewLine;
                correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                return false;
            }
            finally
            {
                ResetCorrectSurveyExtraValues(correctedSurvey);
                if (cancellationTokenSource != null && cancellationTokenSource.IsCancellationRequested)
                {
                    cancellationTokenSource.Token.ThrowIfCancellationRequested();
                }
            }
        }

        private void ComputeBasicAlgorithmResults(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            if (processingEssentials.AssociatedSolution != null)
            {
                if (processingEssentials.AssociatedRun != null)
                {
                    InitializeSurveyStatus(correctedSurvey);

                    UpdateIcarusResultForCorrectSurvey(correctedSurvey, processingEssentials);

                    _rawProcessor.ComputeRaw(correctedSurvey, processingEssentials);
                    _mfmProcessor.ComputeMFM(correctedSurvey, processingEssentials);
                    _ifrProcessor.ComputeIFR(correctedSurvey, processingEssentials);

                    SurveyProcessingHelper.ResetRigTimeOffset(correctedSurvey, processingEssentials);

                    _ifr2Processor.ComputeIFR2(correctedSurvey, processingEssentials);
                }
            }
        }

        private void UpdateCazandraDifferentialValues(List<CorrectedSurvey> processedCorrectedSurvey, IMxSProcessingOptions processingOptions)
        {
            try
            {
                if (processingOptions.IsProcessMSA && processedCorrectedSurvey != null && processedCorrectedSurvey.Count > 0)
                {
                    Well well = processedCorrectedSurvey[0].GetWell();
                    if (well != null)
                    {
                        Well processingWell = new Well(well);
                        List<Solution> solutions = processingWell.AllSolutions.ToList();
                        foreach (Solution solution in solutions)
                        {
                            // Get Excluded Surveys
                            ExcludedSurveysInfo cazandraExcludedSurveys = GetExcludedSurveys(solution.CazandraExcludedSurveys);

                            List<CorrectedSurvey> solutionCorrectedSurveys = solution.GetCorrectedSurveys();
                            if (solutionCorrectedSurveys != null && solutionCorrectedSurveys.Count > 0)
                            {
                                var processingEssentials = SurveyProcessingHelper.GetSurveyProcessingEssentials(solutionCorrectedSurveys.Last(), solutionCorrectedSurveys, processingOptions);
                                SurveyProcessingEssentials workbenchProcessingEssentials = SurveyProcessingHelper.GetSurveyProcessingEssentials(solutionCorrectedSurveys.Last(), processingEssentials.ReferenceSurveys.Where(c => c.SurveyStatus == MxSSurveyStatus.Processed || c.SurveyStatus == MxSSurveyStatus.BackCorrected).ToList(), processingOptions);
                                workbenchProcessingEssentials.ReferenceSurveys = SurveyProcessingHelper.GetFilteredReferenceSurveys(workbenchProcessingEssentials);
                                if (workbenchProcessingEssentials.ReferenceSurveys.Count >= MinimumRequiredReferenceCount)
                                {
                                    var cazandraWorkbenchResult = _cazProcessor.WorkBenchCalculate(workbenchProcessingEssentials.ReferenceSurveys, solutionCorrectedSurveys.Last(), workbenchProcessingEssentials);
                                    foreach (CorrectedSurvey correctedSurvey in processedCorrectedSurvey)
                                    {
                                        // Get Excluded Surveys and Reset Caz Variables to Null
                                        if (cazandraExcludedSurveys != null && cazandraExcludedSurveys.Depths.Contains(correctedSurvey.Depth) && cazandraExcludedSurveys.Times.Contains(correctedSurvey.DateTime))
                                            correctedSurvey.ResetCazVariablesToNull();
                                        else
                                        {
                                            if (correctedSurvey.Solution != null && correctedSurvey.Solution.IsValuesEquals(solution))
                                                UpdateCazandraDifferentialValues(cazandraWorkbenchResult, workbenchProcessingEssentials.AssociatedSolution, correctedSurvey);
                                        }
                                    }
                                }
                            }
                        }
                        processingWell.Dispose();
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// Converts Excluded Surveys strings to Key Value pairs (Dictionary)
        /// </summary>
        /// <param name="solutionExcludedSurveys"></param>
        /// <param name="ExcludedSurveys"></param>
        private static ExcludedSurveysInfo GetExcludedSurveys(string solutionExcludedSurveys)
        {
            ExcludedSurveysInfo excludedSurveysInfo = new ExcludedSurveysInfo();
            if (!string.IsNullOrEmpty(solutionExcludedSurveys))
            {
                // Add Excluded Surveys and DateTime to dictionary
                var excludedSurveysStr = System.Text.RegularExpressions.Regex.Split(solutionExcludedSurveys, @"\,");
                for (int i = 0; i < excludedSurveysStr.Length; i++)
                {
                    var excludedSurveys = System.Text.RegularExpressions.Regex.Split(excludedSurveysStr[i], @"\|");
                    //ToDo: Suhail - Updated from dict to model to handle same depths
                    //excludedSurveysDict.Add(Convert.ToDouble(excludedSurveys[1]), Convert.ToDateTime(excludedSurveys[0]));
                    excludedSurveysInfo.Depths.Add(Convert.ToDouble(excludedSurveys[1]));
                    excludedSurveysInfo.Times.Add(Convert.ToDateTime(excludedSurveys[0]));
                }
            }
            return excludedSurveysInfo;
        }

        private void UpdateIcarusResultForCorrectSurvey(CorrectedSurvey correctedSurvey, SurveyProcessingEssentials processingEssentials)
        {
            IList<CorrectedSurveyValues> icarusResult = null;
            if (processingEssentials.ProcessingOptions.IsProcessMSA && processingEssentials.AssociatedSolution != null)
            {
                var calReferenceSurveys = processingEssentials.ReferenceSurveys.ToList();
                if (calReferenceSurveys.Count >= MinimumRequiredReferenceCount) //InitializeIcarus requires min count is 3
                {
                    var icarusWorkbenchResult = _icaProcessor.WorkBenchCalculate(calReferenceSurveys, correctedSurvey, processingEssentials);
                    UpdateIcarusDifferentialValues(icarusWorkbenchResult, processingEssentials.AssociatedSolution, ref correctedSurvey);
                    if (WellPropertyFinder.CheckFlag(processingEssentials.AssociatedSolution.Service, MxSConstants.IcaFlag))
                        icarusResult = BulidRelatedCalculationResult(icarusWorkbenchResult, processingEssentials.AssociatedSolution);

                    #region Get Excluded Surveys and Reset Ica Variables to Null
                    // Get Excluded Surveys and Reset Ica Variables to Null
                    ExcludedSurveysInfo icarusExcludedSurveys = GetExcludedSurveys(processingEssentials.AssociatedSolution.IcarusExcludedSurveys);
                    if (icarusExcludedSurveys != null && icarusExcludedSurveys.Depths.Contains(correctedSurvey.Depth) && icarusExcludedSurveys.Times.Contains(correctedSurvey.DateTime))
                        correctedSurvey.ResetIcaVariablesToNull();
                    #endregion
                }
            }
            correctedSurvey.IcarusResult = icarusResult;
        }

        private void UpdateCazandraDifferentialValues(WorkBenchCalculationResult cazandraWorkbenchResult, Solution surveySolution, CorrectedSurvey correctedSurvey)
        {
            try
            {
                ResetCazDifferentialValuesToZeros(correctedSurvey);

                double surveyDepth = correctedSurvey.Depth;
                DateTime surveyDateTime = correctedSurvey.DateTime;

                if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthShortCollarRaw)
                {
                    CazandraRawData cazRawData = cazandraWorkbenchResult.CazandraRawData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (cazRawData != null)
                        correctedSurvey.CazdBz = cazRawData.dBzSc ?? 0.0;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthLongCollarMavRaw)
                {
                    CazandraRawData cazRawData = cazandraWorkbenchResult.CazandraRawData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (cazRawData != null)
                        correctedSurvey.CazdBz = cazRawData.dBzMAv ?? 0.0;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthLongCollarTFC)
                {
                    CazandraTfcData cazTfcData = cazandraWorkbenchResult.CazandraTfcData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTfcFlag, 1))
                        correctedSurvey.CazdBx = cazandraWorkbenchResult.CazandraTfcAvexData.dBxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTfcFlag, 2))
                        correctedSurvey.CazdBy = cazandraWorkbenchResult.CazandraTfcAvexData.dByAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTfcFlag, 5))
                        correctedSurvey.CazdBz = cazandraWorkbenchResult.CazandraTfcAveData.dBzAve;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthShortCollarTFC)
                {
                    CazandraTfcData cazTfcData = cazandraWorkbenchResult.CazandraTfcData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTfcFlag, 1))
                        correctedSurvey.CazdBx = cazandraWorkbenchResult.CazandraTfcAvexData.dBxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTfcFlag, 2))
                        correctedSurvey.CazdBy = cazandraWorkbenchResult.CazandraTfcAvexData.dByAvex;
                    if (cazTfcData != null)
                        correctedSurvey.CazdBz = cazTfcData.dBzSc ?? 0.0;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthLongCollarMavTFC)
                {
                    CazandraTfcData cazTfcData = cazandraWorkbenchResult.CazandraTfcData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTfcFlag, 1))
                        correctedSurvey.CazdBx = cazandraWorkbenchResult.CazandraTfcAvexData.dBxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTfcFlag, 2))
                        correctedSurvey.CazdBy = cazandraWorkbenchResult.CazandraTfcAvexData.dByAvex;
                    if (cazTfcData != null)
                        correctedSurvey.CazdBz = cazTfcData.dBzMAv ?? 0.0;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthLongCollarTrans)
                {
                    CazandraTxyData cazTransData = cazandraWorkbenchResult.CazandraTxyData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTxyFlag, 1))
                        correctedSurvey.CazdBx = cazandraWorkbenchResult.CazandraTxyAvexData.dBxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTxyFlag, 2))
                        correctedSurvey.CazdBy = cazandraWorkbenchResult.CazandraTxyAvexData.dByAvex;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthShortCollarTrans)
                {
                    CazandraTxyData cazTransData = cazandraWorkbenchResult.CazandraTxyData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTxyFlag, 1))
                        correctedSurvey.CazdBx = cazandraWorkbenchResult.CazandraTxyAvexData.dBxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTxyFlag, 2))
                        correctedSurvey.CazdBy = cazandraWorkbenchResult.CazandraTxyAvexData.dByAvex;
                    if (cazTransData != null)
                        correctedSurvey.CazdBz = cazTransData.dBzSc ?? 0.0;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthLongCollarMavTrans)
                {
                    CazandraTxyData cazTransData = cazandraWorkbenchResult.CazandraTxyData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTxyFlag, 1))
                        correctedSurvey.CazdBx = cazandraWorkbenchResult.CazandraTxyAvexData.dBxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraTxyFlag, 2))
                        correctedSurvey.CazdBy = cazandraWorkbenchResult.CazandraTxyAvexData.dByAvex;
                    if (cazTransData != null)
                        correctedSurvey.CazdBz = cazTransData.dBzMAv ?? 0.0;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthLongCollarSFE)
                {
                    CazandraSfeData cazSfeData = cazandraWorkbenchResult.CazandraSfeData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 1))
                        correctedSurvey.CazdBx = cazandraWorkbenchResult.CazandraSfeAvexData.dBxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 2))
                        correctedSurvey.CazdBy = cazandraWorkbenchResult.CazandraSfeAvexData.dByAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 5))
                        correctedSurvey.CazdBz = cazandraWorkbenchResult.CazandraSfeAveData.dBzAve;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 3))
                        correctedSurvey.CazSFBx = cazandraWorkbenchResult.CazandraSfeAvexData.SxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 4))
                        correctedSurvey.CazSFBy = cazandraWorkbenchResult.CazandraSfeAvexData.SyAvex;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthShortCollarSFE)
                {
                    CazandraSfeData cazSfeData = cazandraWorkbenchResult.CazandraSfeData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 1))
                        correctedSurvey.CazdBx = cazandraWorkbenchResult.CazandraSfeAvexData.dBxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 2))
                        correctedSurvey.CazdBy = cazandraWorkbenchResult.CazandraSfeAvexData.dByAvex;
                    if (cazSfeData != null)
                        correctedSurvey.CazdBz = cazSfeData.dBzSc ?? 0.0;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 3))
                        correctedSurvey.CazSFBx = cazandraWorkbenchResult.CazandraSfeAvexData.SxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 4))
                        correctedSurvey.CazSFBy = cazandraWorkbenchResult.CazandraSfeAvexData.SyAvex;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthLongCollarMavSFE)
                {
                    CazandraSfeData cazSfeData = cazandraWorkbenchResult.CazandraSfeData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 1))
                        correctedSurvey.CazdBx = cazandraWorkbenchResult.CazandraSfeAvexData.dBxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 2))
                        correctedSurvey.CazdBy = cazandraWorkbenchResult.CazandraSfeAvexData.dByAvex;
                    if (cazSfeData != null)
                        correctedSurvey.CazdBz = cazSfeData.dBzMAv ?? 0.0;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 3))
                        correctedSurvey.CazSFBx = cazandraWorkbenchResult.CazandraSfeAvexData.SxAvex;
                    if (!modGeneral.BitGet(cazandraWorkbenchResult.CazandraSfeFlag, 4))
                        correctedSurvey.CazSFBy = cazandraWorkbenchResult.CazandraSfeAvexData.SyAvex;
                }
                else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthLongCollarOSS ||
                          surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthShortCollarOSS ||
                          surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthLongCollarMavOSS)
                {
                    correctedSurvey.CazdBx = surveySolution.DBx;
                    correctedSurvey.CazdBy = surveySolution.DBy;
                    correctedSurvey.CazdBz = surveySolution.DBz;
                    correctedSurvey.CazSFBx = surveySolution.SFBx;
                    correctedSurvey.CazSFBy = surveySolution.SFBy;

                    CazandraDiyData cazDiyData = cazandraWorkbenchResult.CazandraDiyData.FirstOrDefault(data => data.Depth.CompareDouble(surveyDepth) && data.DateTime == surveyDateTime);
                    if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthShortCollarOSS)
                    {
                        correctedSurvey.CazdBz = cazDiyData.dBzSc;
                    }
                    else if (surveySolution.CazandraSolution == MxSCazandraSolution.AzimuthLongCollarMavOSS)
                    {
                        correctedSurvey.CazdBz = cazDiyData.dBzMAv;
                    }
                }
            }
            catch
            {
                ResetCazDifferentialValuesToZeros(correctedSurvey);
            }
        }

        private void ResetCazDifferentialValuesToZeros(CorrectedSurvey correctedSurvey)
        {
            correctedSurvey.CazdBx = 0.0;
            correctedSurvey.CazdBy = 0.0;
            correctedSurvey.CazdBz = 0.0;
            correctedSurvey.CazSFBx = 0.0;
            correctedSurvey.CazSFBy = 0.0;
        }

        private void UpdateIcarusDifferentialValues(WorkBenchCalculationResult icarusWorkbenchResult, Solution surveySolution, ref CorrectedSurvey correctedSurvey)
        {
            try
            {
                ResetIcaDifferentialValuesToZeros(correctedSurvey);

                if (surveySolution.IcarusSolution == MxSIcarusSolution.TFC)
                {
                    if (icarusWorkbenchResult.IcarusTfcAvexData != null)
                    {
                        if (!modGeneral.BitGet(icarusWorkbenchResult.IcarusTfcFlag, 2))
                            correctedSurvey.IcadGx = icarusWorkbenchResult.IcarusTfcAvexData.dGxAvex;
                        if (!modGeneral.BitGet(icarusWorkbenchResult.IcarusTfcFlag, 3))
                            correctedSurvey.IcadGy = icarusWorkbenchResult.IcarusTfcAvexData.dGyAvex;
                        if (!modGeneral.BitGet(icarusWorkbenchResult.IcarusTfcFlag, 4))
                            correctedSurvey.IcadGz = icarusWorkbenchResult.IcarusTfcAvexData.dGzAvex;
                    }
                }
                else if (surveySolution.IcarusSolution == MxSIcarusSolution.Trans)
                {
                    if (icarusWorkbenchResult.IcarusTxyAvexData != null)
                    {
                        if (!modGeneral.BitGet(icarusWorkbenchResult.IcarusTxyFlag, 2))
                            correctedSurvey.IcadGx = icarusWorkbenchResult.IcarusTxyAvexData.dGxAvex;
                        if (!modGeneral.BitGet(icarusWorkbenchResult.IcarusTxyFlag, 3))
                            correctedSurvey.IcadGy = icarusWorkbenchResult.IcarusTxyAvexData.dGyAvex;
                    }
                }
                else if (surveySolution.IcarusSolution == MxSIcarusSolution.SFE)
                {
                    if (icarusWorkbenchResult.IcarusSfeAvexData != null)
                    {
                        if (!modGeneral.BitGet(icarusWorkbenchResult.IcarusSfeFlag, 2))
                            correctedSurvey.IcadGx = icarusWorkbenchResult.IcarusSfeAvexData.dGxAvex;
                        if (!modGeneral.BitGet(icarusWorkbenchResult.IcarusSfeFlag, 3))
                            correctedSurvey.IcadGy = icarusWorkbenchResult.IcarusSfeAvexData.dGyAvex;
                        if (!modGeneral.BitGet(icarusWorkbenchResult.IcarusSfeFlag, 4))
                            correctedSurvey.IcadGz = icarusWorkbenchResult.IcarusSfeAvexData.dGzAvex;
                        if (!modGeneral.BitGet(icarusWorkbenchResult.IcarusSfeFlag, 5))
                            correctedSurvey.IcaSFGx = icarusWorkbenchResult.IcarusSfeAvexData.sGxAvex;
                        if (!modGeneral.BitGet(icarusWorkbenchResult.IcarusSfeFlag, 6))
                            correctedSurvey.IcaSFGy = icarusWorkbenchResult.IcarusSfeAvexData.sGyAvex;
                    }
                }
                else if (surveySolution.IcarusSolution == MxSIcarusSolution.OSS)
                {
                    correctedSurvey.IcadGx = surveySolution.IcarusDGx;
                    correctedSurvey.IcadGy = surveySolution.IcarusDGy;
                    correctedSurvey.IcadGz = surveySolution.IcarusDGz;
                    correctedSurvey.IcaSFGx = surveySolution.IcarusSFGx;
                    correctedSurvey.IcaSFGy = surveySolution.IcarusSFGy;
                }
            }
            catch
            {
                ResetIcaDifferentialValuesToZeros(correctedSurvey);
            }
        }

        private void ResetIcaDifferentialValuesToZeros(CorrectedSurvey correctedSurvey)
        {
            correctedSurvey.IcadGx = 0.0;
            correctedSurvey.IcadGy = 0.0;
            correctedSurvey.IcadGz = 0.0;
            correctedSurvey.IcaSFGx = 0.0;
            correctedSurvey.IcaSFGy = 0.0;
        }

        private IList<CorrectedSurveyValues> BulidRelatedCalculationResult(WorkBenchCalculationResult icarusResult, Solution solution)
        {
            var sources = ExtractBaseResult(icarusResult, solution);
            IList<CorrectedSurveyValues> result = null;
            if (sources != null && sources.Any())
            {
                result = new List<CorrectedSurveyValues>();
                sources.ForEach(item => result.Add(new CorrectedSurveyValues
                {
                    Depth = item.Depth ?? 0,
                    DateTime = item.DateTime,
                    Gx = item.Gx,
                    Gy = item.Gy,
                    Gz = item.Gz
                }));
            }
            return result;
        }

        private List<IcarusDataBase> ExtractBaseResult(WorkBenchCalculationResult icarusResult, Solution solution)
        {
            List<IcarusDataBase> sources = null;
            switch (solution.IcarusSolution)
            {
                case MxSIcarusSolution.TFC:
                    sources = icarusResult.IcarusTfcData.OfType<IcarusDataBase>().ToList();
                    break;
                case MxSIcarusSolution.Trans:
                    sources = icarusResult.IcarusTxyData.OfType<IcarusDataBase>().ToList();
                    break;
                case MxSIcarusSolution.SFE:
                    sources = icarusResult.IcarusSfeData.OfType<IcarusDataBase>().ToList();
                    break;
                case MxSIcarusSolution.OSS:
                    sources = icarusResult.IcarusDiyData.OfType<IcarusDataBase>().ToList();
                    break;
                case MxSIcarusSolution.RAW:
                    sources = icarusResult.IcarusRawData.OfType<IcarusDataBase>().ToList();
                    break;
                default:
                    break;
            }
            return sources;
        }

        private void InitializeSurveyStatus(CorrectedSurvey correctedSurvey)
        {
            if (correctedSurvey.SurveyStatus == MxSSurveyStatus.Error ||
                correctedSurvey.SurveyStatus == MxSSurveyStatus.WaitObs ||
                correctedSurvey.SurveyStatus == MxSSurveyStatus.WaitObsOver5Minutes ||
                correctedSurvey.SurveyStatus == MxSSurveyStatus.WaitObsOver10Minutes ||
                correctedSurvey.SurveyStatus == MxSSurveyStatus.WaitObsOver20Minutes)
                correctedSurvey.SurveyStatus = MxSSurveyStatus.New;
        }

        private void ResetCorrectSurveyExtraValues(CorrectedSurvey correctedSurvey)
        {
            if (correctedSurvey != null)
            {
                correctedSurvey.IcarusResult = null;
            }
        }

        private void SortTheSurveys(IList<CorrectedSurvey> correctedSurveys)
        {
            correctedSurveys = correctedSurveys.OrderBy(survey => survey, new SurveyComparer()).ToList();
        }

        private void DeleteSurveyCorrectionValues(CorrectedSurvey correctedSurvey)
        {
            correctedSurvey.Values.Clear();
            //ToDo: Review Kiran - The line has been changes. 
            //correctedSurvey.Values.DeleteAll(v => v.Id != Guid.Empty);
            correctedSurvey.ErrorMessage = string.Empty;
        }


        public byte[] ProcessRawSurveys(ProcessingPayload processingPayload)
        {
            if (processingPayload?.Compressedwell != null && processingPayload?.Compressedwell.Length > 0)
            {
                Well well = GZipCompression.DecompressAndDeserialize<Well>(processingPayload?.Compressedwell);
                if (well != null)
                {
                    List<RawSurvey> surveysToProcess = processingPayload.RawSurveys
                                        .SelectMany(survey => well.AllRawSurveys.Where(raw => RoundToSecond(survey.DateTime).Equals(RoundToSecond(raw.DateTime)) && raw.Depth.CompareDouble(survey.Depth))).ToList();

                    UpdateObservatoryInWell(surveysToProcess);
                    ProcessSurveys(surveysToProcess, processingPayload.ProcessingOptions);
                    UpdateLastEditBy(surveysToProcess, processingPayload.IsAutoProcessEnabled);
                    surveysToProcess.ForEach(survey => survey.AddForeignKey(survey.Run));

                    //RemoveReferenceLoop(surveysToProcess);

                    byte[] updatedWelldata = GZipCompression.SerializeAndCompress(well);

                    return updatedWelldata;
                }
            }
            return null;
        }

        private static void RemoveReferenceLoop(List<RawSurvey> processedSurveys)
        {
            foreach (RawSurvey rawSurvey in processedSurveys)
            {
                rawSurvey.Run = null;
                rawSurvey.Solution = null;
                rawSurvey.CorrectedSurvey.RawSurvey = null;
                rawSurvey.CorrectedSurvey.Values.ForEach(a => a.CorrectedSurvey = null);
            }
        }

        public byte[] ProcessCorrectedSurveys(ProcessingPayload processingPayload)
        {
            if (processingPayload?.Compressedwell != null && processingPayload?.Compressedwell.Length > 0)
            {
                Well well = GZipCompression.DecompressAndDeserialize<Well>(processingPayload?.Compressedwell);

                if (well != null)
                {
                    List<CorrectedSurvey> correctedSurveysToProcess = processingPayload.CorrectedSurveys
                                                                       .SelectMany(correctedSurvey => well.AllCorrectedSurveys
                                                                       .Where(c => c.Id == correctedSurvey.Id))
                                                                       .ToList();

                    // Handle ShortSurveys separately - they might be wrapped as CorrectedSurveys in the UI
                    var correctedSurveyIds = processingPayload.CorrectedSurveys.Select(c => c.Id).ToList();
                    var selectedShortSurveys = well.AllShortSurveys.Where(s => correctedSurveyIds.Contains(s.Id)).ToList();

                    foreach (var shortSurvey in selectedShortSurveys)
                    {
                        // Create CorrectedSurvey wrapper from ShortSurvey
                        correctedSurveysToProcess.Add(new CorrectedSurvey(shortSurvey));
                    }

                    UpdateObservatoryInWell(correctedSurveysToProcess);
                    ProcessSurveys(correctedSurveysToProcess, processingPayload.ProcessingOptions);
                    correctedSurveysToProcess.ForEach(survey => survey.AddForeignKey(survey.RawSurvey));

                    //RemoveReferenceLoop(correctedSurveysToProcess);
                    byte[] updatedWelldata = GZipCompression.SerializeAndCompress(well);

                    return updatedWelldata;
                }
            }
            return null;
        }

        public byte[] RestoreCorrectedSurveys(ProcessingPayload processingPayload)
        {
            if (processingPayload?.Compressedwell != null && processingPayload?.Compressedwell.Length > 0)
            {
                Well well = GZipCompression.DecompressAndDeserialize<Well>(processingPayload?.Compressedwell);

                if (well != null)
                {
                    // Build list of corrected surveys to restore, including those from short surveys
                    List<CorrectedSurvey> correctedSurveysToRestore = new List<CorrectedSurvey>();
                    Dictionary<Guid, ShortSurvey> shortSurveyMapping = new Dictionary<Guid, ShortSurvey>();

                    if (processingPayload?.CorrectedSurveys != null)
                    {
                        foreach (var surveyFromPayload in processingPayload.CorrectedSurveys)
                        {
                            // First, try to find in AllCorrectedSurveys
                            var matchedCorrectedSurvey = well.AllCorrectedSurveys
                                .FirstOrDefault(c => c.Id == surveyFromPayload.Id);

                            if (matchedCorrectedSurvey != null)
                            {
                                correctedSurveysToRestore.Add(matchedCorrectedSurvey);
                            }
                            else
                            {
                                // Not found in corrected surveys? Check short surveys
                                var matchedShortSurvey = well.AllShortSurveys
                                    .FirstOrDefault(s => s.Id == surveyFromPayload.Id
                                        && s.DateTime == surveyFromPayload.DateTime
                                        && s.Depth.CompareDouble(surveyFromPayload.Depth));

                                if (matchedShortSurvey != null)
                                {
                                    // Create a temporary CorrectedSurvey from ShortSurvey for processing
                                    var tempCorrectedSurvey = new CorrectedSurvey(matchedShortSurvey);
                                    correctedSurveysToRestore.Add(tempCorrectedSurvey);

                                    // Track that this corrected survey was originally a short survey
                                    shortSurveyMapping[tempCorrectedSurvey.Id] = matchedShortSurvey;
                                }
                            }
                        }
                    }

                    // Process the restoration
                    if (correctedSurveysToRestore.Any())
                    {
                        List<ShortSurvey> allShortSurveys = well.AllShortSurveys;

                        foreach (CorrectedSurvey correctedSurvey in correctedSurveysToRestore)
                        {
                            // Check if this was originally a short survey
                            if (shortSurveyMapping.ContainsKey(correctedSurvey.Id))
                            {
                                // This survey came from a short survey
                                ShortSurvey originalShortSurvey = shortSurveyMapping[correctedSurvey.Id];

                                if (originalShortSurvey.Enabled)
                                {
                                    correctedSurvey.Reset();
                                    originalShortSurvey.Reset();
                                }
                            }
                            else if (correctedSurvey.RawSurvey?.IsShortSurvey() == true)
                            {
                                // This is a corrected survey with short survey raw data
                                ShortSurvey matchedShortSurvey = allShortSurveys.FirstOrDefault(s => s.Depth.CompareDouble(correctedSurvey.Depth));

                                if (matchedShortSurvey != null)
                                {
                                    if (matchedShortSurvey.Enabled)
                                    {
                                        correctedSurvey.Reset();
                                        matchedShortSurvey.Reset();
                                    }
                                }
                            }
                            else
                            {
                                // Regular corrected survey (not short survey)
                                if (correctedSurvey.RawSurvey != null && !correctedSurvey.RawSurvey.Enabled)
                                {
                                    correctedSurvey.RawSurvey.DeleteCorrectedSurvey();
                                }
                                else
                                {
                                    correctedSurvey.Reset();
                                }
                            }
                        }
                    }

                    well.AddForeignKey();
                    byte[] updatedWelldata = GZipCompression.SerializeAndCompress(well);
                    return updatedWelldata;
                }
            }
            return null;
        }


        private static void RemoveReferenceLoop(IList<CorrectedSurvey> processedSurveys)
        {
            foreach (CorrectedSurvey correctedSurvey in processedSurveys)
            {
                correctedSurvey.RawSurvey = null;
                correctedSurvey.Values.ForEach(a => a.CorrectedSurvey = null);
                //correctedSurvey.MaxSurveyRuleSetResponse.ForEach(a => a.CorrectedSurvey = null);
                //correctedSurvey.UncertaintyValues.ForEach(a => a.CorrectedSurvey = null);
            }
        }

        public void ProcessPlanSurveys(ProcessingPayload processingPayload)
        {
            if (processingPayload.PlanSurveys == null)
            {
                throw new ArgumentNullException("planSurveys");
            }

            foreach (var planSurvey in processingPayload.PlanSurveys)
            {
                if (planSurvey.Solution != null)
                {
                    MxSCalculationType calculationType = planSurvey.GetCalculationType();

                    //IFR2 requires date/time and OBS data which is not available for plan surveys
                    if (calculationType == MxSCalculationType.IFR || calculationType == MxSCalculationType.IIFR)
                    {
                        var waypoint = planSurvey.GetRelateWaypoint(MxSWaypointType.IFR1);
                        if (waypoint != null)
                        {
                            planSurvey.NomBt = waypoint.IFRBTotal;
                            planSurvey.NomDip = waypoint.IFRDip;
                            planSurvey.NomDeclination = waypoint.IFRDeclination;
                            planSurvey.NomGrid = waypoint.GridConvergence;
                        }
                        else
                        {
                            PopulateNominalValuesWithMFMWaypoint(planSurvey);
                        }
                    }
                    else if (calculationType == MxSCalculationType.MFM)
                    {
                        PopulateNominalValuesWithMFMWaypoint(planSurvey);
                    }
                }
            }
        }

        private static void PopulateNominalValuesWithMFMWaypoint(PlanSurvey survey)
        {
            var waypoint = survey.GetRelateWaypoint(MxSWaypointType.MFM);
            if (waypoint != null)
            {
                survey.NomBt = waypoint.BGGMBTotal;
                survey.NomDip = waypoint.BGGMDip;
                survey.NomDeclination = waypoint.BGGMDeclination;
                survey.NomGrid = waypoint.GridConvergence;
            }
        }


        private bool ConfirmReprocessDefinitiveSurveys(IList<CorrectedSurvey> correctedSurveys)
        {
            if (CheckForDefinitiveSurveys(correctedSurveys))
            {
                //if (_messageService.Confirm("Warning, you are about to reprocess one or more definitive surveys.\n Are you sure you wish to continue?") == System.Windows.MessageBoxResult.No)
                //{
                //    return false;
                //}
            }
            return true;
        }

        private bool CheckForDefinitiveSurveys(IList<CorrectedSurvey> correctedSurveys)
        {
            return /*Global.ReprocessDefinitiveWarning*/
                  /* &&*/ correctedSurveys.Where(item => item.SurveyType == MxSSurveyType.Definitive).Count() > 0
                   && correctedSurveys.Where(item => item.SurveyStatus != (MxSSurveyStatus.New)).Count() > 0;
        }

        private void UpdateObservatoryInWell(IList<RawSurvey> rawSurveys)
        {
            if (rawSurveys != null && rawSurveys.Count > 0)
            {
                foreach (var item in GetObservatoriesForProcessing(rawSurveys))
                {
                    if (rawSurveys[0].Run.Well.Observatories.ContainsKey(item.Key))
                    {
                        rawSurveys[0].Run.Well.Observatories[item.Key] = item.Value;
                    }
                    else
                    {
                        rawSurveys[0].Run.Well.Observatories.Add(item.Key, item.Value);
                    }

                }
            }
        }

        private void UpdateObservatoryInWell(IList<CorrectedSurvey> correctedSurveys)
        {
            if (correctedSurveys != null && correctedSurveys.Count > 0)
            {
                foreach (var item in GetObservatoriesForProcessing(correctedSurveys))
                {
                    if (!correctedSurveys[0].Run.Well.Observatories.ContainsKey(item.Key))
                    {
                        correctedSurveys[0].Run.Well.Observatories.Add(item.Key, item.Value);
                    }
                    else
                    {
                        foreach (ObservatoryReading reading in item.Value)
                        {
                            var readingPresent = correctedSurveys[0].Run.Well.Observatories[item.Key].FirstOrDefault(o => o.DateTime == reading.DateTime);
                            if (readingPresent == null)
                            {
                                correctedSurveys[0].Run.Well.Observatories[item.Key].Add(reading);
                            }
                        }
                    }
                }
            }
        }

        private IDictionary<Guid, IList<ObservatoryReading>> GetObservatoriesForProcessing(IList<CorrectedSurvey> correctedSurveys)
        {
            //as no local observatory file exists, here should directly use the data from well object
            //if (Global.Mode == ApiMode.OfflineMode)
            //{
            //    return correctedSurveys[0].Run.Well.Observatories ?? new Dictionary<Guid, IList<ObservatoryReading>>();
            //}

            var observatories = new Dictionary<Guid, IList<DateTime>>();

            correctedSurveys.ToList().ForEach(correctedSurvey =>
            {
                if (ValidateParameterForProcessSurvey(correctedSurvey))
                {
                    var result = correctedSurvey.GetObservatoryTimeRange();
                    if (result != null)
                    {
                        if (!observatories.ContainsKey(result.Item1))
                        {
                            observatories.Add(result.Item1, new List<DateTime>());
                        }
                        observatories[correctedSurvey.Solution.ObservatoryStation.Id].Add(result.Item2);
                    }
                }
            });
            return ReadObservatoryDatabyStation(observatories, _cloudObservatoryService);
        }

        private bool ValidateParameterForProcessSurvey(CorrectedSurvey correctedSurvey)
        {
            try
            {
                if (!_surveyValidator.ValidateCorrectedSurvey(correctedSurvey))
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                // _logger.Value.Error(ex.Message);
                if (correctedSurvey != null)
                {
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                    correctedSurvey.ErrorMessage = "Exception: " + ex.Message;
                }
                return false;
            }

            var values = correctedSurvey.Values.FindAll(item => item.State == MxSState.Added);

            values.ForEach(item => correctedSurvey.DeleteCorrectedSurveyValue(item));

            correctedSurvey.ErrorMessage = string.Empty;
            return true;
        }

        private IDictionary<Guid, IList<ObservatoryReading>> GetObservatoriesForProcessing(IList<RawSurvey> rawSurveys)
        {
            //as no local observatory file exists, here should directly use the data from well object
            //if (Global.Mode == MxSApiMode.OfflineMode)
            //{
            //    if (rawSurveys[0] == null || rawSurveys[0].Run == null || rawSurveys[0].Run.Well == null || rawSurveys[0].Run.Well.Observatories == null)
            //    {
            //        return new Dictionary<Guid, IList<ObservatoryReading>>();
            //    }
            //    return rawSurveys[0].Run.Well.Observatories;
            //}

            Dictionary<Guid, IList<DateTime>> observatories = new Dictionary<Guid, IList<DateTime>>();
            rawSurveys.ToList().ForEach(rawSurvey =>
            {
                var correctedSurvey = BuildCorrectedSurveyAfterValidateSurvey(rawSurvey);
                if (correctedSurvey != null)
                {
                    var result = correctedSurvey.GetObservatoryTimeRange();
                    if (result != null)
                    {
                        if (!observatories.ContainsKey(result.Item1))
                        {
                            observatories.Add(result.Item1, new List<DateTime>());
                        }
                        observatories[result.Item1].Add(result.Item2);
                    }
                }
            });
            return ReadObservatoryDatabyStation(observatories, _cloudObservatoryService);
        }

        private CorrectedSurvey BuildCorrectedSurveyAfterValidateSurvey(RawSurvey rawSurvey)
        {
            CorrectedSurvey correctedSurvey = rawSurvey.CorrectedSurvey;
            //here should make sure each raw survey has related correct survey
            if (correctedSurvey == null)
            {
                correctedSurvey = rawSurvey.CreateDefaultCorrectedSurvey();
            }
            try
            {
                if (!_surveyValidator.ValidateRawSurvey(rawSurvey))
                {
                    return null;
                }
                if (correctedSurvey.State == MxSState.Deleted)
                {
                    correctedSurvey.Reset();
                }
            }
            catch (Exception ex)
            {
                // _logger.Value.Error(ex.Message);
                if (correctedSurvey != null)
                {
                    correctedSurvey.SurveyStatus = MxSSurveyStatus.Error;
                    correctedSurvey.ErrorMessage = "Exception: " + ex.Message;
                    return null;
                }
            }

            return correctedSurvey;
        }

        private IDictionary<Guid, IList<ObservatoryReading>> ReadObservatoryDatabyStation(Dictionary<Guid, IList<DateTime>> observatorystationsWithTime,ICloudObservatoryService cloudObservatoryService)
        {
            return observatorystationsWithTime.ReadObservatoryDatabyStation(_observatoryService,cloudObservatoryService);
        }

        private void UpdateLastEditBy(IList<RawSurvey> surveys, bool isAutoProcessEnabled)
        {
            foreach (RawSurvey rawSurvey in surveys)
            {
                CorrectedSurvey correctedSurvey = rawSurvey.CorrectedSurvey;
                if (correctedSurvey != null)
                {
                    if (string.IsNullOrEmpty(correctedSurvey.LastEditedBy))
                    {
                        if (isAutoProcessEnabled)
                        {
                            correctedSurvey.TypeEditedBy = MxSConstants.UserName;
                        }
                    }
                }
            }
        }

        private DateTime RoundToSecond(DateTime dt)
        {
            return new DateTime(dt.Year, dt.Month, dt.Day,
                                dt.Hour, dt.Minute, dt.Second);
        }


        public ResultObject<ProcessRawSurveyResponse> ImportRawSurveysWithSkipPreview(ImportRawSurveySkipPreviewRequest importRawSurveySkipPreviewRequest)
        {
            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();

            Well importToWell = null;
            if (importRawSurveySkipPreviewRequest != null && importRawSurveySkipPreviewRequest.CompressedWell != null)
            {
                importToWell = GZipCompression.DecompressAndDeserialize<Well>(importRawSurveySkipPreviewRequest.CompressedWell);
            }


            ExportImportTemplateInformation configurtionInformation = _mxSExportImportRepository.GetExportImportTemplateInformation(importRawSurveySkipPreviewRequest.TemplateId);


            if (configurtionInformation != null)
            {
                MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration? oldTemplate = configurtionInformation.Data?.ConvertToObject<MaxSurvey.Core.Infrastructure.Models.Template.ImportTemplateConfiguration>();

                string errorMessage = "";
                ImportTemplateConfiguration? template = JsonConvert.DeserializeObject<ImportTemplateConfiguration>(JsonConvert.SerializeObject(oldTemplate));

                string fullFilePath = Path.Combine(template.InputFolder, template.ImportFileName);

                lock (_lock)
                {
                    DataSet? dataSet = null;
                    if (Path.GetExtension(fullFilePath) == ".xls")
                    {
                        dataSet = _serverExcelImportService.ReadAllExcelSheetsFromXLS(fullFilePath);
                    }
                    else
                    {
                        dataSet = _serverExcelImportService.ReadAllSheetsFromExcel(fullFilePath);
                    }
                    if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables.Contains(template.SelectedSheet))
                    {
                        DataTable dataTable = new DataTable();
                        DataTable formattedDataTableForMapping = _importTemplateDataFormatter.GetFormattedDataTableForMapping(dataSet.Tables[template.SelectedSheet]);

                        if (formattedDataTableForMapping.Rows.Count == 0)
                        {
                            errorMessage = MxSTemplateConstant.SheetExistingErrorMessage;
                            return null;
                        }

                        dataTable = _serverExcelImportService.LoadAndFormatData(formattedDataTableForMapping, template, importToWell);
                        bool isValidationOk = true;
                        DataTable result = _previewHelperService.FormatDataTableForPreview(dataTable, template, importToWell, ref isValidationOk);

                        if (!isValidationOk)
                        {
                            errorMessage = "Validation errors while importing surveys";
                            processResponse.AddError(errorMessage);
                        }
                        else
                        {
                            if (result != null)
                            {
                                ImportSurveyResult importSurvey = new ImportSurveyResult()
                                {
                                    ImportGridData = new SurveyGrid<ResultSurveyValue>()
                                    {
                                        Rows = _serverExcelImportService.GetRows(result).ToList(),
                                        Columns = _serverExcelImportService.GetColumns(result)
                                    }
                                };

                                return ImportRawSurveysAndProcess(importRawSurveySkipPreviewRequest.AutoProcessSurvey, importRawSurveySkipPreviewRequest.IsExcelImport, importToWell, importSurvey, true);
                            }
                        }
                    }
                    else
                    {
                        errorMessage = MxSTemplateConstant.SheetExistingErrorMessage;
                        processResponse.AddError(errorMessage);
                    }
                }
            }

            return processResponse;
        }

        public ResultObject<ProcessRawSurveyResponse> ImportRawSurveysAndProcess(bool autoProcessSurvey, bool isExcelImport, Well well, ImportSurveyResult importSurvey, bool skipPreview = false)
        {

            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();

            string message = "";
            Dictionary<string, Run> currentImportedRuns = new Dictionary<string, Run>();
            List<PotentialSurvey> selectedSurveys = new List<PotentialSurvey>();

            string? runNumber = "";
            string? serialNumber = "";

            foreach (SurveyRow<ResultSurveyValue> row in importSurvey.ImportGridData.Rows)
            {
                PotentialSurvey potentialSurvey = new PotentialSurvey();

                int newColumnIndex = importSurvey.ImportGridData.Columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.IsNewColumn));

                if (newColumnIndex != -1)
                {
                    potentialSurvey.IsNew = row.Values[newColumnIndex].Value.ToString().Equals(MxSTemplateConstant.Yes) ? true : false;
                }

                int runIndex = importSurvey.ImportGridData.Columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.Run));

                int serialIndex = importSurvey.ImportGridData.Columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.SerialNumber));

                if (serialIndex != -1)
                {
                    runNumber = row.Values[runIndex].Value.ToString();
                }
                if (serialIndex != -1)
                {
                    serialNumber = row.Values[serialIndex].Value.ToString();
                }
                RawSurvey rawSurvey = GetRawSurvey(importSurvey.ImportGridData.Columns, row, well);

                if (rawSurvey == null)
                    continue;
                potentialSurvey.RawSurvey = rawSurvey;

                string key = $"{runNumber}|{serialNumber}";
                if (!currentImportedRuns.ContainsKey(key))
                {
                    ConvertForSpecialHandlingOfValues(MxSTemplateConstant.Run, runNumber, potentialSurvey.RawSurvey);
                    ConvertForSpecialHandlingOfValues(MxSTemplateConstant.SerialNumber, serialNumber, potentialSurvey.RawSurvey);

                    currentImportedRuns[key] = potentialSurvey.RawSurvey.Run;
                }
                else
                {
                    currentImportedRuns[key].AddRawSurvey(rawSurvey);
                }

                if (skipPreview)
                {
                    if (row.Values[0].Value.Equals(MxSTemplateConstant.Yes))
                    {
                        selectedSurveys.Add(potentialSurvey);
                        row.Values[newColumnIndex].Value = MxSTemplateConstant.No;
                    }
                }
                else
                {
                    if (Convert.ToBoolean(row.Values[0].Value.ToString()) != false)
                    {
                        selectedSurveys.Add(potentialSurvey);
                        row.Values[newColumnIndex].Value = MxSTemplateConstant.No;
                    }
                }

            }
            List<RawSurvey>? importRawSurveys = new List<RawSurvey>();
            if (selectedSurveys.Count > 0)
            {
                var surveysTemp = DataModelHelper.DeepClone(selectedSurveys);

                ImportSelectedSurveys(isExcelImport, autoProcessSurvey, selectedSurveys, well, ref message);

                if (autoProcessSurvey)
                {
                    var rawSurveys = surveysTemp.Where(s => s.IsNew && (s.RawSurvey.Run != null && s.RawSurvey.Run.RunNumber != MxSConstant.OrphanRunNumber)).Select(s => s.RawSurvey).ToList();

                    ProcessRawSurvey(rawSurveys, well, autoProcessSurvey);
                }


                //importRawSurveys = selectedSurveys.Select(s => s.RawSurvey).Where(survey => survey.Run != null)
                //.Select(survey => well.AllRawSurveys!
                //    .FirstOrDefault(s => s.Depth == survey.Depth && s.DateTime == survey.DateTime && s.Run.RunNumber == survey.Run.RunNumber))
                //.Where(selectedSurvey => selectedSurvey != null)
                //.ToList();

            }

            //var rawSurveysWithRun = importRawSurveys.Select(rawsurvey => rawsurvey.Run)
            //                                        .DistinctBy(run => run.RunNumber)
            //                                        .ToDictionary(run => run.RunNumber, run => run);

            //rawSurveysWithRun.Values.ToList().ForEach(run => run.AddForeignKey(well));

            // Need uncomment if any issues comes 
            //RemoveReferenceLoop(well);

            well.AddForeignKey();
            byte[] updatedWelldata = GZipCompression.SerializeAndCompress(well);
            //var runsData = rawSurveysWithRun.Values.Any()
            //    ? GZipCompression.SerializeAndCompress(rawSurveysWithRun.Values.ToList())
            //    : default(byte[]);

            processResponse.Data = new ProcessRawSurveyResponse
            {
                Well = updatedWelldata,
                ImportLogs = message
            };

            return processResponse;
        }
        private List<CorrectedSurvey> WrapperCorrectedSurveys(List<ShortSurvey> shortSurveys)
        {
            var wrapperCorrectedSurveys = new List<CorrectedSurvey>();
            foreach (ShortSurvey shortSurvey in shortSurveys)
            {
                if (shortSurvey.Enabled)
                {
                    wrapperCorrectedSurveys.Add(new CorrectedSurvey(shortSurvey));
                }
            }
            return wrapperCorrectedSurveys;
        }
        public byte[] ProcessSurveyTypeChange(ProcessSurveyTypeChangeRequest surveyTypeChangeRequest)
        {
            Well well = null;
            if (surveyTypeChangeRequest != null && surveyTypeChangeRequest.CompressedWell != null)
            {
                well = GZipCompression.DecompressAndDeserialize<Well>(surveyTypeChangeRequest.CompressedWell);
            }

            List<Guid> CorrectedSurveyIds = surveyTypeChangeRequest.CorrectedSurveys.Select(c => c.Id).ToList();

            if (well != null && well.AutoCalcPosition && CorrectedSurveyIds.Any())
            {
                var selectedCorrectedSurveys = well.AllCorrectedSurveys.Where(c => CorrectedSurveyIds.Contains(c.Id)).ToList();

                // Handle ShortSurveys separately
                var selectedShortSurveys = well.AllShortSurveys.Where(s => CorrectedSurveyIds.Contains(s.Id)).ToList();
                foreach (var requestSurvey in surveyTypeChangeRequest.CorrectedSurveys)
                {
                    ShortSurvey? shortSurvey = selectedShortSurveys.FirstOrDefault(s => s.Id == requestSurvey.Id);
                    if (shortSurvey != null)
                    {
                        shortSurvey.SurveyType = requestSurvey.SurveyType;
                        selectedCorrectedSurveys.Add(new CorrectedSurvey(shortSurvey));
                    }
                }

                double maxDepth = selectedCorrectedSurveys.Max(c => c.Depth);

                List<CorrectedSurvey>? listOfAffectedSurveys = well.AllCorrectedSurveys.Where(c => c.Depth > maxDepth && c.SurveyType == MxSSurveyType.Definitive).ToList();

                if (listOfAffectedSurveys != null && surveyTypeChangeRequest.DefinitivePositionWarning)
                {
                    // "Warning, the position of deeper definitive surveys will be reprocessed"
                }

                selectedCorrectedSurveys.AddRange(listOfAffectedSurveys);

                List<CorrectedSurvey> surveyToProcess = new List<CorrectedSurvey>();

                foreach (CorrectedSurvey correctedSurvey in selectedCorrectedSurveys)
                {
                    if (correctedSurvey != null)
                    {
                        if (correctedSurvey.SurveyType == MxSSurveyType.Definitive)
                        {
                            surveyToProcess.Add(correctedSurvey);
                        }
                        else
                        {
                            correctedSurvey.ResetPositionValues();
                            correctedSurvey.ResetUncertainityValues();
                            if (correctedSurvey.RawSurvey != null && correctedSurvey.RawSurvey.IsShortSurvey())
                            {
                                ShortSurvey? shortSurvey = well.AllShortSurveys.FirstOrDefault(s => s.Depth.CompareDouble(correctedSurvey.Depth) && s.DateTime == correctedSurvey.DateTime);
                                if (shortSurvey != null)
                                {
                                    shortSurvey.ResetPositionValues();
                                    shortSurvey.ResetUncertainityValues();
                                }
                            }
                        }
                    }
                }

                if (surveyToProcess != null && surveyToProcess.Any())
                {
                    UpdateObservatoryInWell(surveyToProcess);
                    ProcessSurveys(surveyToProcess, surveyTypeChangeRequest.ProcessCorrectedSurveyForPosition);
                    ProcessSurveys(surveyToProcess, surveyTypeChangeRequest.ProcessCorrectedSurveyForUncertainity);
                }

                well.AddForeignKey();

                byte[] updatedWelldata = GZipCompression.SerializeAndCompress(well);

                return updatedWelldata;
            }
            return GZipCompression.SerializeAndCompress(well);
        }

        private bool ConfirmReprocessDefinitiveSurveys(List<CorrectedSurvey> correctedSurveys)
        {
            //ToDo -Naveen - Uncomment the code if needed.

            //if (CheckForDefinitiveSurveys(correctedSurveys))
            //{
            //    if (_messageService.Confirm("Warning, you are about to reprocess one or more definitive surveys.\n Are you sure you wish to continue?") == System.Windows.MessageBoxResult.No)
            //    {
            //        return false;
            //    }

            //}
            return true;
        }

        public RawSurvey GetRawSurvey(List<string> columns, SurveyRow<ResultSurveyValue> row, Well well)
        {
            try
            {
                RawSurvey rawSurvey = new RawSurvey() { ImportSource = MxSImportFileType.Excel };

                int dateTimeIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.DateTimeVariableName));
                if (dateTimeIndex > -1)
                    rawSurvey.DateTime = Convert.ToDateTime(row.Values[dateTimeIndex].Value.ToString());

                int enabledIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.Enabled));
                if (enabledIndex > -1)
                    rawSurvey.Enabled = Convert.ToBoolean(row.Values[enabledIndex].Value.ToString());

                int depthIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.Depth));
                if (depthIndex > -1)
                {
                    double depth = Convert.ToDouble(row.Values[depthIndex].Value.ToString());
                    if (well.UnitSystem == MxSUnitSystemEnum.Metric)
                    {
                        depth = UnitConverter.Convert(well.UnitSystem, MxSUnitSystemEnum.English, depth, MxSFormatType.MeasuredDepthDistance);
                    }
                    rawSurvey.Depth = depth;
                }

                int gxRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.GxRaw));
                if (gxRawIndex > -1)
                    rawSurvey.Gx = Convert.ToDouble(row.Values[gxRawIndex].Value.ToString());

                int gyRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.GyRaw));
                if (gyRawIndex > -1)
                    rawSurvey.Gy = Convert.ToDouble(row.Values[gyRawIndex].Value.ToString());

                int gzRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.GzRaw));
                if (gzRawIndex > -1)
                    rawSurvey.Gz = Convert.ToDouble(row.Values[gzRawIndex].Value.ToString());


                int bxRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.BxRaw));
                if (bxRawIndex > -1)
                    rawSurvey.Bx = Convert.ToDouble(row.Values[bxRawIndex].Value.ToString());

                int byRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.ByRaw));
                if (byRawIndex > -1)
                    rawSurvey.By = Convert.ToDouble(row.Values[byRawIndex].Value.ToString());

                int bzRawIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.BzRaw));
                if (bzRawIndex > -1)
                {
                    if (double.TryParse(row.Values[bzRawIndex].Value?.ToString(), out double Bz))
                    {
                        rawSurvey.Bz = Bz;
                        //rawSurvey.Bz = Convert.ToDouble(row.Values[bzRawIndex].Value.ToString());
                    }

                    int mwdIncIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.MWDInc));
                    if (mwdIncIndex > -1)
                        rawSurvey.MWDInclination = Convert.ToDouble(row.Values[mwdIncIndex].Value.ToString());

                    int mwdLCIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.MWDLC));
                    if (mwdLCIndex > -1)
                        rawSurvey.MWDLongCollar = Convert.ToDouble(row.Values[mwdLCIndex].Value.ToString());

                    MxSSurveyPumpStatus pumpStatus = MxSSurveyPumpStatus.NA;
                    int pumpStatusIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.PumpStatus));
                    if (pumpStatusIndex > -1 && Enum.TryParse(Convert.ToString(row.Values[pumpStatusIndex].Value.ToString()), true, out pumpStatus))
                    {
                        rawSurvey.PumpStatus = pumpStatus;
                    }

                    MxSAzimuthTypeEnum azimuthType = MxSAzimuthTypeEnum.NA;
                    int azimuthTypeIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.AzimuthType));
                    if (azimuthTypeIndex > -1)
                    {
                        if (Enum.TryParse(Convert.ToString(row.Values[azimuthTypeIndex].Value.ToString()), true, out azimuthType))
                        {
                            rawSurvey.AzimuthType = azimuthType;
                        }
                    }

                    int mwdSCIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.MWDSC));
                    if (mwdSCIndex > -1)
                        rawSurvey.MWDShortCollar = Convert.ToDouble(row.Values[mwdSCIndex].Value.ToString());

                    int sagIncIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.SagInc));
                    if (sagIncIndex > -1)
                    {
                        if (double.TryParse(row.Values[sagIncIndex].Value?.ToString(), out double sagInclination))
                        {
                            rawSurvey.SagInclination = sagInclination;

                            //  rawSurvey.SagInclination = Convert.ToDouble(row.Values[sagIncIndex].Value.ToString());

                        }
                    }

                    //int temperatureIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.Temperature));
                    //if (temperatureIndex > -1)
                    //{
                    //    double temperature = Convert.ToDouble(row.Values[temperatureIndex].Value.ToString());
                    //    if (well.UnitSystem == MxSUnitSystemEnum.Metric)
                    //    {
                    //        temperature = UnitConverter.Convert(well.UnitSystem, MxSUnitSystemEnum.English, temperature, MxSFormatType.Temperature);
                    //    }
                    //    rawSurvey.Temperature = temperature;
                    //}
                    int temperatureIndex = columns.FindIndex(c => c.StartsWith(MxSTemplateConstant.Temperature));
                    if (temperatureIndex > -1)
                    {
                        if (double.TryParse(row.Values[temperatureIndex].Value?.ToString(), out double temperature))
                        {
                            if (well.UnitSystem == MxSUnitSystemEnum.Metric)
                            {
                                temperature = UnitConverter.Convert(well.UnitSystem, MxSUnitSystemEnum.English, temperature, MxSFormatType.Temperature);
                            }
                            rawSurvey.Temperature = temperature;
                        }
                    }


                }
                return rawSurvey;
            }
            catch
            {
                return null;
            }
        }

        private object ConvertForSpecialHandlingOfValues(string columnName, object value, RawSurvey rawSurvey)
        {
            if (columnName.Equals(MxSTemplateConstant.Run))
            {
                Run run = null;
                if (rawSurvey.Run != null)
                {
                    rawSurvey.Run.RunNumber = value.ToString();
                    run = rawSurvey.Run;
                }
                else
                {
                    run = new Run() { RunNumber = value.ToString() };
                    _logger.LogCritical("Run object was null while importing surveys. Created new Run object with RunNumber: {RunNumber}", value.ToString());
                    run.CreateSolution(GetMandatoryRules());
                    _logger.LogCritical("Availaible Mandatory Rules in the Solution : {RunNumber}", run?.Solutions?.Count);
                }

                if (run != null)
                {
                    run.AddRawSurvey(rawSurvey);
                }
            }
            else if (columnName.Equals("Serial Number"))
            {
                string serialNumber = value != null ? value.ToString() : string.Empty;
                if (rawSurvey.Run != null)
                {
                    rawSurvey.Run.SerialNumber = serialNumber;
                }
                else
                {
                    return new Run() { SerialNumber = serialNumber };
                }
            }
            else if (columnName.Equals("Pump Status"))
            {
                rawSurvey.PumpStatus = (MxSSurveyPumpStatus)(Enum.Parse(typeof(MxSSurveyPumpStatus), value.ToString()));
            }
            else if (columnName.Equals("Azimuth Type"))
            {
                rawSurvey.AzimuthType = (MxSAzimuthTypeEnum)(Enum.Parse(typeof(AzimuthTypeEnum), value.ToString()));
            }
            return value;
        }

        private List<MaxSurveyRule> GetMandatoryRules()
        {
            List<MaxSurveyRule> mandatoryRules = new List<MaxSurveyRule>();

            ResultObject<List<MaxSurveyRule>> maxSurveyRules = _mxSWebAppCommunicator.GetServerResponse<List<MaxSurveyRule>>($"{ASARouteConstants.GetASAGlobalMandatoryRules}", _tokenService.GetAccessToken());
            _logger.LogCritical("Fetched mandatory rules from ASA. Success: {Success}, Rule Count: {RuleCount}", maxSurveyRules.Success, maxSurveyRules.Data?.Count ?? 0);
            if (maxSurveyRules.Success && maxSurveyRules.Data.Any())
            {
                mandatoryRules.AddRange(maxSurveyRules.Data.OrderBy(r => r.RuleName).ToList());
            }
            _logger.LogCritical("Total mandatory rules fetched: {MandatoryRuleCount}", mandatoryRules.Count);
            return mandatoryRules;
        }

        private List<RawSurvey> ImportSelectedSurveys(bool isExcelImport, bool autoProcessed, List<PotentialSurvey> selctedSurveys, Well well, ref string message)
        {
            var invalidSurveys = selctedSurveys.Select(s => s.RawSurvey).Where(s => s.Depth < 0).ToList();
            var surveysToImport = selctedSurveys.Where(s => s.IsNew).Select(s => s.RawSurvey).Where(s => s != null).ToList();
            if (selctedSurveys.Count != surveysToImport.Count)
            {
                message += invalidSurveys.Count > 0 ? string.Format("Error: Selected {0} surveys, skipping {1} invalid depth surveys and {2} short surveys.\n",
                   selctedSurveys.Count,
                   invalidSurveys.Count,
                   selctedSurveys.Count - surveysToImport.Count - invalidSurveys.Count)
                   : string.Format("Selected {0} surveys and skipping {1} surveys.\n",
                     selctedSurveys.Count, selctedSurveys.Count - surveysToImport.Count);
            }

            var futureDatesSurveys = surveysToImport.Select(r => r).TakeWhile(IsFutureDateSurvey).ToList();

            if (futureDatesSurveys.Count > 0)
            {
                // update the code.
            }

            Import(isExcelImport, autoProcessed, surveysToImport, well, ref message);
            return surveysToImport;
        }

        private bool IsFutureDateSurvey(RawSurvey rawSurvey)
        {
            return rawSurvey.DateTime > DateTime.Now.AddHours(24);
        }

        private void Import(bool isExcelImport, bool autoProcessed, List<RawSurvey> importRawSurveys, Well well, ref string message)
        {
            ImportSurveys(importRawSurveys, well, ref message);

            if (isExcelImport && autoProcessed)
            {
                var rawSurveys = importRawSurveys.Where(s => s.Enabled).ToList();

                ProcessRawSurvey(rawSurveys, well, autoProcessed);
            }


        }

        private void ImportSurveys(List<RawSurvey> importRawSurveys, Well well, ref string message)
        {
            if (importRawSurveys != null && importRawSurveys.Count == 0)
            {
                return;
            }
            AssociateRawSurveyWithWell(importRawSurveys, well, ref message);
        }

        private void AssociateRawSurveyWithWell(List<RawSurvey> importRawSurveys, Well well, ref string message)
        {
            // Build composite keys using BOTH RunNumber and SerialNumber
            List<string> newRawSurveyRunKeys = new List<string>();

            importRawSurveys.ForEach(r =>
            {
                string key = $"{r.Run.RunNumber}|{r.Run.SerialNumber ?? string.Empty}";
                if (!newRawSurveyRunKeys.Contains(key))
                {
                    newRawSurveyRunKeys.Add(key);
                }
            });

            foreach (string rawSurveyRunKey in newRawSurveyRunKeys)
            {
                int importNumber = 0;
                int updateNumber = 0;

                // Parse the composite key
                var parts = rawSurveyRunKey.Split('|');
                string runNumber = parts[0];
                string serialNumber = parts.Length > 1 ? parts[1] : string.Empty;

                foreach (RawSurvey importedSurvey in importRawSurveys)
                {
                    // Match surveys by BOTH RunNumber and SerialNumber
                    if (importedSurvey.Run.RunNumber == runNumber &&
                        (importedSurvey.Run.SerialNumber ?? string.Empty) == serialNumber)
                    {
                        RawSurvey clonedSurvey = new RawSurvey(importedSurvey);

                        if (clonedSurvey.IsShortSurvey())
                        {
                            // Find run by BOTH RunNumber AND SerialNumber
                            Run run = FindRunByNumberAndSerial(well, clonedSurvey.Run.RunNumber, clonedSurvey.Run.SerialNumber);

                            if (run == null)
                            {
                                run = GetNewRun(well, clonedSurvey, message);
                            }

                            if (!run.GetAllShortSurveys().Any(s => s.DateTime == clonedSurvey.DateTime && s.Depth.CompareDouble(clonedSurvey.Depth)))
                            {
                                run.AddShortSurvey(clonedSurvey.GetShortSurvey());
                            }
                        }
                        else
                        {
                            clonedSurvey.CreateDefaultCorrectedSurvey();

                            // Find run by BOTH RunNumber AND SerialNumber
                            Run run = FindRunByNumberAndSerial(well, clonedSurvey.Run.RunNumber, clonedSurvey.Run.SerialNumber);

                            if (run != null)
                            {
                                if (run.FindExistingRawSurvey(clonedSurvey.DateTime, clonedSurvey.Depth) != null)
                                {
                                    updateNumber++;
                                }
                                else
                                {
                                    run.AddRawSurvey(clonedSurvey);
                                    importNumber++;
                                }
                            }
                            else
                            {
                                Run newRun = GetNewRun(well, clonedSurvey, message);
                                newRun.AddRawSurvey(clonedSurvey);
                                importNumber++;
                            }
                        }
                    }
                }

                if (importNumber > 0)
                {
                    message += string.Format("Finished inserting {0} surveys for Run {1}, Serial {2}.\n",
                        importNumber, runNumber, string.IsNullOrEmpty(serialNumber) ? "N/A" : serialNumber);
                }

                if (updateNumber > 0)
                {
                    message += string.Format("Finished updating {0} surveys for Run {1}, Serial {2}.\n",
                        updateNumber, runNumber, string.IsNullOrEmpty(serialNumber) ? "N/A" : serialNumber);
                }
            }
        }

        private Run GetNewRun(Well well, RawSurvey clonedSurvey, string message)
        {
            string runNumber = clonedSurvey.Run.RunNumber;
            string serialNumber = clonedSurvey.Run.SerialNumber;

            // Check if a run with the same RunNumber already exists (for determining Primary/Secondary)
            bool runNumberExists = well.Runs.Any(r =>
                r.State != MxSState.Deleted &&
                string.Compare(r.RunNumber, runNumber, StringComparison.OrdinalIgnoreCase) == 0);

            // Determine if this should be Primary or Secondary
            MxSPrimaryOrSecondary primaryOrSecondary = runNumberExists
                ? MxSPrimaryOrSecondary.Secondary
                : MxSPrimaryOrSecondary.Primary;

            // Create the new run with correct PrimaryOrSecondary designation
            Run newRun = new Run
            {
                RunNumber = runNumber,
                SerialNumber = serialNumber,
                PrimaryOrSecondary = primaryOrSecondary,
                ToolType = clonedSurvey.Run.ToolType,
                DistanceToBit = clonedSurvey.Run.DistanceToBit,
                StartTime = clonedSurvey.Run.StartTime,
                EndTime = clonedSurvey.Run.EndTime,
                StartDepth = 0,
                EndDepth = MxSConstant.MaximumDepth,
                ShowEnd = true
            };

            well.AddRun(newRun);

            LogCreatedRun(newRun, message);
            CreateDefaultSolutionForRun(newRun, message);

            _logger.LogInformation(
                "Created new {PrimaryOrSecondary} run: RunNumber={RunNumber}, SerialNumber={SerialNumber}",
                primaryOrSecondary, runNumber, serialNumber ?? "N/A");

            return newRun;
        }

        private void LogCreatedRun(Run run, string message)
        {
            message += string.Format("Create run automatically: {0} {1} {2} {3}.\n", run.RunNumber, run.SerialNumber, run.PrimaryOrSecondary, run.ToolType.GetDescription());
        }

        private void CreateDefaultSolutionForRun(Run run, string message)
        {
            if (run.Solutions.Count == 0)
            {
                Solution solution = run.CreateSolution(GetMandatoryRules());
                message += string.Format("Create run automatically: {0} {1} {2} {3}.\n", run.RunNumber, run.SerialNumber, run.PrimaryOrSecondary, run.ToolType.GetDescription());
            }
        }

        private List<RawSurvey> ProcessRawSurvey(List<RawSurvey> rawsurvey, Well well, bool isAutoProcessed)
        {
            if (well != null)
            {
                var currentWellRawSurveys = well.AllRawSurveys;
                List<RawSurvey> SelectedRawSurveys = new List<RawSurvey>();

                foreach (var survey in rawsurvey)
                {
                    RawSurvey? selectedSurvey;
                    if (survey.Run != null)
                    {
                        selectedSurvey = currentWellRawSurveys.Where(s => s.Depth == survey.Depth && s.DateTime == survey.DateTime &&
                        (s.Run.RunNumber == survey.Run.RunNumber)).FirstOrDefault();
                    }
                    else
                    {
                        selectedSurvey = currentWellRawSurveys.Where(s => s.Depth == survey.Depth && s.DateTime == survey.DateTime).FirstOrDefault();
                    }

                    if (selectedSurvey != null)
                    {
                        //ToDo - Naveen - Uncomment the condition if requried.
                        //if (survey.State == MxSState.Modified || survey.State == MxSState.Added)
                        {
                            selectedSurvey.UpdateRawSurveyValues(survey);
                            selectedSurvey.ResetCorrectedSurvey();
                        }
                        SelectedRawSurveys.Add(selectedSurvey);
                    }
                }

                if (SelectedRawSurveys.Any())
                {
                    ProcessSurveys(SelectedRawSurveys, isAutoProcessed);
                }
                return SelectedRawSurveys;
            }
            return null;
        }

        public void ProcessSurveys(List<RawSurvey> surveys, bool isAutoProcessed)
        {
            MxSProcessingOptions processingOptions = new MxSProcessingOptions();
            processingOptions.IsProcessMSA = true;
            processingOptions.RunASA = false;
            processingOptions.ProcessingCaller = MxSSurveyProcessCaller.MaxSurveyClientPWA;

            UpdateObservatoryInWell(surveys);
            ProcessSurveys(surveys, processingOptions);
            UpdateLastEditBy(surveys, isAutoProcessed);
        }

        public ResultObject<ProcessRawSurveyResponse> ImportSurveysFromMRD(MxSUser loggedInUser, ImportSurveysPayload importSurveysPayload)
        {
            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();
            Well well = GZipCompression.DecompressAndDeserialize<Well>(importSurveysPayload?.CompressedWell);
            return ImportSurveysMrd(importSurveysPayload.SelectedRawSurveys, well, importSurveysPayload.SelectedRun, loggedInUser, importSurveysPayload.IsAutoProcessed);

        }

        private ResultObject<ProcessRawSurveyResponse> ImportSurveysMrd(List<TempSurveys> tempSurveys, Well well, string selectedRun, MxSUser user, bool autoProcessed)
        {
            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();
            List<RawSurvey> rawSurveys = new List<RawSurvey>();
            string msg = "";


            // DEDUPLICATE INPUT - Keep only the LAST entry for each Depth+DateTime combination
            var uniqueTempSurveys = tempSurveys
                .GroupBy(ts => new { ts.Depth, ts.DateTime })
                .Select(g => g.Last())  // Keep last entry (most recent data)
                .ToList();

            foreach (var tempSurvey in uniqueTempSurveys)
            {
                var survey = new RawSurvey
                {
                    Depth = tempSurvey.Depth,
                    Gx = tempSurvey.Gx,
                    Gy = tempSurvey.Gy,
                    Gz = tempSurvey.Gz,
                    Bx = tempSurvey.Bx,
                    By = tempSurvey.By,
                    Bz = tempSurvey.Bz,
                    DateTime = tempSurvey.DateTime,
                    ImportSource = (MxSImportFileType)tempSurvey.ImportSource,
                    LastEditedBy = user?.Email,
                    MWDInclination = tempSurvey.MWDInclination,
                    MWDShortCollar = tempSurvey.MWDShortCollar,
                    BvMeasured = tempSurvey.BvMeasured,
                    BhMeasured = tempSurvey.BhMeasured,
                    AzimuthType = (MxSAzimuthTypeEnum)tempSurvey.AzimuthType
                };
                if (tempSurvey.isSurveyinsite == true)
                {
                    survey.ImportSource = (MxSImportFileType)tempSurvey.ImportSource;
                    survey.MWDLongCollar = tempSurvey.MWDLongCollar;
                    survey.PumpStatus = (MxSSurveyPumpStatus)tempSurvey.PumpStatus;
                    survey.Temperature = tempSurvey.Temperature;
                    survey.SagInclination = tempSurvey.SagInclination;
                    survey.Inclination = tempSurvey.MWDInclination;
                    survey.GTotal = tempSurvey.GTotal;
                    survey.BTotal = tempSurvey.BTotal;
                    survey.Azimuth = tempSurvey.Azimuth;
                    survey.Inclination = tempSurvey.Inclination;
                }

                survey.Enabled = tempSurvey.Enabled ?? true;
                ConvertForSpecialHandlingOfValues(MxSTemplateConstant.Run, selectedRun, survey);

                if (tempSurvey.Serialnumber.HasValue && tempSurvey.Serialnumber.Value > 0)
                {
                    survey.Run.SerialNumber = tempSurvey.Serialnumber.Value.ToString();
                }

                if (tempSurvey.isSurveyinsite == true && tempSurvey.ToolfaceOffset.HasValue)
                {
                    survey.Run.ToolfaceOffset = tempSurvey.ToolfaceOffset.Value;
                }
                if (tempSurvey.isSurveyinsite == true)
                {
                    survey.Run.StartTime = tempSurvey.StartTime;
                    survey.Run.EndTime = tempSurvey.EndTime;
                    survey.Run.ToolType = (MxSToolTypeOptions)tempSurvey.Type;
                    survey.Run.DistanceToBit = tempSurvey.DistanceToBit.Value;
                }

                rawSurveys.Add(survey);
            }
            AssociateRawSurveyWithWell(rawSurveys, well, ref msg);
            if (autoProcessed)
            {
                var enabledRawSurveys = rawSurveys.Where(s => s.Enabled).ToList();
                ProcessRawSurvey(enabledRawSurveys, well, autoProcessed);
            }
            well.AddForeignKey();
            processResponse.Data = new ProcessRawSurveyResponse
            {
                Well = GZipCompression.SerializeAndCompress(well),
                ImportLogs = msg
            };
            return processResponse;
        }

        #region ClearReferenceLoop

        private static void RemoveReferenceLoop(List<Run>? runs)
        {
            if (runs == null) return;

            foreach (var run in runs)
            {
                ClearRunReferences(run);
                ClearRawSurveyReferences(run.RawSurveys);
                ClearSolutionReferences(run.Solutions);
                ClearShortSurveyReferences(run.ShortSurveys);
            }
        }

        private static void ClearRunReferences(Run run)
        {
            run.Well = null;
        }

        private static void ClearRawSurveyReferences(IEnumerable<RawSurvey>? rawSurveys)
        {
            if (rawSurveys == null) return;

            foreach (var rawSurvey in rawSurveys)
            {
                rawSurvey.Run = null;
                rawSurvey.Solution = null;
                rawSurvey.CorrectedSurvey.RawSurvey = null;
                rawSurvey.CorrectedSurvey.Values.ForEach(a => a.CorrectedSurvey = null);
            }
        }

        private static void ClearSolutionReferences(IEnumerable<Solution>? solutions)
        {
            if (solutions == null) return;

            foreach (var solution in solutions)
            {
                solution.Run = null;
                solution.ASAPreconditionRules.ForEach(a => a.Solution = null);
                solution.ASARules.ForEach(a => a.Solution = null);
                solution.ObservatoryStation = null;
                solution.PlanSurveys.ForEach(a => a.Solution = null);
            }
        }

        private static void ClearShortSurveyReferences(IEnumerable<ShortSurvey>? shortSurveys)
        {
            if (shortSurveys == null) return;

            foreach (var shortSurvey in shortSurveys)
            {
                shortSurvey.Run = null;
            }
        }

        #endregion ClearReferenceLoop

        public ResultObject<ProcessRawSurveyResponse> ImportSurveysFromGrid(ImportSurveysPayload payload)
        {
            ResultObject<ProcessRawSurveyResponse> processResponse = new ResultObject<ProcessRawSurveyResponse>();
            if (payload != null)
            {
                Dictionary<string, Run> currentImportedRuns = new Dictionary<string, Run>();
                List<RawSurvey> selectedSurveys = new List<RawSurvey>();
                string message = "";
                Well well = GZipCompression.DecompressAndDeserialize<Well>(payload?.CompressedWell);

                if (well != null)
                {
                    foreach (var obj in payload.ImportGridData)
                    {
                        var gridData = JsonConvert.DeserializeObject<Dictionary<string, object>>(obj.ToString());

                        RawSurvey rawSurvey = GetRawSurvey(gridData, well);

                        string runNumber = gridData["Run"].ToString();
                        string serialNumber = gridData["SerialNumber"].ToString();

                        string key = $"{runNumber}|{serialNumber}";

                        if (!currentImportedRuns.ContainsKey(key))
                        {
                            _logger.LogCritical($"ImportSurveysFromGrid: Creating new run for RunNumber: {runNumber}");
                            ConvertForSpecialHandlingOfValues(MxSTemplateConstant.Run, runNumber, rawSurvey);
                            ConvertForSpecialHandlingOfValues(MxSTemplateConstant.SerialNumber, serialNumber, rawSurvey);

                            currentImportedRuns[key] = rawSurvey.Run;
                        }
                        else
                        {
                            currentImportedRuns[key].AddRawSurvey(rawSurvey);
                        }

                        selectedSurveys.Add(rawSurvey);
                    }

                    ImportSelectedSurveys(true, payload.IsAutoProcessed, selectedSurveys, well, ref message);

                    well.AddForeignKey();
                    byte[] updatedWelldata = GZipCompression.SerializeAndCompress(well);

                    processResponse.Data = new ProcessRawSurveyResponse
                    {
                        Well = updatedWelldata,
                        ImportLogs = message
                    };

                    return processResponse;

                }
            }
            return processResponse;

        }

        private RawSurvey GetRawSurvey(Dictionary<string, object> gridData, Well well)
        {
            try
            {
                RawSurvey rawSurvey = new RawSurvey() { ImportSource = MxSImportFileType.DataGrid };

                if (gridData.ContainsKey(MxSTemplateConstant.GridDateTimeVariableName))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.GridDateTimeVariableName].ToString()))
                    {
                        rawSurvey.DateTime = Convert.ToDateTime(gridData[MxSTemplateConstant.GridDateTimeVariableName].ToString());
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.Enabled))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.Enabled].ToString()))
                    {
                        rawSurvey.Enabled = Convert.ToBoolean(gridData[MxSTemplateConstant.Enabled].ToString());
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.Depth))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.Depth].ToString()))
                    {
                        double depth = Convert.ToDouble(gridData[MxSTemplateConstant.Depth].ToString());
                        if (well.UnitSystem == MxSUnitSystemEnum.Metric)
                        {
                            depth = UnitConverter.Convert(well.UnitSystem, MxSUnitSystemEnum.English, depth, MxSFormatType.MeasuredDepthDistance);
                        }
                        rawSurvey.Depth = depth;
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.GxRaw))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.GxRaw].ToString()))
                    {
                        rawSurvey.Gx = Convert.ToDouble(gridData[MxSTemplateConstant.GxRaw].ToString());
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.GyRaw))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.GyRaw].ToString()))
                    {
                        rawSurvey.Gy = Convert.ToDouble(gridData[MxSTemplateConstant.GyRaw].ToString());
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.GzRaw))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.GzRaw].ToString()))
                    {
                        rawSurvey.Gz = Convert.ToDouble(gridData[MxSTemplateConstant.GzRaw].ToString());
                    }
                }


                if (gridData.ContainsKey(MxSTemplateConstant.BxRaw))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.BxRaw].ToString()))
                    {
                        rawSurvey.Bx = Convert.ToDouble(gridData[MxSTemplateConstant.BxRaw].ToString());
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.ByRaw))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.ByRaw].ToString()))
                    {
                        rawSurvey.By = Convert.ToDouble(gridData[MxSTemplateConstant.ByRaw].ToString());
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.BzRaw))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.BzRaw].ToString()))
                    {
                        rawSurvey.Bz = Convert.ToDouble(gridData[MxSTemplateConstant.BzRaw].ToString());
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.MWDInc))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.MWDInc].ToString()))
                    {
                        rawSurvey.MWDInclination = Convert.ToDouble(gridData[MxSTemplateConstant.MWDInc].ToString());
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.MWDLC))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.MWDLC].ToString()))
                    {
                        rawSurvey.MWDLongCollar = Convert.ToDouble(gridData[MxSTemplateConstant.MWDLC].ToString());
                    }
                }


                MxSSurveyPumpStatus pumpStatus = MxSSurveyPumpStatus.NA;
                if (gridData.ContainsKey(MxSTemplateConstant.GridPumpStatus))
                {
                    if (Enum.TryParse(Convert.ToString(gridData[MxSTemplateConstant.GridPumpStatus].ToString()), true, out pumpStatus))
                    {
                        rawSurvey.PumpStatus = pumpStatus;
                    }
                }

                MxSAzimuthTypeEnum azimuthType = MxSAzimuthTypeEnum.NA;

                if (gridData.ContainsKey(MxSTemplateConstant.GridAzimuthType))
                {
                    if (Enum.TryParse(Convert.ToString(gridData[MxSTemplateConstant.GridAzimuthType].ToString()), true, out azimuthType))
                    {
                        rawSurvey.AzimuthType = azimuthType;
                    }
                }


                if (gridData.ContainsKey(MxSTemplateConstant.MWDSC))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.MWDSC].ToString()))
                    {
                        rawSurvey.MWDShortCollar = Convert.ToDouble(gridData[MxSTemplateConstant.MWDSC].ToString());
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.SagInc))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.SagInc].ToString()))
                    {
                        rawSurvey.SagInclination = Convert.ToDouble(gridData[MxSTemplateConstant.SagInc].ToString());
                    }
                }

                if (gridData.ContainsKey(MxSTemplateConstant.Temperature))
                {
                    if (!String.IsNullOrEmpty(gridData[MxSTemplateConstant.Temperature].ToString()))
                    {
                        double temperature = Convert.ToDouble(gridData[MxSTemplateConstant.Temperature].ToString());
                        if (well.UnitSystem == MxSUnitSystemEnum.Metric)
                        {
                            temperature = UnitConverter.Convert(well.UnitSystem, MxSUnitSystemEnum.English, temperature, MxSFormatType.Temperature);
                        }
                        rawSurvey.Temperature = temperature;
                    }
                }

                return rawSurvey;

            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Finds a run by both RunNumber and SerialNumber.
        /// Returns exact match only - does not fall back to Primary run.
        /// </summary>
        private Run FindRunByNumberAndSerial(Well well, string runNumber, string serialNumber)
        {
            string normalizedSerial = serialNumber ?? string.Empty;

            // First, try exact match (RunNumber + SerialNumber)
            var exactMatch = well.Runs.FirstOrDefault(r =>
                r.State != MxSState.Deleted &&
                string.Compare(r.RunNumber, runNumber, StringComparison.OrdinalIgnoreCase) == 0 &&
                (r.SerialNumber ?? string.Empty) == normalizedSerial);

            if (exactMatch != null)
            {
                return exactMatch;
            }

            // BACKWARD COMPATIBILITY: If no serial provided in import, 
            // fall back to Primary run with matching RunNumber
            if (string.IsNullOrEmpty(normalizedSerial))
            {
                return well.Runs.FirstOrDefault(r =>
                    r.State != MxSState.Deleted &&
                    string.Compare(r.RunNumber, runNumber, StringComparison.OrdinalIgnoreCase) == 0 &&
                    r.PrimaryOrSecondary == MxSPrimaryOrSecondary.Primary);
            }

            return null;
        }

        private void ImportSelectedSurveys(bool isExcelImport, bool autoProcessed, List<RawSurvey> selctedSurveys, Well well, ref string message)
        {
            var invalidSurveys = selctedSurveys.Where(s => s.Depth < 0).ToList();
            var surveysToImport = selctedSurveys.Where(s => s != null).ToList();

            if (selctedSurveys.Count != surveysToImport.Count)
            {
                message += invalidSurveys.Count > 0 ? string.Format("Error: Selected {0} surveys, skipping {1} invalid depth surveys and {2} short surveys.\n",
                   selctedSurveys.Count,
                   invalidSurveys.Count,
                   selctedSurveys.Count - surveysToImport.Count - invalidSurveys.Count)
                   : string.Format("Error: Selected {0} surveys and skipping {1} surveys.\n",
                     selctedSurveys.Count, selctedSurveys.Count - surveysToImport.Count);
            }

            var futureDatesSurveys = surveysToImport.Select(r => r).TakeWhile(IsFutureDateSurvey).ToList();

            if (futureDatesSurveys.Count > 0)
            {
                // update the code.
            }

            Import(isExcelImport, autoProcessed, surveysToImport, well, ref message);
        }

    }
}

