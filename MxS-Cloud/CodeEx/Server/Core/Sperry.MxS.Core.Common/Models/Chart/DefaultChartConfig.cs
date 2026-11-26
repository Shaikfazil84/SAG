using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Chart
{
    public class DefaultChartConfig
    {
        public string SeriesName { get; set; }
        
        public bool ExcludeFromAutoScale { get; set; }
        
        public double StrokeThickness { get; set; }
        
        public int SolutionServiceGroup { get; set; }
        
        public bool ShowLegend { get; set; }
        
        public string GroupName { get; set; }
        
        public int Category { get; set; }
        
        public string LightBackgroundColorBrush { get; set; }
        
        public string BlackBackgroundColorBrush { get; set; }
        
        public string PumpOnColorBrush { get; set; }
        
        public string PumpOffColorBrush { get; set; }
        
        public string DefaultLabel { get; set; }
        
        public int LineStyle { get; set; }
        
        public bool Smoothed { get; set; }
        
        public bool Hidden { get; set; }
        
        public int MarkerType { get; set; }
        
        public int SeriesType { get; set; }
        
        public double MarkerSize { get; set; }
    }
}
