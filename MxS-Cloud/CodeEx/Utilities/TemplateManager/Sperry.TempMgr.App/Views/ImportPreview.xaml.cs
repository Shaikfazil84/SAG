using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Hal.Core.Presentation.Infrastructure.Grid;
using MaxSurvey.Client.Common.Interfaces;
using MaxSurvey.Client.Infrastructure.Command;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.Template;
using Microsoft.Practices.Prism.Events;
using Microsoft.Practices.ServiceLocation;
using Sperry.TempMgr.App;
namespace Sperry.TempMgr.App.Views
{

    /// Interaction logic for ImportPreview.xaml  
    public partial class ImportPreview
    {
        readonly DataTemplate _dataTemplateForCellValue;
        private readonly IEventAggregator _eventAggregator;
        private readonly IPreviewHelperService _previewHelperService;
        private readonly IBusyIndicatorService _busyIndicatorService;

        public ImportPreview()
        {
            InitializeComponent();
            _eventAggregator = ServiceLocator.Current.GetInstance<IEventAggregator>();
            _previewHelperService = ServiceLocator.Current.GetInstance<IPreviewHelperService>();
            _busyIndicatorService = ServiceLocator.Current.GetInstance<IBusyIndicatorService>();
            _dataTemplateForCellValue = (DataTemplate)FindResource("CellValueTemplate");

            Console.WriteLine("ImportPreview instance created:");

            Unloaded += ImportPreview_Unloaded;
            Loaded += ImportPreview_Loaded;
        }

        private void ImportPreview_Unloaded(object sender, RoutedEventArgs e)
        {
            Loaded -= ImportPreview_Loaded;
            Unloaded -= ImportPreview_Unloaded;
        }

        private void ImportPreview_Loaded(object sender, RoutedEventArgs e)
        {

            FormatSurveyData();
        }

        private Dictionary<string, int> OrderPreview = new Dictionary<string, int>
        {
            {"Enabled", 1}, //NA
            {"Depth", 3},
            {"Run", 2},
            {"Gx Raw", 5},
            {"Gy Raw", 6},
            {"Gz Raw", 7},
            {"Bx Raw", 8},
            {"By Raw", 9},
            {"Bz Raw", 10},
            {"Azimuth Type", 18}, //NA
            {"Pump Status", 17},
            {"Sag Inc", 13},
            {"MWD Inc", 12},
            {"MWD SC", 14},
            {"MWD LC", 16},
            {"Date&Time", 4},
            {"Date", 20}, //NA
            {"Time", 21}, //NA
            {"Serial Number", 19},
            {"Survey Time Offset", 22}, //NA
            {"Temperature", 23}, //NA
        };

        public AutoCommand<object> MultipleSelectionChangedCommand
        {
            get { return (AutoCommand<object>)GetValue(MultipleSelectionChangedCommandProperty); }
            set { SetValue(MultipleSelectionChangedCommandProperty, value); }
        }

        // Using a DependencyProperty as the backing store for MultipleSelectionChangedCommand.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MultipleSelectionChangedCommandProperty =
            DependencyProperty.Register("MultipleSelectionChangedCommand", typeof(AutoCommand<object>),
                typeof(ImportPreview));


        public Well CurrentWell
        {
            get { return (Well)GetValue(CurrentWellProperty); }
            set { SetValue(CurrentWellProperty, value); }
        }

        // Using a DependencyProperty as the backing store for CurrentWell.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CurrentWellProperty =
            DependencyProperty.Register("CurrentWell", typeof(Well), typeof(ImportPreview));

        public ImportTemplateConfiguration CurrentTemplate
        {
            get { return (ImportTemplateConfiguration)GetValue(CurrentTemplateProperty); }
            set { SetValue(CurrentTemplateProperty, value); }
        }

        // Using a DependencyProperty as the backing store for CurrentTemplate.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty CurrentTemplateProperty =
            DependencyProperty.Register("CurrentTemplate", typeof(ImportTemplateConfiguration), typeof(ImportPreview));

        public static readonly DependencyProperty PreviewSurveyDataProperty =
            DependencyProperty.Register("PreviewSurveyData", typeof(DataTable), typeof(ImportPreview),
                new PropertyMetadata(PreviewSurveyDataChanged));

        private static void PreviewSurveyDataChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is ImportPreview)
            {
                ImportPreview importPreviewObj = (ImportPreview)sender;
                importPreviewObj.FormatSurveyData();
            }
        }

        public bool IsSelectAll
        {
            get { return (bool)GetValue(IsSelectAllProperty); }
            set { SetValue(IsSelectAllProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsSelectAll.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsSelectAllProperty =
            DependencyProperty.Register("IsSelectAll", typeof(bool), typeof(ImportPreview));

        public DataTable PreviewSurveyData
        {
            get { return (DataTable)GetValue(PreviewSurveyDataProperty); }
            set { SetValue(PreviewSurveyDataProperty, value); }
        }

        private static readonly DependencyProperty FormattedPreviewSurveyDataProperty =
            DependencyProperty.Register("FormattedPreviewSurveyData", typeof(DataTable), typeof(ImportPreview));


        public DataTable FormattedPreviewSurveyData
        {
            get { return (DataTable)GetValue(FormattedPreviewSurveyDataProperty); }
            set { SetValue(FormattedPreviewSurveyDataProperty, value); }
        }

        public static readonly DependencyProperty TotalCorrectionProperty =
            DependencyProperty.Register("TotalCorrection", typeof(Double), typeof(ImportPreview));

        public Double TotalCorrection
        {
            get { return (Double)GetValue(TotalCorrectionProperty); }
            set { SetValue(TotalCorrectionProperty, value); }
        }

        public bool IsValidationOk
        {
            get { return (bool)GetValue(IsValidationOkProperty); }
            set { SetValue(IsValidationOkProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsValidationFailed.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsValidationOkProperty = DependencyProperty.Register(
            "IsValidationOk", typeof(bool), typeof(ImportPreview), new PropertyMetadata(true));

        /// <summary>
        ///Ghanshyam: This is way best way we could find to achive this.if someone has better way please refactor this.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ExcelGrid_AutoGeneratingColumn(object sender,
            Microsoft.Windows.Controls.DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == TemplateConstant.RowSelectionColumn)
            {
                e.Column.Visibility = Visibility.Collapsed;
            }
            else
            {
                Microsoft.Windows.Controls.DataGridTemplateColumn templateColumn =
                    new Microsoft.Windows.Controls.DataGridTemplateColumn();
                templateColumn.Header = GetColumnHeader(e.Column.Header);
                templateColumn.HeaderTemplate = e.Column.HeaderTemplate;
                templateColumn.HeaderStringFormat = e.Column.HeaderStringFormat;
                templateColumn.SortMemberPath = e.PropertyName;
                templateColumn.CellTemplate = _dataTemplateForCellValue;
                e.Column = templateColumn;
            }
        }

        private void FormatSurveyData()
        {
            try
            {
                bool isValidationOk = true;
                //_busyIndicatorService.Show(TemplateConstant.Loading);
                FormattedPreviewSurveyData = _previewHelperService.FormatDataTableForPreview(PreviewSurveyData,
                    CurrentTemplate, CurrentWell, ref isValidationOk);
                FormattedPreviewSurveyData = PreviewOrderColumnsTable(FormattedPreviewSurveyData);
                if (FormattedPreviewSurveyData.Rows.Count == 0)
                    isValidationOk = false;
                IsValidationOk = isValidationOk;
            }
            catch
            {
                // ignored
            }
            finally
            {
                _busyIndicatorService.Close();
            }
        }

        private DataTable PreviewOrderColumnsTable(DataTable previewSurveyDataTable)
        {
            DataTable ordertable = previewSurveyDataTable.Copy();
            int columnindex = -1;
            List<string> columns = ordertable.Columns.Cast<DataColumn>().Select(x => x.ColumnName).ToList();
            Dictionary<string, int> previewCollection =
                OrderPreview.Where(order => columns.Contains(order.Key))
                    .ToDictionary(column => column.Key, p => p.Value);
            previewCollection = previewCollection.OrderBy(column => column.Value)
                .ToDictionary(column => column.Key, p => p.Value);
            int orderCount = 0;
            for (int i = 0; i < previewCollection.Count; i++)
            {
                string key = previewCollection.ElementAt(i).Key;
                previewCollection[key] = orderCount++;
            }
            foreach (string columName in previewCollection.Keys)
            {
                if (previewCollection.ContainsKey(columName))
                {
                    previewCollection.TryGetValue(columName, out columnindex);
                    if (columnindex != -1 && columnindex < ordertable.Columns.Count)
                    {
                        ordertable.Columns[columName].SetOrdinal(columnindex);
                        columnindex = -1;
                    }
                    else if (columnindex != -1)
                    {
                        ordertable.Columns[columName].SetOrdinal(ordertable.Columns.Count - 1);
                    }
                }
            }
            if (ordertable.Columns != null && ordertable.Columns.Count > 0)
            {
                string lastcolumn = ordertable.Columns[ordertable.Columns.Count - 1].ColumnName;
                ordertable.Columns[lastcolumn].SetOrdinal(0);
            }
            return ordertable;
        }

        private object GetColumnHeader(object header)
        {
            string headerText = header.ToString();
            if (!string.IsNullOrEmpty(headerText) &&
                _previewHelperService.ColumnHeaderDictionary.Keys.Contains(headerText) &&
                !_previewHelperService.ColumnHeaderDictionary[headerText].Equals("unitless"))
            {
                header += " (" + _previewHelperService.ColumnHeaderDictionary[headerText] + ")";
            }
            return header;
        }

        private void ExcelGrid_Loaded(object sender, RoutedEventArgs e)
        {
            if (IsSelectAll)
            {
                ExcelGrid.SelectAll();
            }
        }


        private void ExcelGrid_OnScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            try
            {
                if (e.VerticalChange != 0)
                {
                    var dataGrid = (HalWPFGrid)sender;
                    dataGrid.Items.Refresh();
                }
            }
            catch
            {
                // ignored
            }
        }
    }

}
