using MaxSurvey.Agent.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Interfaces
{
    public interface ISurveyDataSchemaProvider
    {
        List<string> GetSurveyKeysToMonitor();
        SurveyDataSchema GetSurveyDataSchema(string key);
    }
}
