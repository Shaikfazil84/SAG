using Sperry.Survey.QC.Common.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class SurveyQCError
    {
        public SurveyErrorEnum SurveyErrorEnum { get; set; }

        public List<string> ErrorMessages { get; set; } =  new List<string>();
    }
}
