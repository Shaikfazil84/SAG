using MaxSurvey.Client.Common.Enum;
using MaxSurvey.Client.Common.Interfaces;
using MaxSurvey.Client.Common.Interfaces.Template;
using MaxSurvey.Client.Common.Models;
using MaxSurvey.Client.Infrastructure;
using MaxSurvey.Client.Infrastructure.Command;
using MaxSurvey.Client.Infrastructure.Extensions;
using MaxSurvey.Client.Infrastructure.Utilities;
using Sperry.TempMgr.App.ViewModels;
using Sperry.TempMgr.App.Services;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Infrastructure.Models;
using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Interfaces;
using MaxSurvey.Core.Common.Interfaces.Excel;
using MaxSurvey.Core.Common.Model.Template;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Models.Template;
using IFileDialogService = MaxSurvey.Core.Common.Interfaces.IFileDialogService;
using IUnitSystem = MaxSurvey.Core.Common.Interfaces.IUnitSystem;
using MaxSurvey.Client.Infrastructure.Constants;
using MaxSurvey.Core.Infrastructure.Utilities;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using AutoCommand = MaxSurvey.Core.Common.AutoCommand;
using Sperry.TempMgr.App.Interfaces.Services;
using System.ComponentModel.Composition.Primitives;
using Hal.Core.Presentation.Infrastructure.Import;
using Sperry.TempMgr.App.TemplateConstants;

namespace Sperry.TempMgr.App.Controller
{
    [Export, PartCreationPolicy(CreationPolicy.NonShared)]
    internal class ImportTemplateDetailsController : IExpImpTemplateDetailsManager
    {
        private readonly IExportImportTemplateLocalListManager _templateManager;
        private readonly IMessageService _messageService;
        private readonly IFileDialogService _fileDialogService;
        private readonly IBusyIndicatorService _busyIndicatorService;
        private readonly IImportTemplateDataFormatter _importTemplateDataFormatter;
        private IExcelApplicationReader _excelReader;
        private IPreviewHelperService _previewHelperService;
        private DataSet _excelDataSet;
        private ThemeType _localThemeType;
        public Guid WellId { get; set; }
        internal Window CurrentWindow { get; set; }
        internal ImportTemplateDetailsViewModel ViewModel { get; set; }
        internal ScaleAndOffsetViewModel ScaleandOffsetViewModel { get; set; }
        public bool IsNewTemplateMode { get; set; }

        [Import]
        public Lazy<IMxLogger> _logger { get; set; }

        private const string DefaultTitle = ImpExpConstants.DefaultTitle;

        [ImportingConstructor]
        public ImportTemplateDetailsController(ImportTemplateDetailsViewModel viewModel, 
                                               IExportImportTemplateLocalListManager templateManager,
                                               IFileDialogService fileDialogService,
                                               IExcelApplicationReader excelImporter,
                                               IBusyIndicatorService busyIndicatorService, 
                                               IThemeService themeService, 
                                               IMessageService messageService,
                                               IPreviewHelperService previewHelperService, 
                                               ScaleAndOffsetViewModel scaleAndOffsetViewModel,
                                               IImportTemplateDataFormatter importTemplateDataFormatter)
        {
             ViewModel = viewModel;
            _templateManager = templateManager;
            _fileDialogService = fileDialogService;
            _excelReader = excelImporter;
            _messageService = messageService;
            _importTemplateDataFormatter = importTemplateDataFormatter;
            _busyIndicatorService = busyIndicatorService;
            _previewHelperService = previewHelperService;
            _localThemeType = themeService.CurrentTheme;

            Console.WriteLine("ImportTemplateDetailsController()::constructor initiated");

            CurrentWindow = ViewModel.View as Window;
            ScaleandOffsetViewModel = scaleAndOffsetViewModel;
            InitCommands(viewModel);
            setUpTheme();
        }

        private void InitAutoCompleteEntries(Well well)
        {
            ViewModel.SearchPatternRecommendations.Clear();
            var patternRecommendations = _previewHelperService.GetSearchPatternRecommendations(well);
            foreach (AutoCompleteEntry entry in patternRecommendations.Keys)
            {
                ViewModel.SearchPatternRecommendations.Add(entry);
            }               
        }

        private void InitCommands(ImportTemplateDetailsViewModel viewModel)
        {
            ViewModel.BrowseCommand = new AutoCommand(BrowseImportFolder);
            ViewModel.BrowseFileCommand = new AutoCommand(BrowseImportFile);
            ViewModel.PopulateGrid = new AutoCommand(ReadExcel);
            ViewModel.PopulatePreviewData = new AutoCommand(DisplayPreviewData);
            ViewModel.SaveTemplateConfigurationCommand = new AutoCommand<object>(SaveTemplateConfiguration,CanExecuteSaveCommand);
            ViewModel.DefaultVariablesVisibilityCommand = new AutoCommand<object>(SetVisibilityOfVariables);
            ViewModel.UsableColumnCommand = new AutoCommand<object>(SetVisibilityOfVariables);
            ViewModel.SetStartRowDataFromGridCommand = new AutoCommand(SetStartRowData);
            viewModel.SetStartRowCommand = new AutoCommand(SetSelectedRow, CanSelectRow);
            viewModel.SearchPatternChangedCommand = new AutoCommand(SearchPatternChanged);
            ScaleandOffsetViewModel.OkCommand = new AutoCommand(ApplyExpression);
            ScaleandOffsetViewModel.CancelCommand = new AutoCommand(OnCancel);
            ScaleandOffsetViewModel.SelectScaleCommand = new AutoCommand<object>(SelectScale);
            ViewModel.PopulateScaleOffsetDialog = new AutoCommand<object>(PopulateScaleandOffsetDialog);
            ViewModel.ClearMappingCommand = new AutoCommand(ClearMappings);
            ViewModel.RefreshViewCommand = new AutoCommand(RefreshQuickView);
            ViewModel.RunOptionSelected = new AutoCommand<object>(OnRunOptionSelected);
            ViewModel.OnlineHelpCommand = new AutoCommand<object>(o => o.ShowOnlineHelp());
            ViewModel.IfsTemplateToggleCommand = new AutoCommand(ApplyIfsTemplateState);
        }

        // Pushes the current "IFS Template" checkbox state into the shared preview helper so that
        // both the preview and the save-time validation skip the G's/B's mandatory-mapping rule.
        private void ApplyIfsTemplateState()
        {
            var previewService = _previewHelperService as PreviewHelperService;
            if (previewService != null)
            {
                previewService.IsIfsTemplate = ViewModel.IsIfsTemplate;
            }
        }

        private void OnRunOptionSelected(object obj)
        {
            RunOption runOptionSelection = (RunOption)obj;
            if (runOptionSelection == RunOption.Static)
            {
                ViewModel.RunVisibility = true;
                ViewModel.SerialNumberVisibility = true;
                ViewModel.Item.RunNumber = string.Empty;
                ViewModel.Item.SerialNumber = string.Empty;
            }
            else
            {
                ViewModel.Item.RunNumber = string.Empty;
                ViewModel.Item.SerialNumber = string.Empty;
                ViewModel.RunVisibility = false;
                ViewModel.SerialNumberVisibility = false;
            }

        }

        private void SearchPatternChanged()
        {
            try
            {
                string inputFolder = ViewModel.Item?.InputFolder;
                string excelFileSearchPattern = ViewModel.Item?.ExcelFileNameSearchPattern;

                Console.WriteLine("SearchPatternChanged()::inputFolder length::" + inputFolder?.Length);
                Console.WriteLine("SearchPatternChanged()::excelFilePattern length::" + excelFileSearchPattern?.Length);

                string finalExcelName = _previewHelperService.GetFinalExcelNameFromSearchPattern(ViewModel.CurrentWell,
                                                              inputFolder, excelFileSearchPattern);

               Console.WriteLine("SearchPatternChanged()::final ExcelName::" + finalExcelName);

                string importFileName = ViewModel.Item.ImportFileName;

                if (!importFileName.Equals(finalExcelName, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("SearchPatternChanged()::comparing importFile with finalExcelNaem::");
                    ViewModel.Item.ImportFileName = finalExcelName;
                    UpdateSheetsFromExcelFile();
                }
            }
            catch (Exception ex)
            {
                _logger.Value.Error(ex.Message);
            }
        }

        private bool UpdateSheetsFromExcelFile()
        {
            Console.WriteLine("UpdateSheetsFromExcelFile()::verifying the update operation:");
            try
            {
                if (ViewModel.Sheets != null)
                {
                    ViewModel.Sheets.Clear();
                }                  
                if (!string.IsNullOrEmpty(ViewModel.Item.InputFolder) &&
                    !string.IsNullOrEmpty(ViewModel.Item.ImportFileName))
                {
                    _excelDataSet =
                        _excelReader.ReadAllSheetsFromExcel(Path.Combine(ViewModel.Item.InputFolder,
                            ViewModel.Item.ImportFileName));
                    ViewModel.Sheets = GetSheetDropDownList(_excelDataSet);
                    return true;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = "Unable to read the excel file.\n " + ex.Message;
                _logger.Value.Error(errorMsg);
                //_messageService.Show("Unable to read the excel file.\n " + ex.Message, DefaultTitle, MessageType.Error);
                CustomMessageBoxHelper.ShowError(errorMsg);
            }
            return false;
        }

        private void RefreshQuickView()
        {
            Console.WriteLine("ImportDetailsListController::RefreshQuickView()::entry point");
            if (ViewModel.IsPreviewSelected)
            {
                Console.WriteLine("ImportDetailsListController::RefreshQuickView()::" + ViewModel.IsPreviewSelected);
                DisplayPreviewData();
            }
        }

        private void ClearMappings()
        {
            ViewModel.Item.MappingConfigurations = GetMappingConfigurations();
            ViewModel.IsClearEnabled = false;
        }

        private bool CanSelectRow()
        {
            if (ViewModel.ExcelData != null && ViewModel.Item != null)
            {
                return true;
            }
            else
                return false;
        }

        private void OnCancel()
        {
            ScaleandOffsetViewModel.Close();
        }

        private void SelectScale(object obj)
        {
            ScaleAndOffsetType scaleSelection = (ScaleAndOffsetType)obj;
            ScaleandOffsetViewModel.SelectScale(scaleSelection);
        }

        private void ApplyExpression()
        {
            string expression = ScaleandOffsetViewModel.ComputeExpression();

            if (!IsExpressionValid(expression))
                return;

            if (expression == TemplateConstant.DefaultConversion)
            {
                for (int i = 0; i < ViewModel.Item.MappingConfigurations.Count; i++)
                {
                    //Sice value was not persistent ,for loop is used.
                    if (ViewModel.Item.MappingConfigurations[i].Variable.Key == ScaleandOffsetViewModel.ColumnHeader)
                    {
                        ViewModel.Item.MappingConfigurations[i].Conversion = expression;
                    }
                }
                ScaleandOffsetViewModel.Close();
                return;
            }
            for (int i = 0; i < ViewModel.Item.MappingConfigurations.Count; i++)
            {
                //Sice value was not persistent ,for loop is used.
                if (ViewModel.Item.MappingConfigurations[i].Variable.Key == ScaleandOffsetViewModel.ColumnHeader)
                {
                    ViewModel.Item.MappingConfigurations[i].Conversion = expression;
                    ViewModel.Item.MappingConfigurations[i].ScaleandOffsetType = ScaleandOffsetViewModel.SelectedScale;
                    ViewModel.Item.MappingConfigurations[i].Scale = ScaleandOffsetViewModel.Scale;
                    ViewModel.Item.MappingConfigurations[i].Offset = ScaleandOffsetViewModel.Offset;
                }
            }

            ScaleandOffsetViewModel.Close();
        }

        private bool IsExpressionValid(string expression)
        {
            //nCalc Expression validation is not as per the requirement so using a different package for validation
            try
            {
                if (expression != TemplateConstant.DefaultConversion)
                {
                    //Replace the column header with 1 (some dummy value) as during validation there is no cell value
                    string expressionValue = expression.Replace(ScaleandOffsetViewModel.ColumnHeader, "1");
                    SimpleExpressionEvaluator.ExpressionEvaluator evaluator =
                        new SimpleExpressionEvaluator.ExpressionEvaluator();
                    evaluator.Evaluate(expressionValue);
                }
            }
            catch
            {
                _messageService.Show(string.Format("The resulting expression is not valid."), DefaultTitle, MessageType.Error);
                return false;
            }
            return true;
        }

        private void PopulateScaleandOffsetDialog(object mappedVariable)
        {
            TemplateKeyValuePair<string, string> mappedVar = (TemplateKeyValuePair<string, string>)mappedVariable;
            IList<string> variables = _previewHelperService.GetNumericVariables();
            ScaleandOffsetViewModel.ColumnHeader = mappedVar.Key;

            for (int i = 0; i < ViewModel.Item.MappingConfigurations.Count; i++)
            {
                //Sice value was not persistent ,for loop is used.
                if (variables.Contains(mappedVar.Key) && ViewModel.Item.MappingConfigurations[i].IsUsableColumn &&
                    ViewModel.Item.MappingConfigurations[i].Variable.Key == mappedVar.Key)
                {
                    if (ViewModel.Item.MappingConfigurations[i].Conversion == TemplateConstant.DefaultConversion)
                    {
                        ScaleandOffsetViewModel.SetDefaultType();
                        ViewModel.Item.MappingConfigurations[i].ScaleandOffsetType = ScaleAndOffsetType.None;
                    }

                    ViewModel.Item.MappingConfigurations[i].HyperLinkEnabled = true;
                    ScaleandOffsetViewModel.SelectedScale = ViewModel.Item.MappingConfigurations[i].ScaleandOffsetType;
                    ScaleandOffsetViewModel.SelectScale(ScaleandOffsetViewModel.SelectedScale);
                    ScaleandOffsetViewModel.Scale = ViewModel.Item.MappingConfigurations[i].Scale;
                    ScaleandOffsetViewModel.Offset = ViewModel.Item.MappingConfigurations[i].Offset;
                    ScaleandOffsetViewModel.Show();
                }
            }
        }

        private void SetStartRowData()
        {
            ViewModel.Item.StartRow = Convert.ToInt32(ViewModel.StartRowData[0]);
        }

        private void SetSelectedRow()
        {
            if (ViewModel.Item.StartRow == 0)
            {
                return;
            }
            else if (ViewModel.Item.StartRow < 0)
            {
                _messageService.Show(
                    String.Format(MessageConstants.StartRowNumberMismatch, ViewModel.ExcelData.Rows.Count),
                    DefaultTitle,
                    MessageType.Warning);
                ViewModel.Item.StartRow = 0;
            }
            //Tab switching to quick preview tab should happen and view should be empty if startrow is greater than excel rows count.
            else if (!(ViewModel.Item.StartRow > ViewModel.ExcelData.Rows.Count))
            {
                DataRow dr =
                    ViewModel.ExcelData.AsEnumerable()
                        .SingleOrDefault(r => Convert.ToInt32(r["SerialNumberColumn"]) == ViewModel.Item.StartRow);
                ViewModel.StartRowData = ViewModel.ExcelData.DefaultView[ViewModel.ExcelData.Rows.IndexOf(dr)];
            }
            RefreshQuickView();
        }

        private void SetVisibilityOfVariables(object defaultValue)
        {
            TemplateKeyValuePair<string, string> newVariableMap = (TemplateKeyValuePair<string, string>)defaultValue;

            SetDefaultRunNumberVisibility();

            SetDefaultSerialNumberVisibility();

            SetDefaultAzimuthTypeVisibility();

            foreach (var item in ViewModel.Item.MappingConfigurations)
            {
                SetConversionString(newVariableMap, item);
            }

            UpdateUnitsForDateandTime(newVariableMap.Key);
        }

        private void UpdateUnitsForDateandTime(string mappedVariableName)
        {
            if (mappedVariableName == TemplateConstant.DateTimeVariableName ||
                mappedVariableName == TemplateConstant.DateVariableName ||
                mappedVariableName == TemplateConstant.TimeVariableName)
            {
                ImportTemplateColumnMapping dateTimeMapping =
                    ViewModel.Item.MappingConfigurations.Where(
                        item => item.Variable.Key == mappedVariableName && item.IsUsableColumn).FirstOrDefault();
                if (dateTimeMapping != null)
                {
                    UpdateUnits(dateTimeMapping, ViewModel.Item.StartRow);
                }
            }
        }

        private void UpdateUnits(ImportTemplateColumnMapping dateTimeMapping, int startRow)
        {
            if (IsExcelObjectValid() && !IsDateTimeColumnIsFormatted(dateTimeMapping) &&
                (dateTimeMapping.Variable.Key == TemplateConstant.DateTimeVariableName ||
                 dateTimeMapping.Variable.Key == TemplateConstant.DateVariableName))
            {
                int colIndex = -1;
                colIndex = ViewModel.ExcelData.Columns.IndexOf(dateTimeMapping.ExcelVariable);
                bool fieldContainsDash = false;
                bool fieldContainsSlash = false;
                if (colIndex >= 0)
                {
                    startRow = startRow < 0 ? 0 : startRow;
                    for (int rowIndex = startRow; rowIndex < ViewModel.ExcelData.Rows.Count; rowIndex++)
                    {
                        //Do not break once slash or dash is found as header can have these special characters since start row is not enforced before this code is triggered.
                        if (
                            ViewModel.ExcelData.Rows[rowIndex].ItemArray[colIndex].ToString()
                                .Contains(TemplateConstant.Slash) &&
                            !ViewModel.ExcelData.Rows[rowIndex].ItemArray[colIndex].ToString().StartsWith("-"))
                        {
                            fieldContainsSlash = true;
                        }
                        if (
                            ViewModel.ExcelData.Rows[rowIndex].ItemArray[colIndex].ToString()
                                .Contains(TemplateConstant.Dash) &&
                            !ViewModel.ExcelData.Rows[rowIndex].ItemArray[colIndex].ToString().StartsWith("-"))
                        {
                            fieldContainsDash = true;
                        }
                    }

                    var unitSystem = ServiceLocator.Current.GetInstance<IUnitSystem>();
                    var units = unitSystem.GetUnitsByVariable(dateTimeMapping.Variable.Value, true);
                    List<string> selectedunits = new List<string>();

                    //Filter the format options based on slash or dash
                    selectedunits.AddRange(
                        units.Where(i => (fieldContainsDash && i.Contains(TemplateConstant.Dash))).Select(j => j));
                    selectedunits.AddRange(
                        units.Where(i => (fieldContainsSlash && i.Contains(TemplateConstant.Slash))).Select(j => j));

                    //If both slash and dash are not present in the cell value then show all options
                    if (selectedunits.Count == 0)
                    {
                        selectedunits.AddRange(units);
                    }


                    ViewModel.Item.MappingConfigurations.Where(
                            y => y.ExcelVariable == ViewModel.ExcelData.Columns[colIndex].ColumnName)
                        .Select(z => z)
                        .ToList()
                        .ForEach(x => x.AvaibleUnits = selectedunits.Distinct().ToList());
                    ViewModel.Item.MappingConfigurations.Where(
                            y =>
                                y.ExcelVariable == ViewModel.ExcelData.Columns[colIndex].ColumnName &&
                                string.IsNullOrEmpty(y.Unit))
                        .Select(y => y)
                        .ToList()
                        .ForEach(x => x.Unit = selectedunits.FirstOrDefault());
                }
            }
            else if (!IsDateTimeColumnIsFormatted(dateTimeMapping) &&
                     dateTimeMapping.Variable.Key == TemplateConstant.TimeVariableName)
            {
                return;
            }
            else
            {
                ViewModel.Item.MappingConfigurations.Where(y => y.ExcelVariable == dateTimeMapping.ExcelVariable)
                    .First()
                    .AvaibleUnits = new List<string>() { TemplateConstant.Unitless };
                ViewModel.Item.MappingConfigurations.Where(y => y.ExcelVariable == dateTimeMapping.ExcelVariable)
                    .First()
                    .Unit = TemplateConstant.Unitless;
            }
        }

        private bool IsDateTimeColumnIsFormatted(ImportTemplateColumnMapping dateTimeMapping)
        {
            if (IsExcelObjectValid())
            {
                for (int i = ViewModel.ExcelData.Rows.Count - 1; i > 0; i--)
                {
                    if (ViewModel.ExcelData.Rows[i][dateTimeMapping.ExcelVariable] != null)
                    {
                        if (ViewModel.ExcelData.Rows[i][dateTimeMapping.ExcelVariable] is DateTime)
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Check whether excel is valid
        /// </summary>
        /// <returns>true/false</returns>
        private bool IsExcelObjectValid()
        {
            return ViewModel.ExcelData != null && ViewModel.ExcelData.Rows.Count > 0 ? true : false;
        }

        private void SetConversionString(TemplateKeyValuePair<string, string> newVariableMap,
            ImportTemplateColumnMapping item)
        {
            if (string.IsNullOrEmpty(newVariableMap.Key) && newVariableMap.Key == item.Variable.Key)
            {
                item.Conversion = string.Empty;
                item.Unit = string.Empty;
                item.HyperLinkEnabled = false;
                item.IsUsableColumn = false;
            }
            else
            {
                if (item.Variable.Key == newVariableMap.Key && item.IsUsableColumn &&
                    _previewHelperService.GetNumericVariables().Contains(item.Variable.Key))
                {
                    item.Conversion = TemplateConstant.DefaultConversion;
                    item.HyperLinkEnabled = true;
                }
                else
                {
                    if (item.IsUsableColumn && item.Variable.Key == newVariableMap.Key)
                    {
                        item.Conversion = TemplateConstant.DefaultConversion;
                        item.HyperLinkEnabled = false;
                    }
                    else
                    {
                        if (item.Variable.Key == newVariableMap.Key)
                        {
                            item.Conversion = string.Empty;
                        }
                    }
                }
            }
        }

        private bool ValidateDuplicateColumns()
        {
            Console.WriteLine("ImpTempDetailsController::ValidateDuplicateColumns()::"+ ViewModel.Item);
            var duplicatelist = _previewHelperService.ValidateDuplicateColumns(ViewModel.Item);

            if (duplicatelist.Count > 0)
            {
                var message = string.Join(Environment.NewLine, duplicatelist.Distinct());
                _messageService.Show(
                    string.Format(
                        "The following variables have been mapped multiple times.Please map variable once {0}{1}",
                        Environment.NewLine, message),
                    DefaultTitle,
                    MessageType.Warning);

                return false;
            }

            else
            {
                Console.WriteLine("ImpTempDetailsController::ValidateDuplicateColumns()::returning true");
                return true;
            }
        }

        private void SetDefaultRunNumberVisibility()
        {
            bool runMapped =
                ViewModel.Item.MappingConfigurations.Any(
                    item => item.Variable.Key == TemplateConstant.Run && item.IsUsableColumn);
            if (runMapped)
            {
                ViewModel.RunVisibility = false;
                ViewModel.RunOptionVisibility = false;
                ViewModel.Item.RunNumber = TemplateConstant.DefaultVariableDisabledValue;
            }
            else
            {
                if (ViewModel.Item.RunOption == RunOption.Static)
                {
                    ViewModel.RunVisibility = true;
                    ViewModel.RunOptionVisibility = true;
                    if (ViewModel.Item.RunNumber == TemplateConstant.DefaultVariableDisabledValue)
                    {
                        ViewModel.Item.RunNumber = string.Empty;
                    }
                }
                else
                {
                    ViewModel.RunOptionVisibility = true;
                    ViewModel.Item.RunNumber = string.Empty;
                    ViewModel.RunVisibility = false;
                }
            }
        }

        private void SetDefaultSerialNumberVisibility()
        {
            bool SerialNumberMapped =
                ViewModel.Item.MappingConfigurations.Any(
                    item => item.Variable.Key == TemplateConstant.SerialNumber && item.IsUsableColumn);
            if (SerialNumberMapped)
            {
                ViewModel.SerialNumberVisibility = false;
                ViewModel.Item.SerialNumber = TemplateConstant.DefaultVariableDisabledValue;
            }
            else
            {
                if (ViewModel.Item.RunOption == RunOption.Static && ViewModel.Item.SerialNumber == TemplateConstant.DefaultVariableDisabledValue)
                {
                    ViewModel.SerialNumberVisibility = true;
                    ViewModel.Item.SerialNumber = string.Empty;
                }
                else if (ViewModel.Item.RunOption != RunOption.Static)
                {
                    ViewModel.Item.SerialNumber = string.Empty;
                }
            }
        }

        private void SetDefaultAzimuthTypeVisibility()
        {
            bool azimithTypeMapped =
                ViewModel.Item.MappingConfigurations.Any(
                    item => item.Variable.Key == TemplateConstant.AzimuthType && item.IsUsableColumn);
            if (azimithTypeMapped)
            {
                ViewModel.AzimuthTypeVisibility = false;
            }
            else
            {
                ViewModel.AzimuthTypeVisibility = true;
            }
        }

        private bool CanExecuteSaveCommand(object control)
        {
            return ViewModel != null && ViewModel.Item != null;
        }

        private void DisplayPreviewData()
        {
            Console.WriteLine("DisplayPreviewData()::trying to display the preview data:");
            try
            {
                if (ViewModel.ExcelData != null)
                {
                    Console.WriteLine("DisplayPreviewData()::excel data:"+ ViewModel.ExcelData);
                    if (!ValidateDuplicateColumns() ||
                        !_previewHelperService.ValidateDateTime(ViewModel.Item, _messageService))
                    {
                        ViewModel.IsPreviewSelected = false;
                        return;
                    }
                    Console.WriteLine("DisplayPreviewData()::Item's value::"+ ViewModel.Item?.TemplateName);
                    Console.WriteLine("DisplayPreviewData()::Item's totalCorrection::" + ViewModel.TotalCorrection);
                    Console.WriteLine("DisplayPreviewData()::Item's value::" + ViewModel.Item?.TemplateName);

                    ViewModel.Item.TotalCorrection = ViewModel.TotalCorrection;
                    ViewModel.Item.AllowedNullValues = GetAllowedNullValues(ViewModel.AllowedNullValues);
                    ViewModel.PreviewData = DataModelHelper.DeepClone(ViewModel.ExcelData);
                }
            }
            catch (Exception ex)
            {
               Console.WriteLine("Exception caught in DisplayPreviewData(): " + ex);
                _logger.Value.Error(ex.ToString()); // This includes message, type, and full stack trace
                _messageService.Show("An error occurred: " + ex.Message,DefaultTitle);
            }
            Console.WriteLine("DisplayPreviewData()::exit point of preview data:");
        }


        private void setUpTheme()
        {
            if (_localThemeType == ThemeType.DuskBlue)
                ViewModel.BrushColor = TemplateConstant.WhiteSmoke;
            else
                ViewModel.BrushColor = TemplateConstant.DarkGray;
        }

        /// <summary>
        /// This method saves the ImportTemplateConfigurations  in file
        /// </summary>
        private void SaveTemplateConfiguration(object control)
        {
            SafeInvoke(() =>
            {
                string errorMessage = "";
                if (!_templateManager.IsValidTemplateName(ViewModel.Item.TemplateName, ref errorMessage))
                {
                    _messageService.Show(errorMessage, DefaultTitle,
                         MessageType.Warning);
                    ViewModel.Item.TemplateName = string.Empty;
                    return;
                }

                if(_templateManager.IsTemplateNameExists(ViewModel.Item.TemplateName, TemplateType.Import))
                {
                    if (_templateManager.IsTemplateNameSameAsDefaultTemplateName(ViewModel.Item.TemplateName, TemplateType.Import))
                    {
                        _messageService.Show("The template name is same as default template name. Please change the template name and try again.", DefaultTitle);
                        return;
                    }
                    else if (_messageService.Confirm("The template name already exist. \nDo you want to overwrite?",ImpExpConstants.DefaultTitle) != MessageBoxResult.Yes)
                    {
                        ViewModel.Item.TemplateName = string.Empty;
                        return;
                    }
                }

                if (!ValidateDuplicateColumns())
                {
                    return;
                }
                if (!_previewHelperService.ValidateDateTime(ViewModel.Item, _messageService))
                {
                    return;
                }

                if (!ValidateMandatoryFields(control))
                    return;

                if (!ValidateMandatoryColumnValues())
                    return;

                if (!ViewModel.IsIncludeExcelFileName)
                {
                    ViewModel.Item.ExcelFileNameSearchPattern = string.Empty;
                    ViewModel.Item.ImportFileName = string.Empty;
                }


                bool isRunMapped =
                    ViewModel.Item.MappingConfigurations.Any(
                        item => item.Variable.Value == TemplateConstant.Run && item.IsUsableColumn);


                if (!isRunMapped && ViewModel.Item.RunOption == RunOption.Static && string.IsNullOrEmpty(ViewModel.Item.RunNumber))
                {
                    _messageService.Show("Run is missing or not mapped.", DefaultTitle, MessageType.Warning);
                    ViewModel.MoreOptionExtendibility = true;
                    return;
                }

                ViewModel.Item.AllowedNullValues = GetAllowedNullValues(ViewModel.AllowedNullValues);
                
                // Save the user-entered TotalCorrection value from ViewModel to the Item
                ViewModel.Item.TotalCorrection = ViewModel.TotalCorrection;

                ViewModel.Item.IsDefault = false;
                ViewModel.Item.IsActive = true;
                var result = _templateManager.SaveTemplate(ViewModel.Item, TemplateType.Import);
                if (!CheckUpdateResult(result))
                    return;
                ViewModel.Item.Id = result.TemplateId;
                ViewModel.Close();
            });
        }

        private List<string> GetAllowedNullValues(string allowedNullValues)
        {
            return allowedNullValues.Trim().Split(',').ToList();
        }

        private bool CheckUpdateResult(TemplateConfigurationResponse result)
        {
            if (!result.Succeeded)
            {
                _messageService.Show(result.errMsg, DefaultTitle, MessageType.Error);
                return false;
            }
            return true;
        }

        private bool ValidateMandatoryFields(object control)
        {
            List<string> validationErrors = new List<string>();
            List<string> mappingValidationErrors = new List<string>();
            bool isValid = IsValid((DependencyObject)control, ref validationErrors);
            ApplyIfsTemplateState();
            bool isMappingValid = _previewHelperService.ValidateMandatoryVariableMappings(ref mappingValidationErrors,
                ViewModel.Item);
            if (!isMappingValid)
            {
                validationErrors.Add("Mapping information is missing");
            }
            if (!isValid)
            {
                ShowValidationMessages(validationErrors);
                return false;
            }
            else if (!isMappingValid)
            {
                ShowValidationMessages(mappingValidationErrors);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Validates that the few columns that must contain usable survey data actually hold valid values
        /// in the loaded sample file: Depth, Run, MWD Inc, either MWD LC or MWD SC, the three G's and the
        /// three B's. Empty or non-numeric values in any of these mapped columns block the save (the user
        /// must fix the file) so that later imports cannot fail while converting the values. Only these
        /// columns are checked - every other mapped column may contain blanks.
        /// </summary>
        private bool ValidateMandatoryColumnValues()
        {
            if (ViewModel == null || ViewModel.Item == null || ViewModel.Item.MappingConfigurations == null ||
                ViewModel.ExcelData == null)
            {
                return true;
            }

            ImportTemplateConfiguration config = ViewModel.Item;
            DataTable data = ViewModel.ExcelData;
            List<string> errors = new List<string>();

            // Columns that must contain a numeric value in every survey row.
            List<string> numericMandatory = ViewModel.IsIfsTemplate
                ? new List<string> { TemplateConstant.Depth, TemplateConstant.MWDInc }
                : new List<string>
                {
                    TemplateConstant.Depth,
                    TemplateConstant.MWDInc,
                    TemplateConstant.GxRaw, TemplateConstant.GyRaw, TemplateConstant.GzRaw,
                    TemplateConstant.BxRaw, TemplateConstant.ByRaw, TemplateConstant.BzRaw
                };

            bool skipNumericValueCheck = ViewModel.IsIfsTemplate && ViewModel.AllowNull;
            if (!skipNumericValueCheck)
            {
                foreach (string variable in numericMandatory)
                {
                    ValidateNumericColumnValues(variable, config, data, errors);
                }
            }

            if (!ViewModel.IsIfsTemplate)
            {
                ValidateRunColumnValues(config, data, errors);
                ValidateLongOrShortCollarValues(config, data, errors);
            }

            if (errors.Count > 0)
            {
                ShowValidationMessages(errors);
                return false;
            }
            return true;
        }

        private ImportTemplateColumnMapping GetUsableMapping(ImportTemplateConfiguration config, string variable)
        {
            return config.MappingConfigurations.FirstOrDefault(
                m => m.IsUsableColumn &&
                     (m.Variable.Key == variable || m.Variable.Value == variable));
        }

        // Returns the 1-based sample-file row numbers whose value in the given mapped column is empty or
        // not a valid number. Rows above the configured start row (headers) are skipped.
        private List<int> GetInvalidNumericRows(ImportTemplateColumnMapping mapping, ImportTemplateConfiguration config,
            DataTable data)
        {
            List<int> invalidRows = new List<int>();
            if (mapping == null || string.IsNullOrEmpty(mapping.ExcelVariable) ||
                !data.Columns.Contains(mapping.ExcelVariable))
            {
                return invalidRows;
            }

            int startIndex = Math.Max(config.StartRow - 1, 0);
            for (int i = startIndex; i < data.Rows.Count; i++)
            {
                string value = data.Rows[i][mapping.ExcelVariable] == null
                    ? null
                    : data.Rows[i][mapping.ExcelVariable].ToString();
                double parsed;
                if (string.IsNullOrWhiteSpace(value) || !double.TryParse(value, out parsed))
                {
                    invalidRows.Add(i + 1);
                }
            }
            return invalidRows;
        }

        private void ValidateNumericColumnValues(string variable, ImportTemplateConfiguration config, DataTable data,
            List<string> errors)
        {
            ImportTemplateColumnMapping mapping = GetUsableMapping(config, variable);
            if (mapping == null)
            {
                errors.Add(variable + " is missing or is not mapped.");
                return;
            }

            List<int> invalidRows = GetInvalidNumericRows(mapping, config, data);
            if (invalidRows.Count > 0)
            {
                errors.Add(string.Format("{0} has missing or invalid value(s) in row(s): {1}.", variable,
                    string.Join(", ", invalidRows)));
            }
        }

        private void ValidateRunColumnValues(ImportTemplateConfiguration config, DataTable data, List<string> errors)
        {
            ImportTemplateColumnMapping mapping = GetUsableMapping(config, TemplateConstant.Run);
            if (mapping == null)
            {
                // Run may be supplied as a static run number instead of being mapped to a column.
                if (config.RunOption == RunOption.Static && !string.IsNullOrWhiteSpace(config.RunNumber))
                {
                    return;
                }
                errors.Add(TemplateConstant.Run + " is missing or is not mapped.");
                return;
            }

            if (string.IsNullOrEmpty(mapping.ExcelVariable) || !data.Columns.Contains(mapping.ExcelVariable))
            {
                return;
            }

            List<int> invalidRows = new List<int>();
            int startIndex = Math.Max(config.StartRow - 1, 0);
            for (int i = startIndex; i < data.Rows.Count; i++)
            {
                string value = data.Rows[i][mapping.ExcelVariable] == null
                    ? null
                    : data.Rows[i][mapping.ExcelVariable].ToString();
                if (string.IsNullOrWhiteSpace(value))
                {
                    invalidRows.Add(i + 1);
                }
            }
            if (invalidRows.Count > 0)
            {
                errors.Add(string.Format("{0} has missing value(s) in row(s): {1}.", TemplateConstant.Run,
                    string.Join(", ", invalidRows)));
            }
        }

        // At least one of MWD LC / MWD SC must be mapped and contain valid values for every survey row.
        private void ValidateLongOrShortCollarValues(ImportTemplateConfiguration config, DataTable data,
            List<string> errors)
        {
            ImportTemplateColumnMapping longCollar = GetUsableMapping(config, TemplateConstant.MWDLC);
            ImportTemplateColumnMapping shortCollar = GetUsableMapping(config, TemplateConstant.MWDSC);

            if (longCollar == null && shortCollar == null)
            {
                errors.Add(string.Format("Either '{0}' or '{1}' must be mapped.", TemplateConstant.MWDLC,
                    TemplateConstant.MWDSC));
                return;
            }

            bool longCollarValid = longCollar != null && GetInvalidNumericRows(longCollar, config, data).Count == 0;
            bool shortCollarValid = shortCollar != null && GetInvalidNumericRows(shortCollar, config, data).Count == 0;

            if (!longCollarValid && !shortCollarValid)
            {
                errors.Add(string.Format("Either '{0}' or '{1}' must contain valid numeric values for every row.",
                    TemplateConstant.MWDLC, TemplateConstant.MWDSC));
            }
        }

        private void ShowValidationMessages(List<string> validationErrors)
        {
            string errorMessage = string.Empty;
            foreach (string validationError in validationErrors)
            {
                errorMessage += validationError + "\n";
            }
            _messageService.Show(errorMessage,DefaultTitle,MessageType.Warning);
        }

        private bool IsValid(DependencyObject dependencyObject, ref List<string> errors)
        {
            if (System.Windows.Controls.Validation.GetHasError(dependencyObject))
            {
                var validationErrors = System.Windows.Controls.Validation.GetErrors(dependencyObject);

                foreach (System.Windows.Controls.ValidationError validationError in validationErrors)
                {
                    errors.Add(validationError.ErrorContent.ToString());
                }
            }

            foreach (object childDependencyObject in LogicalTreeHelper.GetChildren(dependencyObject))
            {
                if (childDependencyObject is DependencyObject)
                {
                    IsValid((DependencyObject)childDependencyObject, ref errors);
                }
            }
            return errors.Count > 0 ? false : true;
        }

        /// <summary>
        /// This method calls a method which reads the sheet provideed from the selected file
        /// </summary>
        /// <param name="sheetName"></param>
        private void ReadExcel()
        {

            Console.WriteLine("ReadExcel()::trying to read the data from excel:");
            try
            {
                if (!ViewModel.Item.SelectedSheet.Equals(TemplateConstant.DropDownDefaultSelected))
                {
                    //_busyIndicatorService.Show(TemplateConstant.Loading);
                    ReadExcelData();
                    RefreshQuickView();
                }
            }
            catch (Exception ex)
            {
                _logger.Value.Error(ex.Message);
                _messageService.Show(ex.Message,DefaultTitle, MessageType.Error);
            }
            finally
            {
                if (!ViewModel.Item.SelectedSheet.Equals(TemplateConstant.DropDownDefaultSelected) &&
                    IfAnyVariableMapped())
                {
                    ViewModel.IsClearEnabled = true;
                }
                else
                {
                    ViewModel.IsClearEnabled = false;
                }
                _busyIndicatorService.Close();
            }
        }

        private bool IfAnyVariableMapped()
        {
            return ViewModel.Item.MappingConfigurations.Any(x => x.IsUsableColumn);
        }

        private void ReadExcelData()
        {
            Console.WriteLine("ReadExcelData()::trying to read from the excel sheet:");
            ViewModel.ExcelData =
                _importTemplateDataFormatter.GetFormattedDataTableForMapping(
                    _excelDataSet.Tables[ViewModel.Item.SelectedSheet]);
            if (ViewModel.Item.MappingConfigurations == null || ViewModel.Item.MappingConfigurations.Count == 0)
                ViewModel.Item.MappingConfigurations = GetMappingConfigurations();
            else if (ViewModel.Item.MappingConfigurations.Count < (ViewModel.ExcelData.Columns.Count - 1))
            {
                for (int i = ViewModel.Item.MappingConfigurations.Count + 1; i < ViewModel.ExcelData.Columns.Count; i++)
                {
                    ImportTemplateColumnMapping colMap = new ImportTemplateColumnMapping();
                    colMap.ExcelVariable = ViewModel.ExcelData.Columns[i].ColumnName;
                    ViewModel.Item.MappingConfigurations.Add(colMap);
                }
            }
            else if (ViewModel.Item.MappingConfigurations.Count > (ViewModel.ExcelData.Columns.Count - 1) &&
                     ViewModel.ExcelData.Columns.Count > 0)
            {
                for (int i = ViewModel.Item.MappingConfigurations.Count - 1;
                    i >= ViewModel.ExcelData.Columns.Count - 1;
                    i--)
                {
                    ViewModel.Item.MappingConfigurations.RemoveAt(i);
                }
            }
            Console.WriteLine("ReadExcelData()::finished reading from the excel sheet:");
        }

        /// <summary>
        /// This method gets the Mappings list based on the number of columns in the excel read
        /// </summary>
        /// <returns></returns>
        private ObservableCollection<ImportTemplateColumnMapping> GetMappingConfigurations()
        {
            ObservableCollection<ImportTemplateColumnMapping> mappingConfiguration = null;
            if (ViewModel.ExcelData != null && ViewModel.ExcelData.Rows.Count > 0)
            {
                mappingConfiguration = new ObservableCollection<ImportTemplateColumnMapping>();
                for (int i = 1; i < ViewModel.ExcelData.Columns.Count; i++)
                {
                    ImportTemplateColumnMapping colMap = new ImportTemplateColumnMapping();
                    colMap.ExcelVariable = ViewModel.ExcelData.Columns[i].ColumnName;
                    mappingConfiguration.Add(colMap);
                }
            }
            return mappingConfiguration;
        }

        private void BrowseImportFile()
        {
            var originalFolder = ViewModel.Item.InputFolder;
            System.Diagnostics.Debug.WriteLine("BrowseImportFile()::originalFolder:" + originalFolder);
             var file = _fileDialogService.ShowOpenFileDialog(TemplateConstant.ExcelFileExtentions, 0, originalFolder,
                false, false);
            if ((file.Count() > 0))
            {
                ViewModel.Item.SelectedSheet = TemplateConstant.DropDownDefaultSelected;
                ViewModel.ExcelData = null;
                SetFileAndFolder(file[0]);
            }
        }

        /// <summary>
        /// Sets the viewmodel values based on the file selected
        /// </summary>
        /// <param name="fullFilePath"></param>
        private void SetFileAndFolder(string fullFilePath)
        {
            ViewModel.Item.ExcelFileNameSearchPattern = Path.GetFileName(fullFilePath);
            ViewModel.Item.InputFolder = Path.GetDirectoryName(fullFilePath);
            ViewModel.Item.ImportFileName =
                _previewHelperService.GetFinalExcelNameFromSearchPattern(ViewModel.CurrentWell,
                    ViewModel.Item.InputFolder, ViewModel.Item.ExcelFileNameSearchPattern);
            UpdateSheetsFromExcelFile();
        }


        /// <summary>
        /// This method reads the excel selected and returns the list fo sheets.
        /// </summary>
        /// <param name="fullFilePath"></param>
        /// <returns></returns>
        private ObservableCollection<string> GetSheetDropDownList(DataSet excelDataSet)
        {
            ObservableCollection<string> dropDownList = new ObservableCollection<string>();
            IList<string> excelSheetList = _excelReader.GetExcelSheets(excelDataSet.Tables);
            if (excelSheetList.Count >= 1)
            {
                dropDownList.Add(TemplateConstant.DropDownDefaultSelected);
                excelSheetList.ToList().ForEach(dropDownList.Add);
            }
            Console.WriteLine("GetSheetDropDownList()::Dropdown list details::" + dropDownList.Count);
            return dropDownList;
        }

        /// <summary>
        ///   /// This method is called when new/edit import template ;
        /// </summary>
        /// <param name="currentWell"></param>
        /// <param name="item"></param>
        public void ShowDetail(Well currentWell, TemplateConfigurationBase item)
        {
            ImportTemplateConfiguration importItem = item as ImportTemplateConfiguration;
            SafeInvoke(() =>
            {
                importItem = CreateDefaultItem(importItem);
                
                // Only set default TotalCorrection for new templates
                // For existing templates, use the saved value from the template
                if (IsNewTemplateMode)
                {
                    // For new templates, default to 0.0 - user will enter their own value
                    importItem.TotalCorrection = 0.0;
                }
                // else: keep the TotalCorrection value that was loaded from the saved template
                
                importItem.UnitSystem = currentWell.UnitSystem.ToString();
                SetViewModelProperties(currentWell, importItem);
                InitAutoCompleteEntries(currentWell);
                ViewModel.Show();
            });
        }

        private ImportTemplateConfiguration CreateDefaultItem(ImportTemplateConfiguration item)
        {
            if (item.IsNull())
            {
                System.Diagnostics.Debug.WriteLine("ImportTemplateDetailsController::CreateDefaultItem()::Null item, creating a new item::");
                item = ImportTemplateConfiguration.Create();
                item.WellId = WellId;
                item.InputFolder = Global.DefaultImportPath;
            }
            else
            {
                item = DataModelHelper.DeepClone(item);
                System.Diagnostics.Debug.WriteLine("ImportTemplateDetailsController::CreateDefaultItem()::Deeply cloned item::" + item);
            }
            System.Diagnostics.Debug.WriteLine("ImportTemplateDetailsController::CreateDefaultItem()::Item to be returned::" + item);
            return item;
        }

         private void SetViewModelProperties(Well currentWell,ImportTemplateConfiguration importItem)
        {
            ViewModel.CurrentWell = currentWell;
            //string title = IsNewTemplateMode ? "Create Import Template [{0}]" : "Edit Import Template [{0}]";
            string title = "Template Manager";
            ViewModel.Heading = IsNewTemplateMode ? "Create Import Template" : "Edit Import Template";
            ViewModel.WindowTitle = string.Format(title, "Import Template");
            ViewModel.TotalCorrection = importItem.TotalCorrection;

            System.Diagnostics.Debug.WriteLine("ImportDetailsController::SetViewModelProperties()::title details::" + title);
            System.Diagnostics.Debug.WriteLine("ImportDetailsController::SetViewModelProperties()::new Mode::" + IsNewTemplateMode);
            System.Diagnostics.Debug.WriteLine("ImportDetailsController::SetViewModelProperties()::vew WindowTitle::" + ViewModel.WindowTitle);
            SearchPatternChanged();
            ViewModel.MappingVariables = _previewHelperService.GetMappingVariables();
            
            try
            {
                //_busyIndicatorService.Show(TemplateConstant.Loading);
                ViewModel.Item = importItem;
                ViewModel.AllowedNullValues = String.Join(",", ViewModel.Item.AllowedNullValues);

                string excelFileName = _previewHelperService.GetFinalExcelNameFromSearchPattern(ViewModel.CurrentWell,
                        ViewModel.Item.InputFolder, ViewModel.Item.ExcelFileNameSearchPattern);

                //System.Diagnostics.Debug.WriteLine("SetViewModelProperties()::excel fileName:" + excelFileName);

                ViewModel.Item.ImportFileName = excelFileName;
                
                if (!string.IsNullOrEmpty(ViewModel.Item.ImportFileName) &&
                    !string.IsNullOrEmpty(ViewModel.Item.InputFolder))
                {
                    string fileFullPath = Path.Combine(ViewModel.Item.InputFolder, ViewModel.Item.ImportFileName);
                    if (UpdateSheetsFromExcelFile())
                    {
                        ReadExcelData();
                    }
                }
                else if (!IsNewTemplateMode && string.IsNullOrEmpty(ViewModel.Item.ImportFileName))
                {
                    ViewModel.IsIncludeExcelFileName = false;
                }

                SetDefaultRunNumberVisibility();
                bool serialNumberMapped =
                    ViewModel.Item.MappingConfigurations.Any(
                        x => x.Variable.Key == TemplateConstant.SerialNumber && x.IsUsableColumn);
                ViewModel.SerialNumberVisibility = !serialNumberMapped && ViewModel.Item.RunOption == RunOption.Static ? true : false;

                bool azimuthMapped =
                    ViewModel.Item.MappingConfigurations.Any(
                        x => x.Variable.Key == TemplateConstant.AzimuthType && x.IsUsableColumn);
                ViewModel.AzimuthTypeVisibility = !azimuthMapped ? true : false;

                SetColumnWidth(
                    ViewModel.MappingVariables.Where(x => x.Key.Length == ViewModel.MappingVariables.Max(s => s.Key.Length))
                        .FirstOrDefault()
                        .Key);

                if (ViewModel.Item.RunOption == RunOption.LastRun)
                {
                    if (ViewModel.CurrentWell.Runs.Count != 0)
                    {

                        ViewModel.RunVisibility = false;
                        ViewModel.SerialNumberVisibility = false;
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.Value.Error(ex.Message);
                _messageService.Show(ex.Message, DefaultTitle);
            }
            finally
            {
                _busyIndicatorService.Close();
            }

        }

        private void SetColumnWidth(string longestVariableName)
        {
            //This a workaround to find the display width of a string as we need to use this width in 2 datagrids
            System.Windows.Controls.TextBlock textBlock = new System.Windows.Controls.TextBlock
            {
                Text = longestVariableName,
                TextWrapping = System.Windows.TextWrapping.Wrap
            };
            textBlock.Measure(new System.Windows.Size(Double.PositiveInfinity, Double.PositiveInfinity));
            textBlock.Arrange(new System.Windows.Rect(textBlock.DesiredSize));

            ViewModel.ColumnWidthForTemplate = textBlock.ActualWidth + 30;
        }

        internal void SafeInvoke(Action action)
        {
            this.SafeInvoke(action, window: CurrentWindow);
        }

        internal void BrowseImportFolder()
        {
            var originalFolder = ViewModel.Item.InputFolder;
            var folder = _fileDialogService.ShowFolderDialog(originalFolder);
            if (!string.IsNullOrEmpty(folder))
            {
                ViewModel.Item.InputFolder = folder;
            }
        }

        public ColumnOptions DefaultColumnOptions { get; set; }

        public string RigTimeZone
        {
            set
            {
                ;
            }
        }
    }
}
