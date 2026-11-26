using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Chart
{
    public enum MarkerType
    {
        None = 0,
        Circle = 1,
        Square = 2,
        Diamond = 3,
        Triangle = 4,
        Cross = 5,
        Plus = 6,
        Star = 7,
        Custom = 8
    }

    public enum LineType
    {
        Solid = 0,
        Dash = 1,
        Dot = 2,
        DashDot = 3,
        DashDashDot = 4,
        DashDotDot = 5,
        DashDashDotDot = 6,
        LongDash = 7,
        LongDashDot = 8,
        LongDashDotDot = 9,
        None = 10,
        Automatic = 11
    }

    public class Series
    {
        public Series()
        {
            
        }
        public Series(DefaultChartConfig config)
        {
            name = config.DefaultLabel;
            symbol = (MarkerType)config.MarkerType;
            symbolSize = config.MarkerSize;
            smooth = config.Smoothed;
            showLegend = config.ShowLegend;
            itemStyle = new ItemStyle(config);
            lineStyle = new LineStyle(config);
        }
        public string name { get; set; } = string.Empty;

        public List<double> data { get; set; } = new List<double>();

        public string type { get; set; } = "line";

        public MarkerType symbol { get; set; } = MarkerType.None;

        public double symbolSize { get; set; } = 0.0;

        public bool smooth { get; set; } = false;

        public bool showLegend { get; set; } = false;

        public ItemStyle itemStyle  { get; set;}

        public LineStyle lineStyle { get; set;}
    }

    public class ItemStyle
    {
        public ItemStyle(DefaultChartConfig config)
        {
            borderColor = config.BlackBackgroundColorBrush;
            color = config.BlackBackgroundColorBrush;
        }

        public double borderWidth { get; set; } = 0.0;

        public string borderColor { get; set; } = string.Empty;

        public string color { get; set; } = string.Empty;

    }

    public class LineStyle 
    {
        public LineStyle(DefaultChartConfig config)
        {
            color = config.BlackBackgroundColorBrush;
            width = config.StrokeThickness * 10;
            type = (LineType)config.LineStyle;
        }

        public string color { get; set; } = string.Empty;

        public double width { get; set; } = 0.0;

        public LineType type { get; set; } = LineType.Solid;
    }

}
