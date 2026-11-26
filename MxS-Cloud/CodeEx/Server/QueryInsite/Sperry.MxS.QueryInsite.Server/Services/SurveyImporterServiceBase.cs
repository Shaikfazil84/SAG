using Sperry.MxS.CoordSys.Common.Models;
using Sperry.MxS.CoordSys.Common.Models.Surveys;
using Sperry.MxS.CoordSys.Common.Enums;
using Sperry.MxS.CoordSys.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Sperry.MxS.QueryInsite.Server.Services
{
    /// <summary>
    /// EXACT WPF Pattern from SurveyImporterViewModelBase
    /// Base class for survey import operations
    /// </summary>
    public class SurveyImporterServiceBase
    {
        protected List<Run> RunsCreateByImportViewModel = new List<Run>();
        
        private Well _wellSavedto;
        public Well WellSavedto
        {
            get { return _wellSavedto; }
            set { _wellSavedto = value; }
        }

        private bool _isLoadingData;
        public bool IsLoadingData
        {
            get { return _isLoadingData; }
            set { _isLoadingData = value; }
        }

        private bool _isShowNewOnly;
        public bool IsShowNewOnly
        {
            get { return _isShowNewOnly; }
            set { _isShowNewOnly = value; }
        }

        private List<PotentialSurvey> _surveys = new List<PotentialSurvey>();
        public List<PotentialSurvey> Surveys
        {
            get { return _isShowNewOnly == false ? _surveys : _surveys.Where(survey => survey.IsNew).ToList(); }
            set { _surveys = value; }
        }

        private List<PotentialSurvey> _selectedSurveys = new List<PotentialSurvey>();
        public List<PotentialSurvey> SelectedSurveys
        {
            get { return _selectedSurveys; }
            set { _selectedSurveys = value; }
        }

        private string _importLogs = string.Empty;
        public string ImportLogs
        {
            get { return _importLogs; }
            set { _importLogs = value; }
        }

        private bool _isImportEnabled;
        public bool IsImportEnabled
        {
            get { return _isImportEnabled; }
            set { _isImportEnabled = value; }
        }

        /// <summary>
        /// EXACT WPF Pattern - ClearCurrentSurveys
        /// </summary>
        protected void ClearCurrentSurveys()
        {
            if (Surveys != null && Surveys.Count > 0)
            {
                Surveys.Clear();
                Surveys = new List<PotentialSurvey>();
            }
        }

        /// <summary>
        /// EXACT WPF Pattern - CompareSurveys
        /// Compares imported surveys with database surveys to identify new ones
        /// </summary>
        protected List<PotentialSurvey> CompareSurveys(IEnumerable<RawSurvey> importedSurveys, List<RawSurvey> dbSurveys)
        {
            var potentialSurveys = new List<PotentialSurvey>();
            foreach (var survey in importedSurveys)
            {
                var potentialSurvey = new PotentialSurvey { RawSurvey = survey };
                if (dbSurveys == null || dbSurveys.Count == 0)
                {
                    potentialSurvey.IsNew = true;
                }
                else
                {
                    potentialSurvey.IsNew = !dbSurveys.Exists(o => o.Equals(survey));
                }

                potentialSurveys.Add(potentialSurvey);
            }
            return potentialSurveys;
        }

       

      
       
       
       
    }

   
    public class PotentialSurvey
    {
        public RawSurvey RawSurvey { get; set; }
        public bool IsNew { get; set; }
    }
}
