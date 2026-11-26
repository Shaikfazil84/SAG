using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Requests
{
    public class PotentialSurvey
    {
        public RawSurvey RawSurvey { get; set; }

        public bool IsNew { get; set; }

    }
}
