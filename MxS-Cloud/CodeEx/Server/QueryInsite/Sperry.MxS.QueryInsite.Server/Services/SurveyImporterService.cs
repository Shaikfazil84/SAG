using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.Surveys;
using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.QueryInsite.Server.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Sperry.MxS.QueryInsite.Server.Services
{
    /// <summary>
    /// EXACT WPF Pattern from SurveyImporterViewModel
    /// Complete implementation matching client-side behavior
    /// </summary>
    public class SurveyImporterService : SurveyImporterServiceBase
    {
        private readonly InsiteRunImporter _runInfoImporter;
        private readonly IInsiteUtil _insiteUtil;
        private const string SagDescriptionName = "Sag Corrected";
        private const string SagDescriptionNameAdv = "Sag Corrected Adv";
        private List<RawSurvey> insiteSurveysLocal;

        #region Properties - EXACT WPF Pattern

        protected Run _runSavedTo;
        public Run RunSavedTo
        {
            get { return _runSavedTo; }
            set { _runSavedTo = value; }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get { return _errorMessage; }
            set { _errorMessage = value; }
        }

        private string _timeZoneInfoMessage;
        public string TimeZoneInfoMessage
        {
            get { return _timeZoneInfoMessage; }
            set { _timeZoneInfoMessage = value; }
        }

        private bool _isShowTimeZoneInfoMessage;
        public bool IsShowTimeZoneInfoMessage
        {
            get { return _isShowTimeZoneInfoMessage; }
            set { _isShowTimeZoneInfoMessage = value; }
        }

        private string _insiteServer;
        public string InsiteServer
        {
            get { return _insiteServer; }
            set
            {
                if (_insiteServer != value)
                {
                    _insiteServer = value;
                    LoadWells();
                    InsiteServerCache.AddNewServer(_insiteServer);
                }
            }
        }

        public IList<string> InsiteSvrList
        {
            get { return InsiteServerCache.LoadHistoryServers(); }
        }

        private string _selectedWell;
        public string SelectedWell
        {
            get { return _selectedWell; }
            set
            {
                if (_selectedWell != value)
                {
                    _selectedWell = value;
                }
                GetAllDescriptions(value);
                ClearCurrentSurveys();
            }
        }

        private IEnumerable<string> _wellList;
        public IEnumerable<string> WellList
        {
            get { return _wellList; }
            set
            {
                if (_wellList != value)
                {
                    _wellList = value;
                    if (_wellList != null && _wellList.Any())
                        _wellList = _wellList.OrderBy(name => name).ToList();
                }
            }
        }

        private InsiteHierarchy _selectedDescription;
        public InsiteHierarchy SelectedDescription
        {
            get { return _selectedDescription; }
            set
            {
                if (_selectedDescription != value)
                {
                    _selectedDescription = value;
                    GetSurveys(value);
                }
            }
        }

        private List<InsiteHierarchy> _insiteDescriptionsOfWell = new List<InsiteHierarchy>();
        public List<InsiteHierarchy> InsiteDescriptionsOfWell
        {
            get { return _insiteDescriptionsOfWell; }
            set { _insiteDescriptionsOfWell = value; }
        }

        #endregion

        public SurveyImporterService(InsiteRunImporter runInfoImporter, IInsiteUtil insiteUtil)
        {
            _runInfoImporter = runInfoImporter;
            _insiteUtil = insiteUtil;
        }

        #region Methods - EXACT WPF Pattern

        /// <summary>
        /// EXACT WPF Pattern - BrowseToGetData
        /// </summary>
        protected void BrowseToGetData()
        {
            IsLoadingData = true;
            var svr = _insiteUtil.BrowseInsiteServer();
            if (string.IsNullOrWhiteSpace(svr))
            {
                IsLoadingData = false;
                return;
            }
            InsiteServer = svr;
            IsLoadingData = false;
        }

        /// <summary>
        /// EXACT WPF Pattern - LoadWells
        /// </summary>
        private void LoadWells()
        {
            InitializeInsiteDescriptionsOfWell();
            WellList = _insiteUtil.GetWellListAsync(_insiteServer);
            if (WellList != null && WellList.Any())
            {
                WellSavedto.ImportADIServer = InsiteServer;
                var matchedWell = WellList.FirstOrDefault(wellName => wellName == WellSavedto.InsiteWellId);
                if (string.IsNullOrEmpty(matchedWell))
                {
                    var currentWell = _insiteUtil.GetCurrentWellName(_insiteServer);
                    SelectedWell = string.IsNullOrEmpty(currentWell) ? WellList.First() : currentWell;
                }
                else
                {
                    SelectedWell = matchedWell;
                }
            }
        }

        /// <summary>
        /// EXACT WPF Pattern - InitializeInsiteDescriptionsOfWell
        /// </summary>
        private void InitializeInsiteDescriptionsOfWell()
        {
            InsiteDescriptionsOfWell = new List<InsiteHierarchy>();
        }

        /// <summary>
        /// EXACT WPF Pattern - GetAllDescriptions
        /// </summary>
        private void GetAllDescriptions(string well)
        {
            if (well == null)
                return;
            IsLoadingData = true;
            var res = _insiteUtil.GetInsiteSurveyDescriptionOfWellAsync(_insiteServer, well);
            if (res != null)
            {
                InsiteDescriptionsOfWell =
                    res.Select(
                        o =>
                            new InsiteHierarchy
                            {
                                Well = well,
                                Run = o.Run,
                                Record = o.Record,
                                Description = o.Description
                            }).ToList();
            }
            IsLoadingData = false;
        }

        /// <summary>
        /// EXACT WPF Pattern - GetSurveys
        /// THIS IS THE KEY METHOD that populates Run Number and Run ID!
        /// </summary>
        private void GetSurveys(InsiteHierarchy description)
        {
            //Make import button disabled by default
            IsImportEnabled = false;
            if (description == null)
                return;
            IsLoadingData = true;

            // STEP 1: Get surveys from INSITE
            var insiteSurveys = _insiteUtil.GetSurveysOfDescriptionAsync(_insiteServer, SelectedWell, description.Run,
                 description.Record, description.Description);
           // List<RawSurvey> serverSurveys = WellSavedto.AllRawSurveys.Where(r => r.Run != null && r.Run.RunNumber.Equals(description.Run)).ToList();

            insiteSurveysLocal?.Clear();
            if (insiteSurveys != null && insiteSurveys.Count > 0)
            {
                insiteSurveysLocal = insiteSurveys;
                if (WellSavedto != null)
                {
                    // STEP 2: Get Run information from INSITE - THIS IS CRITICAL!
                    RunSavedTo = _runInfoImporter.GetRun(_insiteServer, SelectedWell, description.Run, MxSToolTypeOptions.DM, false);
                    RunSavedTo.Well = WellSavedto;
                }
            }

            if (insiteSurveysLocal != null && insiteSurveysLocal.Count > 0)
            {
                List<RawSurvey> serverSurveys = WellSavedto.AllRawSurveys.Where(r => r.Run != null && r.Run.RunNumber.Equals(description.Run)).ToList();
                
                // STEP 3: Assign Run to RawSurveys - THIS POPULATES RUN NUMBER AND RUN ID!
                AssignRunToRawSurveys(insiteSurveysLocal, RunSavedTo);
                
                // STEP 4: Get SAG inclination
                var sagSurveys = GetSagIncliation(description);
                SetSagInclictionValueToRawSurveys(sagSurveys, insiteSurveysLocal);
                
                // STEP 5: Compare surveys
                Surveys = CompareSurveys(insiteSurveysLocal, serverSurveys);
                
                // Fix for Bug 430512:All surveys are not selected automatically when importing
                GetAllDescriptions(_selectedWell);
                IsImportEnabled = true; //Enable import button only if data is available 
            }

            IsLoadingData = false;
        }

        /// <summary>
        /// EXACT WPF Pattern - AssignRunToRawSurveys
        /// THIS IS WHERE RUN NUMBER AND RUN ID GET POPULATED!
        /// </summary>
        private void AssignRunToRawSurveys(List<RawSurvey> insiteSurveys, Run run)
        {
            foreach (RawSurvey rawSurvey in insiteSurveys)
            {
                run.AddRawSurvey(rawSurvey);
            }
            //This is to remove all the duplicate imported surveys 
            insiteSurveys.RemoveAll(s => s.Run == null);
        }

        /// <summary>
        /// EXACT WPF Pattern - GetSagIncliation
        /// </summary>
        private List<RawSurvey> GetSagIncliation(InsiteHierarchy description)
        {
            var sagHiberarchy = InsiteDescriptionsOfWell.FirstOrDefault(hiberarchy => hiberarchy.Run == description.Run
                                                                                      &&
                                                                                      hiberarchy.Record ==
                                                                                      description.Record &&
                                                                                      hiberarchy.Description ==
                                                                                      SagDescriptionName);
            if (sagHiberarchy != null)
                return _insiteUtil.GetSurveysOfDescriptionAsync(_insiteServer, SelectedWell, sagHiberarchy.Run,
                    sagHiberarchy.Record, sagHiberarchy.Description);

            var sagAdvHiberarchy =
                InsiteDescriptionsOfWell.FirstOrDefault(hiberarchy => hiberarchy.Run == description.Run
                                                                      && hiberarchy.Record == description.Record &&
                                                                      hiberarchy.Description == SagDescriptionNameAdv);
            if (sagAdvHiberarchy != null)
                return _insiteUtil.GetSurveysOfDescriptionAsync(_insiteServer, SelectedWell, sagAdvHiberarchy.Run,
                    sagAdvHiberarchy.Record, sagAdvHiberarchy.Description);

            return null;
        }

        /// <summary>
        /// EXACT WPF Pattern - SetSagInclictionValueToRawSurveys
        /// </summary>
        private void SetSagInclictionValueToRawSurveys(IList<RawSurvey> sagSurveys, IEnumerable<RawSurvey> rawsurveys)
        {
            if (sagSurveys == null || rawsurveys == null)
                return;
            foreach (var raw in rawsurveys)
            {
                var sag =
                    sagSurveys.FirstOrDefault(
                        survey =>
                            Math.Abs(survey.Depth - raw.Depth) < 0.001 && (survey.DateTime - raw.DateTime).Seconds < 10);
                if (raw != null && sag != null)
                    raw.SagInclination = sag.Inclination;
                else if (raw != null)
                    raw.SagInclination = new double?();
            }
        }

        /// <summary>
        /// EXACT WPF Pattern - GetRunSavedTo
        /// </summary>
        private Run GetRunSavedTo()
        {
            if (WellSavedto == null)
                return null;
            if (WellSavedto.Runs == null)
                return null;
            return SelectedDescription.Description.Contains("Secondary")
                ? WellSavedto.Runs.FirstOrDefault(
                    r =>
                        r.RunNumber == SelectedDescription.Run && r.PrimaryOrSecondary == MxSPrimaryOrSecondary.Secondary &&
                        r.State != MxSState.Deleted)
                : WellSavedto.Runs.FirstOrDefault(
                    r =>
                        r.RunNumber == SelectedDescription.Run && r.PrimaryOrSecondary == MxSPrimaryOrSecondary.Primary &&
                        r.State != MxSState.Deleted);
        }

        /// <summary>
        /// EXACT WPF Pattern - IsValidRawSurveyForImport
        /// </summary>
       

        #endregion

        #region Public API Methods

        /// <summary>
        /// Public API method to get surveys with Run Number and Run ID populated
        /// </summary>
        public List<RawSurvey> GetSurveysWithRunInfo(string insiteServer, string wellId, string runNumber, 
            string record = "Survey", string description = "Realtime")
        {
            // Set up the environment
            _insiteServer = insiteServer;
            SelectedWell = wellId;
            
            // Create the hierarchy
            var hierarchy = new InsiteHierarchy
            {
                Well = wellId,
                Run = runNumber,
                Record = record,
                Description = description
            };

            // Get the surveys using WPF pattern
            GetSurveys(hierarchy);

            // Return the surveys with Run Number and Run ID populated
            return insiteSurveysLocal;
        }

        #endregion
    }
}
