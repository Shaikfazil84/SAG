using MaxSurvey.Agent.Common;
using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Helpers;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Common.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Infrastructure.Helpers
{
    public class SurveyDataSchemaProvider : ISurveyDataSchemaProvider
    {
        List<SurveyDataSchema> _surveyRecordsToMonitor = new List<SurveyDataSchema>();

        public SurveyDataSchemaProvider()
        {
            InitSurveyRecordsToMonitor();
        }

        public List<string> GetSurveyKeysToMonitor()
        {
            return _surveyRecordsToMonitor.Select(s => s.Key).ToList();
        }

        public SurveyDataSchema GetSurveyDataSchema(string key)
        {
            return _surveyRecordsToMonitor.FirstOrDefault(s => s.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
        }
        private void InitSurveyRecordsToMonitor()
        {
            _surveyRecordsToMonitor = EmbeddedResourceHelper.ReadResource<List<SurveyDataSchema>>(MxSConstants.RecordsFileName);
        }
    }
}
