using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Helpers;
using MaxSurvey.Core.Common.Interfaces;
using MaxSurvey.Core.Common.Model.Template;
using NCalc;
using System.Xml;
using System.Xml.Serialization;
//using Sperry.ImportTemplate.App.Properties;
using MaxSurvey.Core.UnitsManager.Service;
using MaxSurvey.Core.Infrastructure.Extensions;
using MaxSurvey.Core.Infrastructure.Helpers;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.MFM;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Core.Infrastructure.Utilities;
using MaxSurvey.Core.Services.ProcessingServices;
using Sperry.TempMgr.App.Properties;

namespace Sperry.TempMgr.App.Services
{
    [Export(typeof(IPreviewHelperService))]
    public class PreviewHelperService : IPreviewHelperService
    {
        private ImportAllowedOptions _importOptions = new ImportAllowedOptions();
        private readonly IUnitSystem _unitSystem;
        private readonly RawProcessingService _rawService = new RawProcessingService();
        private readonly MFMProcessingService _mfmService = new MFMProcessingService();
        private readonly ITemplatePreviewVerification _templatePreviewVerification;


        public static readonly Dictionary<string, FormatType> Formats = new Dictionary<string, FormatType>
        {
            {"Depth", FormatType.MeasuredDepthDistance},
            {"Gx Raw", FormatType.GxGyGz},
            {"Gy Raw", FormatType.GxGyGz},
            {"Gz Raw", FormatType.GxGyGz},
            {"Bx Raw", FormatType.BxByBz},
            {"By Raw", FormatType.BxByBz},
            {"Bz Raw", FormatType.BxByBz},
            {"MWD SC", FormatType.Azimuth},
            {"MWD LC", FormatType.Azimuth},
            {"MWD Inc", FormatType.Inclination},
            {"Sag Inc", FormatType.Inclination},
            {"Temperature", FormatType.Temperature},
        };

        [ImportingConstructor]
        public PreviewHelperService(IUnitSystem unitSystem, 
                                    ITemplatePreviewVerification templatePreviewVerification)
        {
            _unitSystem = unitSystem;
            _templatePreviewVerification = templatePreviewVerification;
        }

        private Dictionary<string, string> _columnHeaderDictionary = new Dictionary<string, string>();

        public Dictionary<string, string> ColumnHeaderDictionary
        {
            get { return _columnHeaderDictionary; }
        }

        private List<string> _mandatoryMappingList = new List<string>()
        {
            TemplateConstant.Depth,
            TemplateConstant.BxRaw,
            TemplateConstant.ByRaw,
            TemplateConstant.BzRaw,
            TemplateConstant.GxRaw,
            TemplateConstant.GyRaw,
            TemplateConstant.GzRaw
        };

        // For IFS import templates the raw G's/B's are not provided; only Depth and Inclination are
        // required (Azimuth is optional). Set by the designer when the "IFS Template" box is checked.
        // NOTE: Variable.Key in MappingConfigurations matches TemplateConstant display strings
        // ("MWD Inc", "MWD LC"), NOT the SurveyVariableConstant internal names ("MWDInclination").
        private readonly List<string> _ifsMandatoryMappingList = new List<string>()
        {
            TemplateConstant.Depth,
            TemplateConstant.MWDInc   // "MWD Inc"
        };

        public bool IsIfsTemplate { get; set; }

        public DataTable FormatDataTableForPreview(DataTable previewData, ImportTemplateConfiguration selectedTemplate,
            Well currentWell, ref bool isValidationOK)
        {
            DataTable previewSurveyDataTable = new DataTable();
            if (previewData != null && selectedTemplate != null && previewData.Rows.Count > 0)
            {
                _columnHeaderDictionary.Clear();
                _importOptions = ReadAllowedOptions();
                //looping in reversing order as next rows position should not change after removing
                //2 is because it starts from 0 and the first row is for column headings.
                for (int i = selectedTemplate.StartRow - 2; i >= 0; i--)
                    previewData.Rows.RemoveAt(i);

                AddColumnsInPreviewSurveyDataTable(previewData, selectedTemplate, previewSurveyDataTable);
                _templatePreviewVerification.ClearData();

                foreach (DataRow dr in previewData.Rows)
                {

                    PopulatePreviewSurveyTable(selectedTemplate, previewSurveyDataTable, dr);
                }
                AddColumnForDefaultVariables(previewSurveyDataTable, selectedTemplate, currentWell);
                foreach (DataRow dr in previewSurveyDataTable.Rows)
                {
                    QcCheckForInclinationAndLongCollarAzimuth(selectedTemplate, dr, currentWell);
                }

                List<string> validationErrors = new List<string>();
                if (ValidateMandatoryVariableMappings(ref validationErrors, selectedTemplate, true))
                    VerifyIfNewSurvey(previewSurveyDataTable, currentWell, selectedTemplate);
                else
                {
                    AddIsNewColumnForPreview(ref previewSurveyDataTable, TemplateConstant.NA);
                }

                isValidationOK = ValidatePreviewSurveyData(previewSurveyDataTable);
            }
            return previewSurveyDataTable;
        }

        private ImportAllowedOptions ReadAllowedOptions()
        {
            ImportAllowedOptions importOptions;
            using (XmlTextReader reader = new XmlTextReader(new StringReader(Resources.ExcelImportAllowedValues)))
            {
                XmlSerializer serializer = new XmlSerializer(typeof(ImportAllowedOptions));
                importOptions = (ImportAllowedOptions)serializer.Deserialize(reader);
            }
            return importOptions;
        }

        private bool ValidatePreviewSurveyData(DataTable previewSurveyDataTable)
        {
            foreach (DataRow row in previewSurveyDataTable.Rows)
            {
                foreach (object cellModel in row.ItemArray)
                {
                    if (cellModel is PreviewCellModel && ((PreviewCellModel)cellModel).HasError)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        private string[] _dateTimeVariableMappingOptions = new string[]
        {
            TemplateConstant.DateTimeVariableName, TemplateConstant.DateVariableName, TemplateConstant.TimeVariableName
        };

        private void PopulatePreviewSurveyTable(ImportTemplateConfiguration selectedTemplate,
            DataTable previewSurveyDataTable, DataRow dr)
        {
            DataRow newPreviewSurveyRow = previewSurveyDataTable.NewRow();
            previewSurveyDataTable.Rows.Add(newPreviewSurveyRow);
            foreach (ImportTemplateColumnMapping colMapping in selectedTemplate.MappingConfigurations)
            {
                if(colMapping == null)
                {
                    continue;
                }

                if (colMapping.IsUsableColumn && !(_dateTimeVariableMappingOptions.Contains(colMapping.Variable.Key)))
                {
                    string defaultUnit = GetDefaultUnit(colMapping, selectedTemplate.UnitSystem);
                    var rawCellValue = dr[colMapping.ExcelVariable] ?? string.Empty;
                  
                    if (selectedTemplate.AllowedNullValues != null && selectedTemplate.AllowedNullValues.Contains(rawCellValue != null? rawCellValue.ToString(): string.Empty))
                    {
                        newPreviewSurveyRow[colMapping.Variable.Key] =
                            _templatePreviewVerification.ValidateCellData(string.Empty, colMapping.Variable.Key);
                    }
                    else
                    {
                        object cellValueObj = rawCellValue;
                        if (
                            !(colMapping.Variable.Key == TemplateConstant.DateTimeVariableName ||
                              colMapping.Variable.Key == TemplateConstant.DateVariableName ||
                              colMapping.Variable.Key == TemplateConstant.TimeVariableName || colMapping.Unit == defaultUnit ||
                              string.IsNullOrEmpty(defaultUnit)))
                        {
                            ConvertDataByUnitSystem(colMapping, selectedTemplate.UnitSystem, defaultUnit, ref cellValueObj);
                        }

                        VerifyOptionListData(colMapping.Variable.Key, ref cellValueObj);

                        if (colMapping.Variable.Key == TemplateConstant.Run)
                            FormatRunNumberColumnValues(ref cellValueObj);

                        if (GetNumericVariables().Contains(colMapping.Variable.Key) && colMapping.IsUsableColumn &&
                            !colMapping.Conversion.Equals(TemplateConstant.DefaultConversion))
                        {
                            EvaluateExpression(colMapping.Conversion, colMapping.Variable.Key, ref cellValueObj);
                        }

                        if (Formats.ContainsKey(colMapping.Variable.Key))
                        {
                            var resultValue = FormatResultValueByPrecision(defaultUnit, ref cellValueObj,
                                Formats[colMapping.Variable.Key]);
                            cellValueObj = resultValue;
                        }
                        newPreviewSurveyRow[colMapping.Variable.Key] =
                            _templatePreviewVerification.ValidateCellData(cellValueObj, colMapping.Variable.Key);
                    }
                }
            }
            HandleDateTimeVariable(selectedTemplate, dr, newPreviewSurveyRow);
            //Kiran
            //QcCheckForInclinationAndLongCollarAzimuth(selectedTemplate, newPreviewSurveyRow);
        }

        private object FormatResultValueByPrecision(string currentUnitName, ref object resultValue, object unitSystem)
        {
            double value = 0;

            string result = resultValue.ToString();

            if (!double.TryParse(result, out value))
            {
                return result;
            }

            var formatType =
                FormatHelper.GetPrecision((FormatType)Enum.Parse(typeof(FormatType), unitSystem.ToString()));
            int precision;
            if (formatType.Formats.FirstOrDefault(format => format.UnitName == currentUnitName) != null)
            {
                precision = formatType.Formats.FirstOrDefault(format => format.UnitName == currentUnitName).Precision;
                resultValue = FormatHelper.GetRoundValueByPrecision(double.Parse(result), precision);
            }
            else
            {
                precision = formatType.Formats.FirstOrDefault().Precision;
                resultValue = FormatHelper.GetRoundValueByPrecision(double.Parse(result), precision);
            }
            return double.Parse(result).ToString("F" + precision);
        }

        private void AddColumnsInPreviewSurveyDataTable(DataTable previewData,
            ImportTemplateConfiguration selectedTemplate, DataTable previewSurveyDataTable)
        {
            foreach (ImportTemplateColumnMapping colMapping in selectedTemplate.MappingConfigurations)
            {
                if (colMapping.IsUsableColumn &&
                    !(colMapping.Variable.Key == TemplateConstant.DateVariableName ||
                      colMapping.Variable.Key == TemplateConstant.TimeVariableName))
                {
                    previewSurveyDataTable.Columns.Add(colMapping.Variable.Key);
                    previewSurveyDataTable.Columns[colMapping.Variable.Key].DataType = typeof(PreviewCellModel);
                    string headerDisplayValue = GetDefaultUnitHeaderDisplayValue(colMapping, selectedTemplate.UnitSystem);
                    if (!string.IsNullOrEmpty(headerDisplayValue))
                        _columnHeaderDictionary.Add(colMapping.Variable.Key, headerDisplayValue);
                }
            }
            if (!previewSurveyDataTable.Columns.Contains(TemplateConstant.DateTimeVariableName))
            {
                previewSurveyDataTable.Columns.Add(TemplateConstant.DateTimeVariableName);
                previewSurveyDataTable.Columns[TemplateConstant.DateTimeVariableName].DataType =
                    typeof(PreviewCellModel);
                if (previewSurveyDataTable.Columns.Count > 1)
                    previewSurveyDataTable.Columns[TemplateConstant.DateTimeVariableName].SetOrdinal(1);
            }
            if (previewData.Columns.Contains(TemplateConstant.RowSelectionColumn))
            {
                System.Data.DataColumn rowSelectionDataColumn =
                    new System.Data.DataColumn(TemplateConstant.RowSelectionColumn, typeof(bool));
                rowSelectionDataColumn.DefaultValue = true;
                previewSurveyDataTable.Columns.Add(rowSelectionDataColumn);
                rowSelectionDataColumn.SetOrdinal(0);
            }
        }

        private void HandleDateTimeVariable(ImportTemplateConfiguration selectedTemplate, DataRow dr,
            DataRow newPreviewSurveyRow)
        {
            if (CheckIfVariableMapped(selectedTemplate, TemplateConstant.DateTimeVariableName))
            {
                PreviewCellModel newCell = new PreviewCellModel();
                ImportTemplateColumnMapping dateColMapping =
                    selectedTemplate.MappingConfigurations.First(
                        x => x.Variable.Key == TemplateConstant.DateTimeVariableName);
                newCell.CellValue = dr[dateColMapping.ExcelVariable];

                if (newCell.CellValue != null && selectedTemplate.AllowedNullValues != null && selectedTemplate.AllowedNullValues.Contains(newCell.CellValue.ToString()))
                {
                    newCell.CellValue = "";
                }

                if (!IsDateTimeFormatted(newCell.CellValue))
                    newCell.CellValue = GetDateTimeFromString(newCell.CellValue.ToString(),
                        dateColMapping.Unit);
                else
                    newCell.CellValue = Convert.ToDateTime(newCell.CellValue).ToString(MaxSurveyConstants.DefaultDateTimeFormat);

                newPreviewSurveyRow[TemplateConstant.DateTimeVariableName] = newCell;
            }
            else
            {
                CheckAndMergeDateAndTime(selectedTemplate, dr, newPreviewSurveyRow);
            }
            newPreviewSurveyRow[TemplateConstant.DateTimeVariableName] =
                _templatePreviewVerification.ValidateCellData(
                    ((PreviewCellModel)newPreviewSurveyRow[TemplateConstant.DateTimeVariableName]).CellValue,
                    TemplateConstant.DateTimeVariableName);
        }

        private bool IsDateTimeFormatted(object cellValue)
        {
            return cellValue != null && cellValue is DateTime;
        }

        private bool IsDoubleFormatted(object cellValue)
        {
            if (cellValue != null)
            {
                if (cellValue is double)
                    return true;
                else if (cellValue is string)
                {
                    double tempValue = 0.0;
                    if (double.TryParse((string)cellValue, out tempValue))
                        return true;
                }
            }
            return false;
        }

        private bool CheckQCCheckInclination(ImportTemplateConfiguration selectedTemplate)
        {
            var checkInclination = CheckMappingExistedByVariables(selectedTemplate, new string[]
            {
                SurveyVariableConstant.MwdInclinationName,
                SurveyVariableConstant.GxName, SurveyVariableConstant.GyName, SurveyVariableConstant.GzName
            });

            return checkInclination;
        }

        private bool CheckQCCheckAzimuth(ImportTemplateConfiguration selectedTemplate)
        {
            var checkAzimuth = CheckMappingExistedByVariables(selectedTemplate, new string[]
            {
                SurveyVariableConstant.MwdLongCollarName,
                SurveyVariableConstant.GxName, SurveyVariableConstant.GyName, SurveyVariableConstant.GzName,
                SurveyVariableConstant.BxName, SurveyVariableConstant.ByName, SurveyVariableConstant.BzName
            });

            return checkAzimuth;
        }


        private void CheckAndMergeDateAndTime(ImportTemplateConfiguration selectedTemplate, DataRow dr,
            DataRow newPreviewSurveyRow)
        {
            PreviewCellModel newCell = new PreviewCellModel();
            if (CheckIfVariableMapped(selectedTemplate, TemplateConstant.DateVariableName) &&
                CheckIfVariableMapped(selectedTemplate, TemplateConstant.TimeVariableName))
            {
                object cellDateTimeObj = new object();
                MergeDateTimeValues(selectedTemplate, dr, ref cellDateTimeObj);
                newCell.CellValue = cellDateTimeObj;
                newPreviewSurveyRow[TemplateConstant.DateTimeVariableName] = newCell;
            }
            else
            {
                newCell.CellValue = TemplateConstant.DefaultDateTimeValue;
            }
            newPreviewSurveyRow[TemplateConstant.DateTimeVariableName] = newCell;
        }


        private bool CheckIfVariableMapped(ImportTemplateConfiguration selectedTemplate, string variableName)
        {
            return selectedTemplate.MappingConfigurations.Any(x => x.Variable.Key == variableName && x.IsUsableColumn);
        }

        public bool ValidateMandatoryVariableMappings(ref List<string> errors,
            ImportTemplateConfiguration templateConfig, bool IsPreview = false)
        {
            List<string> mandatoryList = IsIfsTemplate ? _ifsMandatoryMappingList : _mandatoryMappingList;
            foreach (var reqVariable in mandatoryList)
            {
                if (
                    !(templateConfig.MappingConfigurations.Any(
                        x => x.Variable.Key != null && x.Variable.Key == reqVariable && x.IsUsableColumn)))
                {
                    errors.Add(reqVariable + " is missing or is not mapped.");
                }
            }

            // IFS templates do not require a Run mapping.
            if (!IsIfsTemplate)
            {
                bool isRunMapped =
                    templateConfig.MappingConfigurations.Any(
                        x => x.Variable.Key != null && x.Variable.Key == TemplateConstant.Run && x.IsUsableColumn);

                if (IsPreview && !isRunMapped && string.IsNullOrEmpty(templateConfig.RunNumber) && templateConfig.RunOption == RunOption.Static)
                {
                    errors.Add(TemplateConstant.Run + " is missing or not mapped properly");
                }
            }

            return errors.Count == 0;
        }

        public List<TemplateKeyValuePair<string, string>> GetMappingVariables()
        {
            List<TemplateKeyValuePair<string, string>> mappingVariables =
                mappingVariables = _unitSystem.GetVariableInformation().ToList();
            mappingVariables.Insert(0,
                new TemplateKeyValuePair<string, string>() { Key = string.Empty, Value = string.Empty });
            return mappingVariables;
        }

        public IList<string> GetNumericVariables()
        {
            //This method need to be refactored,Converter has to be written to check if it is numeric type

            List<string> mappingVariables = new List<string>();
            mappingVariables.Add("Gx Raw");
            mappingVariables.Add("Gy Raw");
            mappingVariables.Add("Gz Raw");
            mappingVariables.Add("Bx Raw");
            mappingVariables.Add("By Raw");
            mappingVariables.Add("Bz Raw");
            return mappingVariables;
        }

        private void VerifyIfNewSurvey(System.Data.DataTable previewSurveyDataTable, Well currentWell,
            ImportTemplateConfiguration selectedTemplate)
        {
            AddIsNewColumnForPreview(ref previewSurveyDataTable, TemplateConstant.Yes);
            foreach (Run run in currentWell.Runs)
            {
                List<DataRow> importSurveyswithRun = GetRowListOfMatchingRuns(previewSurveyDataTable, run);
                List<RawSurvey> serverSurveys = null;
                if (run != null)
                    serverSurveys = run.GetAllRawSurveys();
                CompareSurveys(importSurveyswithRun, serverSurveys, selectedTemplate);
            }
        }

        public List<string> ValidateDuplicateColumns(ImportTemplateConfiguration templateConfig)
        {
            Console.WriteLine("PreviewHelperService::ValidateDuplicateColumns()::fetching the list of duplicate items::");

            var duplicateList =
                templateConfig.MappingConfigurations.Where(x => x.IsUsableColumn == true)
                    .ToList()
                    .GroupBy(n => n.Variable.Key)
                    .Where(g => g.Count() > 1 && g.Key != null)
                    .Select(y => y.Key)
                    .ToList();

            if (templateConfig.MappingConfigurations.Any(
                    x =>
                        x.Variable.Key != null && x.Variable.Key == TemplateConstant.DateTimeVariableName &&
                        x.IsUsableColumn)
                &&
                (templateConfig.MappingConfigurations.Any(
                    x =>
                        x.Variable.Key != null && x.Variable.Key == TemplateConstant.DateVariableName &&
                        x.IsUsableColumn)))
            {
                duplicateList.Add(TemplateConstant.DateTimeVariableName);
                duplicateList.Remove(TemplateConstant.DateVariableName);
            }

            if (templateConfig.MappingConfigurations.Any(
                    x =>
                        x.Variable.Key != null && x.Variable.Key == TemplateConstant.DateTimeVariableName &&
                        x.IsUsableColumn)
                &&
                (templateConfig.MappingConfigurations.Any(
                    x =>
                        x.Variable.Key != null && x.Variable.Key == TemplateConstant.TimeVariableName &&
                        x.IsUsableColumn)))
            {
                duplicateList.Add(TemplateConstant.DateTimeVariableName);
                duplicateList.Remove(TemplateConstant.TimeVariableName);
            }

            Console.WriteLine("PreviewHelperService::ValidateDuplicateColumns()::distinct dupList::"+ duplicateList.Distinct().ToList());

            return duplicateList.Distinct().ToList();
        }

        public bool ValidateDateTime(ImportTemplateConfiguration templateConfig, IMessageService messageService)
        {
            if ((templateConfig.MappingConfigurations.Any(
                     x =>
                         x.Variable.Key != null && x.Variable.Key == TemplateConstant.DateVariableName &&
                         x.IsUsableColumn)
                 &&
                 (!(templateConfig.MappingConfigurations.Any(
                     x =>
                         x.Variable.Key != null && x.Variable.Key == TemplateConstant.TimeVariableName &&
                         x.IsUsableColumn)))))
            {
                messageService.Show("Date is mapped,Time is not mapped", MessageType.Warning);
                return false;
            }

            if ((templateConfig.MappingConfigurations.Any(
                     x =>
                         x.Variable.Key != null && x.Variable.Key == TemplateConstant.TimeVariableName &&
                         x.IsUsableColumn)
                 &&
                 (!(templateConfig.MappingConfigurations.Any(
                     x =>
                         x.Variable.Key != null && x.Variable.Key == TemplateConstant.DateVariableName &&
                         x.IsUsableColumn)))))
            {
                messageService.Show("Time is mapped,Date is not mapped", MessageType.Warning);
                return false;
            }
            Console.WriteLine("PreviewHelperService::ValidateDateTime()::returning true");
            return true;
        }

        private List<DataRow> GetRowListOfMatchingRuns(DataTable previewData, Run run)
        {
            List<DataRow> rowList = new List<DataRow>();
            foreach (DataRow dr in previewData.Rows)
            {
                string rowRunNumber = ((PreviewCellModel)dr[TemplateConstant.Run]).CellValue?.ToString();
                if (rowRunNumber != null && rowRunNumber.Equals(run.RunNumber))
                {
                    rowList.Add(dr);
                }
            }
            return rowList;
        }


        private void AddColumnForDefaultVariables(DataTable tempPreviewData,
            ImportTemplateConfiguration selectedImportTemplate, Well currentWell)
        {
            bool isOrphan = false;

            bool enabledMapped =
                selectedImportTemplate.MappingConfigurations.Any(
                    item => item.Variable.Key == TemplateConstant.Enabled && item.IsUsableColumn);

            bool runMapped =
                selectedImportTemplate.MappingConfigurations.Any(
                    item => item.Variable.Key == TemplateConstant.Run && item.IsUsableColumn);
            if (!runMapped)
            {
                //AddColumnForVariables(tempPreviewData, TemplateConstant.Run, "", tempPreviewData.Columns.Count - 1);
                tempPreviewData.Columns.Add(new DataColumn(TemplateConstant.Run, typeof(PreviewCellModel)));
                tempPreviewData.Columns[TemplateConstant.Run].SetOrdinal(tempPreviewData.Columns.Count - 1);
                foreach (DataRow row in tempPreviewData.Rows)
                {
                    if (selectedImportTemplate.RunOption == RunOption.Static)
                    {
                        row[TemplateConstant.Run] = new PreviewCellModel()
                        {
                            CellValue = FormatRunNumber(selectedImportTemplate.RunNumber)
                        };
                    }
                    else if (selectedImportTemplate.RunOption == RunOption.Depth)
                    {
                        double rowDepth = Convert.ToDouble(((PreviewCellModel)row[TemplateConstant.Depth]).CellValue);
                        Run surveyRun =
                            currentWell.Runs.FirstOrDefault(Run => Run.StartDepth <= rowDepth && Run.EndDepth > rowDepth && Run.RunNumber != Constants.OrphanRunNumber && Run.RunNumber != Constants.DefaultPlanRunNumber);
                        if (surveyRun != null)
                        {
                            row[TemplateConstant.Run] = new PreviewCellModel() { CellValue = surveyRun.RunNumber };
                        }
                        else  //Create Orphan Run
                        {
                            isOrphan = true;
                            row[TemplateConstant.Run] = new PreviewCellModel() { CellValue = Constants.OrphanRunNumber };
                            if (enabledMapped)
                                row[TemplateConstant.Enabled] = new PreviewCellModel() { CellValue = Constants.OrphanRunEnabledStatus };
                        }                  
                    }
                    else if (selectedImportTemplate.RunOption == RunOption.Time)
                    {
                        DateTime rowDataTime =
                            Convert.ToDateTime(((PreviewCellModel)row[TemplateConstant.DateTimeVariableName]).CellValue);
                        Run surveyRun =
                            currentWell.Runs.FirstOrDefault(
                                Run => Run.StartTime <= rowDataTime && Run.EndTime > rowDataTime && Run.RunNumber != Constants.OrphanRunNumber && Run.RunNumber != Constants.DefaultPlanRunNumber);
                        if (surveyRun != null)
                        {
                            row[TemplateConstant.Run] = new PreviewCellModel() { CellValue = surveyRun.RunNumber };
                        }
                        else //Create Orphan Run
                        {
                            isOrphan = true;
                            row[TemplateConstant.Run] = new PreviewCellModel() { CellValue = Constants.OrphanRunNumber };
                            if (enabledMapped)
                                row[TemplateConstant.Enabled] = new PreviewCellModel() { CellValue = Constants.OrphanRunEnabledStatus };
                        }
                    }
                    else if (selectedImportTemplate.RunOption == RunOption.LastRun)
                    {
                        row[TemplateConstant.Run] = new PreviewCellModel()
                        {
                            CellValue = currentWell.Runs.Last().RunNumber
                        };
                    }

                }
            }

            if (!enabledMapped)
            {
                if (!isOrphan)
                {
                    AddColumnForVariables(tempPreviewData, TemplateConstant.Enabled, "TRUE",
                        tempPreviewData.Columns.Count - 1);
                }
                else
                {
                    AddColumnForVariables(tempPreviewData, TemplateConstant.Enabled, Constants.OrphanRunEnabledStatus,
                        tempPreviewData.Columns.Count - 1);
                }
            }

            bool serialNumberMapped =
                selectedImportTemplate.MappingConfigurations.Any(
                    item => item.Variable.Key == TemplateConstant.SerialNumber && item.IsUsableColumn);

            if (!serialNumberMapped)
            {
                tempPreviewData.Columns.Add(new DataColumn(TemplateConstant.SerialNumber, typeof(PreviewCellModel)));
                tempPreviewData.Columns[TemplateConstant.SerialNumber].SetOrdinal(tempPreviewData.Columns.Count - 1);
                foreach (DataRow row in tempPreviewData.Rows)
                {
                    if (selectedImportTemplate.RunOption == RunOption.Static)
                    {
                        row[TemplateConstant.SerialNumber] = new PreviewCellModel()
                        {
                            CellValue = selectedImportTemplate.SerialNumber
                        };
                    }
                    else if (selectedImportTemplate.RunOption == RunOption.Depth)
                    {
                        double rowDepth = Convert.ToDouble(((PreviewCellModel)row[TemplateConstant.Depth]).CellValue);
                        Run surveyRun =
                            currentWell.Runs.FirstOrDefault(Run => Run.StartDepth <= rowDepth && Run.EndDepth > rowDepth && Run.RunNumber != Constants.OrphanRunNumber && Run.RunNumber != Constants.DefaultPlanRunNumber);
                        if (surveyRun != null)
                        {
                            row[TemplateConstant.SerialNumber] = new PreviewCellModel()
                            {
                                CellValue = surveyRun.SerialNumber
                            };
                        }
                        else //For Orphan Run
                        {
                            row[TemplateConstant.SerialNumber] = new PreviewCellModel()
                            {
                                CellValue = Constants.OrphanRunSerialNumber
                            };
                        }
                    }
                    else if (selectedImportTemplate.RunOption == RunOption.Time)
                    {
                        DateTime rowDataTime =
                            Convert.ToDateTime(((PreviewCellModel)row[TemplateConstant.DateTimeVariableName]).CellValue);
                        Run surveyRun =
                            currentWell.Runs.FirstOrDefault(
                                Run => Run.StartTime <= rowDataTime && Run.EndTime > rowDataTime && Run.RunNumber != Constants.OrphanRunNumber && Run.RunNumber != Constants.DefaultPlanRunNumber);
                        if (surveyRun != null)
                        {
                            row[TemplateConstant.SerialNumber] = new PreviewCellModel()
                            {
                                CellValue = surveyRun.SerialNumber
                            };
                        }
                        else //For Orphan Run
                        {
                            row[TemplateConstant.SerialNumber] = new PreviewCellModel()
                            {
                                CellValue = Constants.OrphanRunSerialNumber
                            };
                        }
                    }
                    else if (selectedImportTemplate.RunOption == RunOption.LastRun)
                    {
                        row[TemplateConstant.SerialNumber] = new PreviewCellModel()
                        {
                            CellValue = currentWell.Runs.Last().SerialNumber
                        };
                    }
                }
            }



            bool azimuthTypeMapped =
                selectedImportTemplate.MappingConfigurations.Any(
                    item => item.Variable.Key == TemplateConstant.AzimuthType && item.IsUsableColumn);
            if (!azimuthTypeMapped)
            {
                AddColumnForVariables(tempPreviewData, TemplateConstant.AzimuthType,
                    selectedImportTemplate.AzimuthType.ToString(), tempPreviewData.Columns.Count - 1);
            }            

            bool pumpStatusMapped =
                selectedImportTemplate.MappingConfigurations.Any(
                    item => item.Variable.Key == TemplateConstant.PumpStatus && item.IsUsableColumn);
            if (!pumpStatusMapped)
            {
                AddColumnForVariables(tempPreviewData, TemplateConstant.PumpStatus, "NA",
                    tempPreviewData.Columns.Count - 1);
            }
        }

        private void QcCheckForInclinationAndLongCollarAzimuth(ImportTemplateConfiguration selectedTemplate, DataRow row, Well currentWell)
        {
            Run rowRun = currentWell.Runs.FirstOrDefault(run => run.RunNumber.Equals(FormatRunNumber(((PreviewCellModel)row[TemplateConstant.Run]).CellValue?.ToString())) && run.State != State.Deleted);
            if (rowRun == null) rowRun = new Run();

            bool canPerformQCInclination = CheckQCCheckInclination(selectedTemplate);
            bool canPerformQCAzimuth = CheckQCCheckAzimuth(selectedTemplate);
            if (!canPerformQCInclination && !canPerformQCAzimuth)
                return;
            var gx = ConvertRowDataToDefaultUnit(row, SurveyVariableConstant.GxName, selectedTemplate);
            var gy = ConvertRowDataToDefaultUnit(row, SurveyVariableConstant.GyName, selectedTemplate);
            var gz = ConvertRowDataToDefaultUnit(row, SurveyVariableConstant.GzName, selectedTemplate);
            if (canPerformQCInclination)
                CheckInclinationWithMwdInc(selectedTemplate, row, gx, gy, gz, rowRun);
            if (canPerformQCAzimuth)
                CheckLongCollarAzimuthWithMwdLc(selectedTemplate, row, gx, gy, gz, rowRun);

        }

        private void CheckLongCollarAzimuthWithMwdLc(ImportTemplateConfiguration selectedTemplate, DataRow row,
            double gx, double gy, double gz, Run run)
        {
            //Do not perform tolerence verification if the cell already has other errors
            if (!((PreviewCellModel)row[TemplateConstant.MWDLC]).HasError)
            {
                var azimuth = ConvertRowDataToDefaultUnit(row, SurveyVariableConstant.MwdLongCollarName,
                    selectedTemplate);
                var bx = ConvertRowDataToDefaultUnit(row, SurveyVariableConstant.BxName, selectedTemplate);
                var by = ConvertRowDataToDefaultUnit(row, SurveyVariableConstant.ByName, selectedTemplate);
                var bz = ConvertRowDataToDefaultUnit(row, SurveyVariableConstant.BzName, selectedTemplate);

                var survey = new RawSurvey { Bx = bx, By = by, Bz = bz, Gx = gx, Gy = gy, Gz = gz };
                var result = CalculateLongCollarAzimuth(survey, selectedTemplate.TotalCorrection);
                var toleranceResult = Math.Abs(result - azimuth);
                if (run.AzimuthLongCollarTolerance < toleranceResult)
                {
                    string toolTipMessage =
                        string.Format(
                            "The calculated value is {0}, the difference is {1} which is greater than tolerance {2}",
                            result.ToString("N2"), toleranceResult.ToString("N2"),
                            run.AzimuthLongCollarTolerance.ToString("N2"));
                    ((PreviewCellModel)row[TemplateConstant.MWDLC]).CellToolTip = toolTipMessage;
                    ((PreviewCellModel)row[TemplateConstant.MWDLC]).CellForeground =
                        _templatePreviewVerification.GetOutRangeForegroundColor();
                    ((PreviewCellModel)row[TemplateConstant.MWDLC]).CellBackground =
                        _templatePreviewVerification.GetOutRangeBackgroundColor();
                }
            }
        }

        private void CheckInclinationWithMwdInc(ImportTemplateConfiguration selectedTemplate, DataRow row, double gx,
            double gy, double gz, Run run)
        {
            //Do not perform tolerence verification if the cell already has other errors
            if (!((PreviewCellModel)row[TemplateConstant.MWDInc]).HasError)
            {
                var inclination = ConvertRowDataToDefaultUnit(row, SurveyVariableConstant.MwdInclinationName,
                    selectedTemplate);
                var result = _rawService.CalculateInclination(gx, gy, gz).GxyzInclination;
                var toleranceResult = Math.Abs(result - inclination);

                if (run.InclinationTolerance < toleranceResult)
                {
                    string toolTipMessage =
                        string.Format(
                            "The calculated value is {0}, the difference is {1} which is greater than tolerance {2}",
                            result.ToString("N2"), toleranceResult.ToString("N2"),
                            run.InclinationTolerance.ToString("N2"));
                    ((PreviewCellModel)row[TemplateConstant.MWDInc]).CellToolTip = toolTipMessage;
                    ((PreviewCellModel)row[TemplateConstant.MWDInc]).CellForeground =
                        _templatePreviewVerification.GetOutRangeForegroundColor();
                    ((PreviewCellModel)row[TemplateConstant.MWDInc]).CellBackground =
                        _templatePreviewVerification.GetOutRangeBackgroundColor();
                }
            }
        }

        private double CalculateLongCollarAzimuth(RawSurvey survey, double totalCorrection)
        {
            var parameter = new MFMInputParameter
            {
                ReferenceSurvey = TypeConverter.DynamicMap<Survey>(survey),
                Survey = TypeConverter.DynamicMap<Survey>(survey),
                BTotal = 1,
                Dip = 1,
                Declination = 1,
                Inclination = 1,
                ReferenceInclination = 1,
                TotalCorrection = totalCorrection
            };
            var result = _mfmService.Calculate(parameter);
            return result.LongCollarAzimuth;
        }

        private double ConvertRowDataToDefaultUnit(DataRow dataRow, string variable,
            ImportTemplateConfiguration selectedTemplate)
        {
            var item =
                selectedTemplate.MappingConfigurations.Where(x => x.Variable.Value == variable && x.IsUsableColumn)
                    .FirstOrDefault();
            var parsed = ConvertRowData(dataRow[item.Variable.Key]);
            var variableDefaultUnit = _unitSystem.GetDefaultUnitByVariable(item.Variable.Value, true);
            var currentUnit = _unitSystem.GetDefaultUnitByVariable(item.Variable.Value, selectedTemplate.UnitSystem,
                true);
            if (currentUnit == variableDefaultUnit) return parsed;
            return _unitSystem.Convert(item.Variable.Value, currentUnit, parsed, variableDefaultUnit);
        }

        private double ConvertRowData(object data)
        {
            object cellValue = ((PreviewCellModel)data).CellValue;
            var value = cellValue ?? string.Empty;
            double parsed;
            double.TryParse(value.ToString(), out parsed);
            return parsed;
        }

        private bool CheckMappingExistedByVariables(ImportTemplateConfiguration selectedTemplate, string[] variables)
        {
            foreach (var item in variables)
            {
                if (FindMappingByVariable(selectedTemplate, item) == null) return false;
            }
            return true;
        }

        private ImportTemplateColumnMapping FindMappingByVariable(ImportTemplateConfiguration selectedTemplate,
            string variable)
        {
            return selectedTemplate.MappingConfigurations.FirstOrDefault(item => item.IsUsableColumn
                                                                                 && item.Variable.Value == variable);
        }

        private void ConvertDataByUnitSystem(ImportTemplateColumnMapping item, string currentUnitSystem,
            string defaultUnit, ref object cellvalue)
        {
            double parsed;
            if (double.TryParse(cellvalue.ToString(), out parsed))
                cellvalue = _unitSystem.Convert(item.Variable.Value, item.Unit, parsed, defaultUnit);
        }

        private string GetDefaultUnit(ImportTemplateColumnMapping item, string currentUnitSystem)
        {
            if (item.AvaibleUnits.Count() < 2)
            {
                return item.AvaibleUnits.First();
            }
            return _unitSystem.GetDefaultUnitByVariable(item.Variable.Value, currentUnitSystem, true);
        }

        private string GetDefaultUnitHeaderDisplayValue(ImportTemplateColumnMapping item, string currentUnitSystem)
        {
            return _unitSystem.GetDefaultUnitHeaderDisplayValueByVariable(item.Variable.Value, currentUnitSystem, true);
        }

        private void FormatRunNumberColumnValues(ref object cellValue)
        {
            cellValue = FormatRunNumber(cellValue.ToString());
        }

        private string FormatRunNumber(string runNumber)
        {
            if (string.IsNullOrWhiteSpace(runNumber))
                return runNumber;
            if (runNumber.Length >= 4)
                return runNumber;
            int realRunNumber;
            if (int.TryParse(runNumber, out realRunNumber))
                runNumber = string.Format("{0:D4}", realRunNumber);
            return runNumber;
        }

        private void AddIsNewColumnForPreview(ref DataTable previewSurveyDataTable, string defaultCellValue)
        {
            System.Data.DataColumn isNewDataColumn = new System.Data.DataColumn(TemplateConstant.IsNewColumn,
                typeof(PreviewCellModel));
            previewSurveyDataTable.Columns.Add(isNewDataColumn);
            isNewDataColumn.SetOrdinal(0); // adding New or old surevey column to first position
            foreach (DataRow dr in previewSurveyDataTable.Rows)
            {
                PreviewCellModel cellModel = new PreviewCellModel();
                dr[TemplateConstant.IsNewColumn] = cellModel;
                cellModel.CellValue = defaultCellValue;
            }
        }


        private void CompareSurveys(List<DataRow> importSurveyswithRun, List<RawSurvey> serverSurveys,
            ImportTemplateConfiguration selectedTemplate)
        {
            foreach (var survey in importSurveyswithRun)
            {
                if (serverSurveys == null || serverSurveys.Count == 0)
                    ((PreviewCellModel)survey[TemplateConstant.IsNewColumn]).CellValue = TemplateConstant.Yes;
                else if (((PreviewCellModel)survey[TemplateConstant.IsNewColumn]).CellValue.ToString() !=
                         TemplateConstant.No)
                    ((PreviewCellModel)survey[TemplateConstant.IsNewColumn]).CellValue =
                        serverSurveys.Exists(o => CompareAndUpdate(o, survey, selectedTemplate))
                            ? TemplateConstant.No
                            : TemplateConstant.Yes;
            }
        }

        private bool CompareAndUpdate(RawSurvey dbsurvey, DataRow importingSurveyRow,
            ImportTemplateConfiguration selectedTemplate)
        {
            try
            {
                var importedDepth = ConvertRowDataToDefaultUnit(importingSurveyRow, SurveyVariableConstant.DepthName,
                    selectedTemplate);
                var importedGx = ConvertRowDataToDefaultUnit(importingSurveyRow, SurveyVariableConstant.GxName,
                    selectedTemplate);
                var importedGy = ConvertRowDataToDefaultUnit(importingSurveyRow, SurveyVariableConstant.GyName,
                    selectedTemplate);
                var importedGz = ConvertRowDataToDefaultUnit(importingSurveyRow, SurveyVariableConstant.GzName,
                    selectedTemplate);
                var importedBx = ConvertRowDataToDefaultUnit(importingSurveyRow, SurveyVariableConstant.BxName,
                    selectedTemplate);
                var importedBy = ConvertRowDataToDefaultUnit(importingSurveyRow, SurveyVariableConstant.ByName,
                    selectedTemplate);
                var importedBz = ConvertRowDataToDefaultUnit(importingSurveyRow, SurveyVariableConstant.BzName,
                    selectedTemplate);
                bool time = DateTime.Equals(dbsurvey.DateTime,
                    Convert.ToDateTime(
                        ((PreviewCellModel)importingSurveyRow[TemplateConstant.DateTimeVariableName]).CellValue));
                bool depth = Convert.ToDouble(dbsurvey.Depth).CompareDoubleWithAccumulatedError(importedDepth);
                bool gs =
                    GetValue(dbsurvey.Gx + dbsurvey.Gy + dbsurvey.Gz)
                        .CompareDoubleWithAccumulatedError(importedGx + importedGy + importedGz);
                bool bs =
                    GetValue(dbsurvey.Bx + dbsurvey.By + dbsurvey.Bz)
                        .CompareDoubleWithAccumulatedError(importedBx + importedBy + importedBz);
                if (depth && gs && bs && time) // If true then the survey is not new
                {
                    CompareImportSurveyWithOriginalSurvey(dbsurvey, importingSurveyRow, selectedTemplate);
                }
                return depth && gs && bs && time;
            }
            catch
            {
                return false;
            }
        }

        //variables that need to be convert into default unit
        private static readonly string[] VariablesForConvertion = new string[]
        {
            SurveyVariableConstant.MwdLongCollarName,
            SurveyVariableConstant.MwdInclinationName, SurveyVariableConstant.DepthName,
            SurveyVariableConstant.TemperatureName,
            SurveyVariableConstant.GxName, SurveyVariableConstant.GyName, SurveyVariableConstant.GzName,
            SurveyVariableConstant.BxName, SurveyVariableConstant.ByName, SurveyVariableConstant.BzName
        };

        private void CompareImportSurveyWithOriginalSurvey(RawSurvey originalSurvey, DataRow importingSurveyRow,
            ImportTemplateConfiguration selectedTemplate)
        {
            foreach (DataColumn col in importingSurveyRow.Table.Columns)
            {
                var mapping =
                    selectedTemplate.MappingConfigurations.Where(
                        x =>
                            x.Variable.Key == col.ColumnName && x.IsUsableColumn &&
                            !string.IsNullOrEmpty(x.Variable.Key)).FirstOrDefault();
                if (mapping != null && !((PreviewCellModel)importingSurveyRow[col]).HasError)
                {
                    Type cellValueInOriginalsDataType = null;
                    object cellValueInOriginals = null;
                    if (!string.IsNullOrEmpty(mapping.Variable.Value) &&
                        mapping.Variable.Key != TemplateConstant.SerialNumber)
                    {
                        cellValueInOriginals = GetPropertyValue(mapping.Variable.Value, originalSurvey,
                            ref cellValueInOriginalsDataType);
                    }
                    else if (!string.IsNullOrEmpty(mapping.Variable.Value) &&
                             mapping.Variable.Key == TemplateConstant.SerialNumber)
                    {
                        cellValueInOriginals = originalSurvey.Run.SerialNumber;
                        cellValueInOriginalsDataType = typeof(string);
                    }

                    if (!(cellValueInOriginals is Run))
                    {
                        object cellvalueInImportData = null;
                        var isConverted = false;
                        if (cellValueInOriginalsDataType.BaseType.Name.Equals("Enum", StringComparison.OrdinalIgnoreCase))
                        {
                            try
                            {
                                cellvalueInImportData = Enum.Parse(cellValueInOriginalsDataType,
                                    ((PreviewCellModel)importingSurveyRow[mapping.Variable.Key]).CellValue.ToString());
                            }
                            catch
                            {
                                //If we can't convert the value the cell will already be in red so no need to show value change color
                                cellvalueInImportData = null;
                            }
                        }
                        else
                        {
                            try
                            {
                                if (VariablesForConvertion.Contains(mapping.Variable.Value))
                                {
                                    isConverted = true;
                                    cellvalueInImportData = ConvertRowDataToDefaultUnit(importingSurveyRow,
                                        mapping.Variable.Value, selectedTemplate);
                                }
                                else
                                    cellvalueInImportData =
                                        Convert.ChangeType(
                                            ((PreviewCellModel)importingSurveyRow[mapping.Variable.Key]).CellValue,
                                            cellValueInOriginalsDataType);
                            }
                            catch
                            {
                                //If we can't convert the value the cell will already be in red so no need to show value change color
                                cellvalueInImportData = null;
                            }
                        }
                        if (cellvalueInImportData != null && cellValueInOriginals != null &&
                            !cellValueInOriginals.Equals(cellvalueInImportData))
                        {
                            if (isConverted &&
                                ((double)cellvalueInImportData).CompareDoubleWithAccumulatedError(
                                    (double)cellValueInOriginals)) continue;
                            string toolTip = string.Format(_templatePreviewVerification.GetChangedValueToolTip(),
                                cellValueInOriginals.ToString(),
                                ((PreviewCellModel)importingSurveyRow[mapping.Variable.Key]).CellValue.ToString());
                            ((PreviewCellModel)importingSurveyRow[mapping.Variable.Key]).CellBackground =
                                _templatePreviewVerification.GetChangedValueBackgroundColor();
                            ((PreviewCellModel)importingSurveyRow[mapping.Variable.Key]).CellForeground =
                                _templatePreviewVerification.GetChangedValueForegroundColor();
                            ;
                            ((PreviewCellModel)importingSurveyRow[mapping.Variable.Key]).CellToolTip = toolTip;
                        }
                    }
                }
            }
        }

        private object GetPropertyValue(string propertyName, RawSurvey dbsurvey, ref Type type)
        {
            PropertyInfo property = typeof(RawSurvey).GetProperty(propertyName);
            object obj = property.GetValue(dbsurvey);
            type = property.PropertyType;
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                type = type.GetGenericArguments()[0];
            }
            return obj;
        }

        private static double? GetValue(double? value)
        {
            return value == null ? value : Math.Round(value.Value, 8, MidpointRounding.AwayFromZero);
        }

        private void VerifyOptionListData(string columnName, ref object cellValue)
        {
            string cellData = cellValue.ToString();
            var variableOptions = _importOptions.ExcelAllowedOptions.Where((x => x.HeaderName == columnName));
            if (variableOptions.Count() > 0)
            {
                var item =
                    variableOptions.Where(
                        y => y.ListOptions.Select(x => x.ToUpper()).Contains(cellData.Trim().ToUpper()));
                if (item.Count() > 0)
                    cellValue = item.FirstOrDefault().OptionType;
            }
        }


        private void MergeDateTimeValues(ImportTemplateConfiguration selectedTemplate, DataRow row, ref object cellValue)
        {
            List<string> columnsToMerge = new List<string>()
            {
                TemplateConstant.DateVariableName,
                TemplateConstant.TimeVariableName
            };
            string newDateValue = string.Empty;
            string newDateUnit = string.Empty;
            foreach (string columnToMerge in columnsToMerge)
            {
                ImportTemplateColumnMapping item = FindMappingByVariable(selectedTemplate, columnToMerge);
                if (item!= null && row[item.ExcelVariable] != DBNull.Value)
                {
                    newDateValue += (IsDateTimeFormatted(row[item.ExcelVariable])
                                        ? GetDateOrTimeString(item, row)
                                        : row[item.ExcelVariable].ToString()) + " ";
                    newDateUnit += (IsDateTimeFormatted(row[item.ExcelVariable])
                                       ? GetDefaultFormat(columnToMerge)
                                       : item.Unit) + " ";
                }
            }
            cellValue = newDateValue.Trim();
            if (!IsDateTimeFormatted(cellValue))
                cellValue = GetDateTimeFromString(newDateValue.Trim(), newDateUnit.Trim());
        }

        private string GetDefaultFormat(string columnToMerge)
        {
            if (columnToMerge == TemplateConstant.DateVariableName)
                return MaxSurveyConstants.DefaultDatePattern;
            else
                return MaxSurveyConstants.DefaultTimePattern;
        }

        private string GetDateOrTimeString(ImportTemplateColumnMapping item, DataRow row)
        {
            if (item.Variable.Key == TemplateConstant.DateVariableName && row[item.ExcelVariable] != null)
            {
                string[] splittedDate = row[item.ExcelVariable].ToString().Split();
                return splittedDate[0];
            }
            else if (item.Variable.Key == TemplateConstant.TimeVariableName && row[item.ExcelVariable] != null)
            {
                string[] splittedDate = row[item.ExcelVariable].ToString().Split();
                if (splittedDate.Count() == 2)
                    return splittedDate[1];
                else if (splittedDate.Count() > 2)
                    return splittedDate[1] + " " + splittedDate[2];
                else
                    return row[item.ExcelVariable].ToString();
            }
            return string.Empty;
        }


        /// <summary>
        /// This method format the datetime to the Maxsurvey date format.
        /// </summary>
        /// <param name="dateTimeValue"></param>
        /// <param name="dateTimeFormat"></param>
        /// <returns></returns>
        private string GetDateTimeFromString(string dateTimeValue, string dateTimeFormat)
        {
            DateTime newDateTimeValue = DateTime.MinValue;
            if (DateTime.TryParse(dateTimeValue, null, System.Globalization.DateTimeStyles.None, out newDateTimeValue))
            {
                return newDateTimeValue.ToString(MaxSurveyConstants.DefaultDateTimeFormat);
            }
            else if (ConvertToDateTimeIfDouble(dateTimeValue, dateTimeFormat, out newDateTimeValue))
            {
                return newDateTimeValue.ToString(MaxSurveyConstants.DefaultDateTimeFormat);
            }
            else
            {
                return dateTimeValue;
            }
        }

        private bool ConvertToDateTimeIfDouble(string ModifieddateTimeValue, string dateTimeFormat,
            out DateTime newDateTimeValue)
        {
            newDateTimeValue = DateTime.MinValue;
            try
            {
                if (ModifieddateTimeValue.Contains(" "))
                {
                    string[] splitDateTime = ModifieddateTimeValue.Trim().Split(' ');
                    if (splitDateTime.Count() == 2)
                    {
                        if (IsDoubleFormatted(splitDateTime[0]) && IsDoubleFormatted(splitDateTime[1]))
                        {
                            if (DateTime.TryParse(DateTime.FromOADate(Convert.ToDouble(splitDateTime[0]) + Convert.ToDouble(splitDateTime[1])).ToString(),
                                out newDateTimeValue))
                            {
                                return true;
                            }
                        }
                    }
                }
                else
                {
                    if (IsDoubleFormatted(ModifieddateTimeValue) &&
                        DateTime.TryParse(DateTime.FromOADate(Convert.ToDouble(ModifieddateTimeValue)).ToString(),
                            out newDateTimeValue))
                    {
                        return true;
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        private void AddColumnForVariables(DataTable tempPreviewData, string variable, string defaultValue,
            int columnIndex)
        {
            System.Data.DataColumn defaultVariableColumn = new System.Data.DataColumn(variable, typeof(PreviewCellModel));
            defaultVariableColumn.DefaultValue = new PreviewCellModel() { CellValue = defaultValue };
            tempPreviewData.Columns.Add(defaultVariableColumn);
            defaultVariableColumn.SetOrdinal(columnIndex);
        }

        private void EvaluateExpression(string expression, string columnHeader, ref object cellValue)
        {
            string originalCellValue = cellValue.ToString();
            double originalValue = 0.0;
            if (double.TryParse(originalCellValue, out originalValue))
            {
                try
                {
                    string valueExpression = expression.Replace(columnHeader, originalCellValue);
                  Expression nCalcExpression = new Expression(valueExpression,
                       EvaluateOptions.IgnoreCase);
                    var convertedValue = nCalcExpression.Evaluate();
                    // The validation of expression is done when the expression is built in the template editor
                    cellValue = convertedValue;
                }
                catch
                {
                    //TODO: Report any error while executing the expression.
                }
            }
        }

        public Dictionary<AutoCompleteEntry, string> GetSearchPatternRecommendations(Well well)
        {
            if (well is Well)
            {
                Dictionary<AutoCompleteEntry, string> SearchPatternRecommendations = new Dictionary
                    <AutoCompleteEntry, string>
                    {
                        {new AutoCompleteEntry("[WellName]", "[WellName]"), well.Name},
                        {new AutoCompleteEntry("[WellID]", "[WellID]"), well.InsiteWellId},
                        {new AutoCompleteEntry("[Rig]", "[Rig]"), ((Well) well).Rig},
                        {new AutoCompleteEntry("[API]", "[API]"), ((Well) well).APINumber},
                        {new AutoCompleteEntry("[Field]", "[Field]"), ((Well) well).FieldName},
                        {new AutoCompleteEntry("[Customer]", "[Customer]"), ((Well) well).Customer},
                        {new AutoCompleteEntry("[DirectionalCompany]", "[DirectionalCompany]"), ((Well) well).Company},
                    };
                return SearchPatternRecommendations;
            }
            else
            {
                return new Dictionary<AutoCompleteEntry, string>();
            }
        }

        public string GetFinalExcelNameFromSearchPattern(Well well, string inputFolder, string excelFileNamePattern)
        {
            //Console.WriteLine("GetFinalExcelNameFromSearchPattern()::wellInfo::" + well.Id);
            Console.WriteLine("GetFinalExcelNameFromSearchPattern()::inputFolder::" + inputFolder);
            Console.WriteLine("GetFinalExcelNameFromSearchPattern()::excelFilePattern::" + excelFileNamePattern);
            string finalExcelFileName = ReplaceFilenameParamters(well, excelFileNamePattern);
            finalExcelFileName = GetLastModifiedFileBasedOnWildcard(inputFolder, finalExcelFileName);
            Console.WriteLine("GetFinalExcelNameFromSearchPattern()::final ExcelName::" + finalExcelFileName);
            return finalExcelFileName;
        }

        private static string GetLastModifiedFileBasedOnWildcard(string inputFolder, string finalExcelFileName)
        {
            Console.WriteLine("GetLastModifiedFileBasedOnWildcard()::inputFolder::" + inputFolder);
            Console.WriteLine("GetLastModifiedFileBasedOnWildcard()::final ExcelName::" + finalExcelFileName);
            string[] resultingFiles = null;
            if (Directory.Exists(inputFolder))
            {
                resultingFiles = Directory.GetFiles(inputFolder, finalExcelFileName, SearchOption.TopDirectoryOnly);
            }
            if (resultingFiles != null && resultingFiles.Count() > 0)
            {
                DateTime latestLastWriteTime = DateTime.MinValue;
                foreach (string fileName in resultingFiles)
                {
                    FileInfo info = new FileInfo(fileName);
                    if (latestLastWriteTime < info.LastWriteTime)
                    {
                        latestLastWriteTime = info.LastWriteTime;
                        finalExcelFileName = info.Name;
                    }
                }
            }
            if (null != finalExcelFileName)
            {
                finalExcelFileName = finalExcelFileName.Replace("*", "");
                finalExcelFileName = finalExcelFileName.Replace("?", "");
            }
            Console.WriteLine("GetLastModifiedFileBasedOnWildcard()::updated excel File::" + finalExcelFileName);
            return finalExcelFileName;
        }

        private string ReplaceFilenameParamters(Well well, string excelFileNamePattern)
        {
            string finalExcelFileName = excelFileNamePattern;
            var patternRecommendations = GetSearchPatternRecommendations(well);
            foreach (AutoCompleteEntry entry in patternRecommendations.Keys)
            {
                finalExcelFileName = finalExcelFileName.Replace(entry.DisplayName, patternRecommendations[entry]);
            }
            Console.WriteLine("ReplaceFilenameParamters()::final ExcelFileName:" + excelFileNamePattern);
            return finalExcelFileName;
        }
    }
}
