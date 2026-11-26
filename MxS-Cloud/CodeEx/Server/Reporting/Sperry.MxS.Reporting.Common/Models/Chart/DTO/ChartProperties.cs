using Sperry.MxS.Reporting.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Sperry.MxS.Reporting.Common.Models.Chart.DTO
{
    [XmlRoot("ChartProperties")]
    public class ChartProperties
    {
        [XmlElement("ChartName")]
        public string ChartName { get; set; }

        [XmlElement("SelectedChartType")]
        public string SelectedChartType { get; set; }

        [XmlElement("GridDataName")]
        public string GridDataName { get; set; }

        [XmlElement("XAxisText")]
        public string XAxisText { get; set; }

        [XmlElement("ShowLegendOption")]
        public bool ShowLegendOption { get; set; }

        [XmlElement("YAxisTitle")]
        public string YAxisTitle { get; set; }

        [XmlElement("LegendVerticalAlignment")]
        public string LegendVerticalAlignment { get; set; }

        [XmlElement("LegendHorizontalAlignment")]
        public string LegendHorizontalAlignment { get; set; }

        [XmlElement("SeriesPropertiesList")]
        public SeriesPropertiesList SeriesList { get; set; }

        [XmlElement("YAxisIsInverted")]
        public bool YAxisIsInverted { get; set; }

        [XmlElement("XAxisIntervalNumber")]
        public int XAxisIntervalNumber { get; set; }

        [XmlElement("XAxisAngle")]
        public int XAxisAngle { get; set; }

        [XmlElement("XAxisExtent")]
        public int XAxisExtent { get; set; }

        [XmlElement("PieLabelPosition")]
        public string PieLabelPosition { get; set; }

        [XmlElement("PieLabelSize")]
        public int PieLabelSize { get; set; }

        [XmlElement("MarginRight")]
        public int MarginRight { get; set; }

        [XmlElement("MarginLeft")]
        public int MarginLeft { get; set; }

        [XmlElement("MarginTop")]
        public int MarginTop { get; set; }

        [XmlElement("MarginBottom")]
        public int MarginBottom { get; set; }

        [XmlElement("ChartBackgroundColor")]
        public ChartBackgroundColor ChartBackgroundColor { get; set; }

        [XmlElement("MinimumValue")]
        public double? XAxisMin { get; set; }

        [XmlElement("MaximumValue")]
        public double? XAxisMax { get; set; }

        [XmlElement("YaxisMin")]
        public double? YAxisMin { get; set; }

        [XmlElement("YaxisMax")]
        public double? YAxisMax { get; set; }
    }

    public class SeriesPropertiesList
    {
        [XmlElement("SeriesProperties")]
        public SeriesProperties[] Series { get; set; }
    }

    public class SeriesProperties
    {
        [XmlElement("Title")]
        public string Title { get; set; }

        [XmlElement("ValueMemberPath")]
        public string ValueMemberPath { get; set; }

        [XmlElement("LabelMemberPath")]
        public string LabelMemberPath { get; set; }

        [XmlElement("SeriesName")]
        public string SeriesName { get; set; }

        [XmlElement("SelectedSeriesType")]
        public MxSSeriesType SelectedSeriesType { get; set; }

        [XmlElement("SelectedSeriesColor")]
        public SelectedSeriesColor SelectedColor { get; set; }

        [XmlElement("IsDash")]
        public bool IsDash { get; set; }

        [XmlElement("DashType")]
        public int? DashType { get; set; }

        [XmlElement("SelectedLineWeight")]
        public float SelectedLineWeight { get; set; }
    }

    public class SelectedSeriesColor
    {
        [XmlElement("A")]
        public float A { get; set; }

        [XmlElement("R")]
        public float R { get; set; }

        [XmlElement("G")]
        public float G { get; set; }

        [XmlElement("B")]
        public float B { get; set; }

        [XmlElement("ScA")]
        public float ScA { get; set; }

        [XmlElement("ScR")]
        public float ScR { get; set; }

        [XmlElement("ScG")]
        public float ScG { get; set; }

        [XmlElement("ScB")]
        public float ScB { get; set; }
    }

    public class ChartBackgroundColor
    {
        [XmlElement("A")]
        public float A { get; set; }

        [XmlElement("R")]
        public float R { get; set; }

        [XmlElement("G")]
        public float G { get; set; }

        [XmlElement("B")]
        public float B { get; set; }

        [XmlElement("ScA")]
        public float ScA { get; set; }

        [XmlElement("ScR")]
        public float ScR { get; set; }

        [XmlElement("ScG")]
        public float ScG { get; set; }

        [XmlElement("ScB")]
        public float ScB { get; set; }
    }
}
