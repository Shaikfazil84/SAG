using System;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Serialization;
using Hal.Core.XML;
using Infragistics.Controls.Charts;
using Binding = System.Windows.Data.Binding;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Reporting.Common.Enums;
using Sperry.MxS.Reporting.Control.Lib.Chart;

namespace Sperry.MxS.Reporting.Control.Forms
{
    /// <summary>
    /// Interaction logic for AddInUtilChartConfig.xaml
    /// </summary>
    public partial class AddInUtilChartConfig : Window
    {
        #region "Private Variables"
        private System.Data.DataSet mainDataSet;
        private AddInUtilChartConfigViewModel viewModel;
        #endregion

        #region "Properties"

        public AddInUtilChartConfigViewModel ViewModel
        {
            get { return viewModel; }
            set { viewModel = value; }
        }

        public string XmlDefinition
        {
            get
            {
                string xmlDefinition;

                using (StringWriter writer = new StringWriter())
                {

                    XmlSerializer serializer = new XmlSerializer(viewModel.ChartProps.GetType());
                    serializer.Serialize(writer, viewModel.ChartProps);
                    xmlDefinition = writer.ToString();

                }
                return xmlDefinition;
            }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    viewModel.ChartProps = XMLHelper.DeserializeClass<ChartProperties>(value);
                }
            }
        }

        public Grid ChartFormGrid
        {
            get { return GridMain; }
        }


        public XamDataChart ChartFormChart
        {
            get { return ChartMain; }
        }

        #endregion

        private readonly ILogger _loger;
        //private readonly ILoggerFactory _logerFactory;

        #region "Constructors"

        public AddInUtilChartConfig(System.Data.DataSet mainDataSet, string xmlDefinition)
        {
            InitializeComponent();
            viewModel = new AddInUtilChartConfigViewModel(mainDataSet, ChartMain, ChartPie, TreeMain);

            this.mainDataSet = mainDataSet;

            XmlDefinition = xmlDefinition;

            DataContext = viewModel;

            ChartMain.SetBinding(DataContextProperty, new Binding("GridData"));
            //ChartPie.SetBinding(DataContextProperty, new Binding("GridData"));

            ChartPie.SetBinding(XamPieChart.ItemsSourceProperty, new Binding("GridData"));

            if (!string.IsNullOrEmpty(xmlDefinition))
            {
                if (!string.IsNullOrEmpty(viewModel.ChartProps.GridDataName) && (viewModel.ChartProps.SelectedChartType == MxSChartType.Pie || (viewModel.ChartProps.SelectedChartType == MxSChartType.Data && !string.IsNullOrEmpty(viewModel.ChartProps.XAxisText))))
                {
                    viewModel.SelectedChartType = viewModel.ChartProps.SelectedChartType;

                    viewModel.SelectedTable = viewModel.Tables.Tables[viewModel.ChartProps.GridDataName];
                    if (viewModel.GridData?.Table?.Columns?.Contains(viewModel.ChartProps.XAxisText) == true)
                    {
                        viewModel.XAxisLabel = viewModel.GridData.Table.Columns[viewModel.ChartProps.XAxisText];
                    }

                    XmlDefinition = xmlDefinition;
                    //for (int index = viewModel.ChartProps.SeriesPropertiesList.Count-1; index >= 0; --index)
                    //{
                    //    viewModel.ChartProps.SeriesPropertiesList[index].DataChart = ChartMain;
                    //    viewModel.ChartProps.SeriesPropertiesList[index].PieChart = ChartPie;
                    //    viewModel.ChartProps.SeriesPropertiesList[index].Add();
                    //}

                    foreach (var series in viewModel.ChartProps.SeriesPropertiesList)
                    {
                        series.DataChart = ChartMain;
                        series.PieChart = ChartPie;
                        series.Add();
                    }

                    if (viewModel.ChartProps.SeriesPropertiesList.Count > 0)
                    {
                        viewModel.SelectedSeriesProperties = viewModel.ChartProps.SeriesPropertiesList[0];
                    }
                    viewModel.UpdateSeriesTree();
                }

            }
            viewModel.ConfigureChartEvents();
            viewModel.SetMargins();

            //viewModel.ChartProps.PropertyChanged += ChartProps_PropertyChanged;

            if (viewModel.SelectedSeriesProperties != null)
            {
                // viewModel.SelectedSeriesProperties.PropertyChanged += SelectedSeriesProperties_PropertyChanged;
            }

            if (viewModel.ChartProps.PieLabelTemplateName != null)
            {
                RibbonPieLabelTemplateList.ItemsSource = viewModel.PieLabelTemplateList;
                for (int index = 0; index < viewModel.PieLabelTemplateList.Count; index++)
                {
                    if (viewModel.PieLabelTemplateList[index].Key == viewModel.ChartProps.PieLabelTemplateName.Key)
                    {
                        RibbonPieLabelTemplateList.SelectedIndex = index;
                        break;
                    }
                }
            }
            CmbTables.SelectedItemChanged += CmbTables_SelectedItemChanged;
            viewModel.SetYAxis();
        }


        void CmbTables_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            RibbonPieSeries.SelectedIndex = -1;

            DataColumnCollection columns = viewModel.GridData.Table.Columns;

            // Check DataGridMain values before binding to avoid execption.
            if (DataGridMain != null && DataGridMain.Columns.Count != 0)
            {
                for (int index = 0; index < columns.Count; index++)
                {
                    ((DataGridTextColumn)DataGridMain.Columns[index]).Binding =
                        (new Binding(string.Format("[{0}]", columns[index].ColumnName)));
                }
            }
        }


        #endregion

        // ************************************ DESTRUCTORS **************************************
        #region "Destructors"
        #endregion

        // *********************************** PUBLIC METHODS ************************************
        #region "Public Methods"

        /// <summary>
        /// 
        /// </summary>
        public void Dispose()
        {
            //  throw new NotImplementedException();
        }

        #endregion

        // *********************************** PRIVATE METHODS ***********************************
        #region "Private Methods"
        private void TreeMain_OnSelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            string header;

            if (((HeaderedItemsControl)e.NewValue).Header != null)
            {
                header = ((HeaderedItemsControl)e.NewValue).Header.ToString();
                bool isChild = false;

                if (!(new[] { "Data Source", "Series" }.Contains(header)))
                {
                    header = ((HeaderedItemsControl)((HeaderedItemsControl)e.NewValue).Parent).Header.ToString();
                    isChild = true;
                }

                viewModel.SelectedTreeNode = header;

                if (isChild && header == "Series")
                {
                    viewModel.SelectedSeriesProperties = viewModel.ChartProps.SeriesPropertiesList.FirstOrDefault(x => x.Title == ((HeaderedItemsControl)e.NewValue).Header.ToString());
                }
            }
        }

        private void cmdAddSeries_OnClick(object sender, RoutedEventArgs e)
        {
            viewModel.AddDefaultSeries();
        }

        private void SeriesTitle_OnTextChanged(object sender, RoutedPropertyChangedEventArgs<string> e)
        {
            viewModel.UpdateSeriesTree();
        }

        private void cmdRemoveSeries_OnClick(object sender, RoutedEventArgs e)
        {
            viewModel.ChartProps.SeriesPropertiesList.Remove(viewModel.SelectedSeriesProperties);

            if (viewModel.ChartProps.SeriesPropertiesList.Count > 0)
            {
                viewModel.SelectedSeriesProperties = viewModel.ChartProps.SeriesPropertiesList[0];
            }
            else
            {
                viewModel.SelectedSeriesProperties = null;
            }
        }

        //private void ChartProps_PropertyChanged(object sender, PropertyChangedEventArgs e)
        //{
        //    switch (e.PropertyName)
        //    {
        //        case "PieLabelTemplateName":
        //            if (viewModel.ChartProps.PieLabelTemplateName != null)
        //            {
        //                ChartPie.LabelTemplate = this.Resources[viewModel.ChartProps.PieLabelTemplateName.Key] as DataTemplate;
        //            }
        //            break;
        //        case "ChartBackgroundColor":
        //            if (viewModel.ChartProps.ChartBackgroundColor != null)
        //            {
        //                ChartMain.PlotAreaBackground = new System.Windows.Media.SolidColorBrush(viewModel.ChartProps.ChartBackgroundColor);
        //            }
        //            break;
        //    }

        //}

        //private void SelectedSeriesProperties_PropertyChanged(object sender, PropertyChangedEventArgs e)
        //{
        //    switch (e.PropertyName)
        //    {
        //        case "LabelMemberPath":
        //            if (string.IsNullOrEmpty(viewModel.SelectedSeriesProperties.LabelMemberPath))
        //            {
        //                RibbonPieSeries.SelectedIndex = -1;
        //            }
        //            break;
        //    }

        //}

        #endregion

        // ********************************** PROTECTED METHODS **********************************
        #region "Protected Methods"
        #endregion

        // ********************************** INTERNAL METHODS ***********************************
        #region "Internal Methods"
        #endregion

        // ********************************** INTERNAL CLASSES ***********************************
        #region "Internal Classes"
        #endregion
    }
}
