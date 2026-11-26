using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Chart
{
    public class MxSChart
    {
        public string Title { get; set; } = string.Empty;

        public Series XAxisSeries { get; set; } = new Series();

        public List<Series> YAxisSeries { get; set; } = new List<Series>();
    }
}
