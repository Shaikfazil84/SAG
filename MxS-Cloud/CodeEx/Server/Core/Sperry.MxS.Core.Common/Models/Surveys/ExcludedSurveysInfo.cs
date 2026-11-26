using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Surveys
{

    public class ExcludedSurveysInfo
    {
        public List<double> Depths { get; set; } = new List<double>();

        public List<DateTime> Times { get; set; } = new List<DateTime>();
    }
}
