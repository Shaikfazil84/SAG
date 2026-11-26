using Sperry.Survey.QC.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Common.Models.ShortCollar
{
    public class TriacOutput
    {
        public TriacSolution[] Solution = new TriacSolution[3]
        {
            new TriacSolution(),
            new TriacSolution(),
            new TriacSolution()
        };

        public SurveyDisplayStatus DisplayStatus = SurveyDisplayStatus.TotallyUnknown;

        public TriacSolution Ambiguous1 = new TriacSolution();

        public TriacSolution Ambiguous2 = new TriacSolution();
    }
}
