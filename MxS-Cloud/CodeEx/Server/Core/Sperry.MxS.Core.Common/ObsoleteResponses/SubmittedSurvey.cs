using Sperry.MxS.Core.Common.Models.Surveys;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.ObsoleteResponses
{
    public class SubmittedSurvey
    {
        public Guid TransactionId { get; set; }
        
        public RawSurvey Survey { get; set; }
    }
}
