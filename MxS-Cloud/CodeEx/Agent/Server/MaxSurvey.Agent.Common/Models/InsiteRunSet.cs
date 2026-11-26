using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    public class InsiteRunSet
    {
        public string RunNumber { get; set; }
        public List<InsiteSurveySet> SurveySet { get; set; }
    }
}
