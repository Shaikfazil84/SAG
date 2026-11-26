using Sperry.MxS.Processor.Services.Processing;
using NCalc;
using System.Reflection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Interfaces.ISurveyImporter;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Models.Surveys;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.MFM;
using Sperry.MxS.Core.Common.Extensions;
using System.Globalization;

namespace Sperry.MxS.Processor.Services.Helpers
{
    public class PreviewHelperService : IMxSPreviewHelperService
    {
        private ImportAllowedOptions _importOptions = new ImportAllowedOptions();
        private readonly IMxSUnitSystem _unitSystem;
        private readonly RawProcessingService _rawService = new RawProcessingService();
        private readonly MFMProcessingService _mfmService = new MFMProcessingService();
        private readonly IMxSTemplatePreviewVerification _templatePreviewVerification;


        public static readonly Dictionary<string, MxSFormatType> Formats = new Dictionary<string, MxSFormatType>
        {
            {"Depth", MxSFormatType.MeasuredDepthDistance},
            {"Gx Raw", MxSFormatType.GxGyGz},
            {"Gy Raw", MxSFormatType.GxGyGz},
            {"Gz Raw", MxSFormatType.GxGyGz},
            {"Bx Raw", MxSFormatType.BxByBz},
            {"By Raw", MxSFormatType.BxByBz},
            {"Bz Raw", MxSFormatType.BxByBz},
            {"MWD SC", MxSFormatType.Azimuth},
            {"MWD LC", MxSFormatType.Azimuth},
            {"MWD Inc", MxSFormatType.Inclination},
            {"Sag Inc", MxSFormatType.Inclination},
            {"Temperature", MxSFormatType.Temperature},
        };

        public PreviewHelperService(IMxSUnitSystem unitSystem, IMxSTemplatePreviewVerification templatePreviewVerification)
        {
            _unitSystem = unitSystem;
            _templatePreviewVerification = templatePreviewVerification;
        }

        private Dictionary<string, string> _columnHeaderDictionary = new Dictionary<string, string>();

        private bool _preserveFullPrecision = false;

        private bool _allowMissingMappedColumns = false;

        private bool _isIfsPreview = false;

        public Dictionary<string, string> ColumnHeaderDictionary
        {
            get { return _columnHeaderDictionary; }
        }

        private List<string> _mandatoryMappingList = new List<string>()
        {
            MxSTemplateConstant.Depth,
            MxSTemplateConstant.BxRaw,
            MxSTemplateConstant.ByRaw,
            MxSTemplateConstant.BzRaw,
            MxSTemplateConstant.GxRaw,
            MxSTemplateConstant.GyRaw,
            MxSTemplateConstant.GzRaw
        };

        // IFS import templates require only Depth and MWD Inc (Azimuth/MWD LC is optional).
        private readonly List<string> _ifsMandatoryMappingList = new List<string>()
        {
            MxSTemplateConstant.Depth,
            MxSTemplateConstant.MWDInc
        };

        public DataTable FormatDataTableForPreview(DataTable previewData, ImportTemplateConfiguration selectedTemplate, Well currentWell, ref bool isValidationOK)
        {
            DataTable previewSurveyDataTable = new DataTable();
            if (previewData != null && selectedTemplate != null && previewData.Rows.Count > 0)
            {
                _columnHeaderDictionary.Clear();
                _importOptions = ReadAllowedOptions();
                try
                {
                    //looping in reversing order as next rows position should not change after removing
                    //2 is because it starts from 0 and the first row is for column headings.
                    for (int i = selectedTemplate.StartRow - 2; i >= 0; i--)
                        previewData.Rows.RemoveAt(i);
                }
                catch (Exception ex)
                {
                    throw new Exception($"The assigned template to the well doesn't match with the surveys file.{Environment.NewLine} {ex.Message}");
                }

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
                    AddIsNewColumnForPreview(ref previewSurveyDataTable, MxSTemplateConstant.NA);
                }

                isValidationOK = ValidatePreviewSurveyData(previewSurveyDataTable);
            }
            return previewSurveyDataTable;
        }

        /// <summary>
        /// IFS-specific preview formatter. Maps and validates only the columns defined in the IFS import
        /// template (e.g. Date&amp;Time, Depth, Inclination, Azimuth) and deliberately skips the survey-import
        /// machinery (default Run/Serial Number/Enabled/Azimuth Type columns, QC checks and new-survey detection),
        /// so the returned grid contains only the template-mapped columns.
        /// </summary>
        public DataTable FormatIfsDataTableForPreview(DataTable previewData, ImportTemplateConfiguration selectedTemplate, Well currentWell, ref bool isValidationOK)
        {
            DataTable previewSurveyDataTable = new DataTable();
            if (previewData != null && selectedTemplate != null && previewData.Rows.Count > 0)
            {
                _columnHeaderDictionary.Clear();
                _importOptions = ReadAllowedOptions();

                _preserveFullPrecision = true;
                _allowMissingMappedColumns = true;
                _isIfsPreview = true;
                try
                {
                    //looping in reversing order as next rows position should not change after removing
                    //2 is because it starts from 0 and the first row is for column headings.
                    for (int i = selectedTemplate.StartRow - 2; i >= 0; i--)
                        previewData.Rows.RemoveAt(i);
                }
                catch (Exception ex)
                {
                    throw new Exception($"The assigned template to the well doesn't match with the surveys file.{Environment.NewLine} {ex.Message}");
                }

                AddColumnsInPreviewSurveyDataTable(previewData, selectedTemplate, previewSurveyDataTable);
                _templatePreviewVerification.ClearData();

                // The IFS preview only shows the template-mapped columns; drop the internal
                // row-selection helper column (selection is handled on the client).
                if (previewSurveyDataTable.Columns.Contains(MxSTemplateConstant.RowSelectionColumn))
                {
                    previewSurveyDataTable.Columns.Remove(MxSTemplateConstant.RowSelectionColumn);
                }

                foreach (DataRow dr in previewData.Rows)
                {
                    PopulatePreviewSurveyTable(selectedTemplate, previewSurveyDataTable, dr);
                }

                RemoveLeftoverHeaderRows(previewSurveyDataTable);

                isValidationOK = ValidatePreviewSurveyData(previewSurveyDataTable);
                _preserveFullPrecision = false;
                _allowMissingMappedColumns = false;
                _isIfsPreview = false;
            }
            return previewSurveyDataTable;
        }

        private void RemoveLeftoverHeaderRows(DataTable previewSurveyDataTable)
        {
            while (previewSurveyDataTable.Rows.Count > 0 && IsLeftoverHeaderRow(previewSurveyDataTable.Rows[0]))
            {
                previewSurveyDataTable.Rows.RemoveAt(0);
            }
        }

        private bool IsLeftoverHeaderRow(DataRow row)
        {
            return _ifsMandatoryMappingList.All(variable =>
                row.Table.Columns.Contains(variable) &&
                row[variable] is PreviewCellModel cell &&
                cell.HasError &&
                cell.CellValue != null &&
                !double.TryParse(cell.CellValue.ToString(), out _));
        }

        private ImportAllowedOptions ReadAllowedOptions()
        {
            return EmbeddedResourceHelper.ReadResource<ImportAllowedOptions>("ExcelImportAllowedValues.json");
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

        // A mandatory IFS column (Depth / MWD Inc) that is missing or entirely empty means the
        // uploaded file doesn't match the assigned IFS template.
        public bool ValidateIfsMandatoryColumnData(DataTable previewSurveyDataTable, ref string errorMessage)
        {
            if (previewSurveyDataTable == null)
            {
                return true;
            }
            foreach (string variable in _ifsMandatoryMappingList)
            {
                if (!previewSurveyDataTable.Columns.Contains(variable) || IsPreviewColumnEmpty(previewSurveyDataTable, variable))
                {
                    errorMessage = MxSTemplateConstant.IfsTemplateMismatchErrorMessage;
                    return false;
                }
            }
            return true;
        }

        private bool IsPreviewColumnEmpty(DataTable previewSurveyDataTable, string columnName)
        {
            foreach (DataRow row in previewSurveyDataTable.Rows)
            {
                if (row[columnName] is PreviewCellModel cell && cell.CellValue != null &&
                    !string.IsNullOrWhiteSpace(cell.CellValue.ToString()))
                {
                    return false;
                }
            }
            return true;
        }

        private string[] _dateTimeVariableMappingOptions = new string[]
        {
            MxSTemplateConstant.DateTimeVariableName, MxSTemplateConstant.DateVariableName, MxSTemplateConstant.TimeVariableName
        };

        private void PopulatePreviewSurveyTable(ImportTemplateConfiguration selectedTemplate,
            DataTable previewSurveyDataTable, DataRow dr)
        {
            DataRow newPreviewSurveyRow = previewSurveyDataTable.NewRow();
            previewSurveyDataTable.Rows.Add(newPreviewSurveyRow);
            foreach (ImportTemplateColumnMapping colMapping in selectedTemplate.MappingConfigurations)
            {
                if (colMapping == null)
                {
                    continue;
                }

                if (colMapping.IsUsableColumn && !(_dateTimeVariableMappingOptions.Contains(colMapping.Variable.Key)))
                {
                    string defaultUnit = GetDefaultUnit(colMapping, selectedTemplate.UnitSystem);

                    var rawCellValue = (_allowMissingMappedColumns && !dr.Table.Columns.Contains(colMapping.ExcelVariable))
                        ? string.Empty
                        : dr[colMapping.ExcelVariable] ?? string.Empty;

                    if (selectedTemplate.AllowedNullValues != null && selectedTemplate.AllowedNullValues.Contains(rawCellValue != null ? rawCellValue.ToString() : string.Empty))
                    {
                        newPreviewSurveyRow[colMapping.Variable.Key] =
                            _templatePreviewVerification.ValidateCellData(string.Empty, colMapping.Variable.Key);
                        EscalateIfsRangeWarningToError(colMapping, newPreviewSurveyRow);
                    }
                    else
                    {
                        object cellValueObj = rawCellValue;
                        if (
                            !(colMapping.Variable.Key == MxSTemplateConstant.DateTimeVariableName ||
                              colMapping.Variable.Key == MxSTemplateConstant.DateVariableName ||
                              colMapping.Variable.Key == MxSTemplateConstant.TimeVariableName || colMapping.Unit == defaultUnit ||
                              string.IsNullOrEmpty(defaultUnit)))
                        {
                            ConvertDataByUnitSystem(colMapping, selectedTemplate.UnitSystem, defaultUnit, ref cellValueObj);
                        }

                        VerifyOptionListData(colMapping.Variable.Key, ref cellValueObj);

                        if (colMapping.Variable.Key == MxSTemplateConstant.Run)
                            FormatRunNumberColumnValues(ref cellValueObj);

                        if (GetNumericVariables().Contains(colMapping.Variable.Key) && colMapping.IsUsableColumn &&
                            !colMapping.Conversion.Equals(MxSTemplateConstant.DefaultConversion))
                        {
                            EvaluateExpression(colMapping.Conversion, colMapping.Variable.Key, ref cellValueObj);
                        }

                        if (!_preserveFullPrecision && Formats.ContainsKey(colMapping.Variable.Key))
                        {
                            var resultValue = FormatResultValueByPrecision(defaultUnit, ref cellValueObj,
                                Formats[colMapping.Variable.Key]);
                            cellValueObj = resultValue;
                        }
                        newPreviewSurveyRow[colMapping.Variable.Key] =
                            _templatePreviewVerification.ValidateCellData(cellValueObj, colMapping.Variable.Key);
                        EscalateIfsRangeWarningToError(colMapping, newPreviewSurveyRow);
                    }
                }
            }
            HandleDateTimeVariable(selectedTemplate, dr, newPreviewSurveyRow);
            //Kiran
            //QcCheckForInclinationAndLongCollarAzimuth(selectedTemplate, newPreviewSurveyRow);
        }

        // IFS Depth/MWD Inc are physically bounded; an out-of-range value there is a hard
        // template-mismatch signal, not a soft warning, so escalate it to a blocking Error.
        private void EscalateIfsRangeWarningToError(ImportTemplateColumnMapping colMapping, DataRow previewRow)
        {
            if (!_isIfsPreview || !_ifsMandatoryMappingList.Contains(colMapping.Variable.Key))
            {
                return;
            }
            if (previewRow[colMapping.Variable.Key] is PreviewCellModel cell && !cell.HasError && !string.IsNullOrEmpty(cell.CellToolTip))
            {
                cell.HasError = true;
            }
        }

        private object FormatResultValueByPrecision(string currentUnitName, ref object resultValue, object unitSystem)
        {
            double value = 0;

            string result = resultValue.ToString();

            if (!double.TryParse(result, out value))
            {
                return result;
            }

            var formatType = FormatHelper.GetPrecision((MxSFormatType)Enum.Parse(typeof(MxSFormatType), unitSystem.ToString()));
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
                    !(colMapping.Variable.Key == MxSTemplateConstant.DateVariableName ||
                      colMapping.Variable.Key == MxSTemplateConstant.TimeVariableName))
                {
                    previewSurveyDataTable.Columns.Add(colMapping.Variable.Key);
                    previewSurveyDataTable.Columns[colMapping.Variable.Key].DataType = typeof(PreviewCellModel);
                    string headerDisplayValue = GetDefaultUnitHeaderDisplayValue(colMapping, selectedTemplate.UnitSystem);
                    if (!string.IsNullOrEmpty(headerDisplayValue))
                        _columnHeaderDictionary.Add(colMapping.Variable.Key, headerDisplayValue);
                }
            }

            if (!_isIfsPreview && !previewSurveyDataTable.Columns.Contains(MxSTemplateConstant.DateTimeVariableName))
            {
                previewSurveyDataTable.Columns.Add(MxSTemplateConstant.DateTimeVariableName);
                previewSurveyDataTable.Columns[MxSTemplateConstant.DateTimeVariableName].DataType =
                    typeof(PreviewCellModel);
                if (previewSurveyDataTable.Columns.Count > 1)
                    previewSurveyDataTable.Columns[MxSTemplateConstant.DateTimeVariableName].SetOrdinal(1);
            }
            if (previewData.Columns.Contains(MxSTemplateConstant.RowSelectionColumn))
            {
                System.Data.DataColumn rowSelectionDataColumn =
                    new System.Data.DataColumn(MxSTemplateConstant.RowSelectionColumn, typeof(bool));
                rowSelectionDataColumn.DefaultValue = true;
                previewSurveyDataTable.Columns.Add(rowSelectionDataColumn);
                rowSelectionDataColumn.SetOrdinal(0);
            }
        }

        private void HandleDateTimeVariable(ImportTemplateConfiguration selectedTemplate, DataRow dr,
            DataRow newPreviewSurveyRow)
        {
            if (!newPreviewSurveyRow.Table.Columns.Contains(MxSTemplateConstant.DateTimeVariableName))
            {
                return;
            }
            if (CheckIfVariableMapped(selectedTemplate, MxSTemplateConstant.DateTimeVariableName))
            {
                PreviewCellModel newCell = new PreviewCellModel();
                ImportTemplateColumnMapping dateColMapping =
                    selectedTemplate.MappingConfigurations.First(
                        x => x.Variable.Key == MxSTemplateConstant.DateTimeVariableName);

                newCell.CellValue = (_allowMissingMappedColumns && !dr.Table.Columns.Contains(dateColMapping.ExcelVariable))
                    ? string.Empty
                    : dr[dateColMapping.ExcelVariable];

                if (newCell.CellValue != null && selectedTemplate.AllowedNullValues != null && selectedTemplate.AllowedNullValues.Contains(newCell.CellValue.ToString()))
                {
                    newCell.CellValue = "";
                }

                if (!IsDateTimeFormatted(newCell.CellValue))
                    newCell.CellValue = GetDateTimeFromString(newCell.CellValue.ToString(),
                        dateColMapping.Unit);
                else
                    newCell.CellValue = Convert.ToDateTime(newCell.CellValue).ToString(MxSConstants.DefaultDateTimeFormat);

                newPreviewSurveyRow[MxSTemplateConstant.DateTimeVariableName] = newCell;
            }
            else
            {
                CheckAndMergeDateAndTime(selectedTemplate, dr, newPreviewSurveyRow);
            }
            newPreviewSurveyRow[MxSTemplateConstant.DateTimeVariableName] =
                _templatePreviewVerification.ValidateCellData(
                    ((PreviewCellModel)newPreviewSurveyRow[MxSTemplateConstant.DateTimeVariableName]).CellValue,
                    MxSTemplateConstant.DateTimeVariableName);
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
                MxSSurveyVariableConstant.MwdInclinationName,
                MxSSurveyVariableConstant.GxName, MxSSurveyVariableConstant.GyName, MxSSurveyVariableConstant.GzName
            });

            return checkInclination;
        }

        private bool CheckQCCheckAzimuth(ImportTemplateConfiguration selectedTemplate)
        {
            var checkAzimuth = CheckMappingExistedByVariables(selectedTemplate, new string[]
            {
                MxSSurveyVariableConstant.MwdLongCollarName,
                MxSSurveyVariableConstant.GxName, MxSSurveyVariableConstant.GyName, MxSSurveyVariableConstant.GzName,
                MxSSurveyVariableConstant.BxName, MxSSurveyVariableConstant.ByName, MxSSurveyVariableConstant.BzName
            });

            return checkAzimuth;
        }


        private void CheckAndMergeDateAndTime(ImportTemplateConfiguration selectedTemplate, DataRow dr,
            DataRow newPreviewSurveyRow)
        {
            PreviewCellModel newCell = new PreviewCellModel();
            if (CheckIfVariableMapped(selectedTemplate, MxSTemplateConstant.DateVariableName) &&
                CheckIfVariableMapped(selectedTemplate, MxSTemplateConstant.TimeVariableName))
            {
                object cellDateTimeObj = new object();
                MergeDateTimeValues(selectedTemplate, dr, ref cellDateTimeObj);
                newCell.CellValue = cellDateTimeObj;
                newPreviewSurveyRow[MxSTemplateConstant.DateTimeVariableName] = newCell;
            }
            else
            {
                newCell.CellValue = MxSTemplateConstant.DefaultDateTimeValue;
            }
            newPreviewSurveyRow[MxSTemplateConstant.DateTimeVariableName] = newCell;
        }


        private bool CheckIfVariableMapped(ImportTemplateConfiguration selectedTemplate, string variableName)
        {
            return selectedTemplate.MappingConfigurations.Any(x => x.Variable.Key == variableName && x.IsUsableColumn);
        }

        public bool ValidateMandatoryVariableMappings(ref List<string> errors,
            ImportTemplateConfiguration templateConfig, bool IsPreview = false)
        {
            foreach (var reqVariable in _mandatoryMappingList)
            {
                if (
                    !(templateConfig.MappingConfigurations.Any(
                        x => x.Variable.Key != null && x.Variable.Key == reqVariable && x.IsUsableColumn)))
                {
                    errors.Add(reqVariable + " is missing or is not mapped.");
                }
            }

            bool isRunMapped =
                templateConfig.MappingConfigurations.Any(
                    x => x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.Run && x.IsUsableColumn);

            if (IsPreview && !isRunMapped && string.IsNullOrEmpty(templateConfig.RunNumber) && templateConfig.RunOption == MxSRunOption.Static)
            {
                errors.Add(MxSTemplateConstant.Run + " is missing or not mapped properly");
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

            List<string> mappingVariables = new List<string>
            {
                "Gx Raw",
                "Gy Raw",
                "Gz Raw",
                "Bx Raw",
                "By Raw",
                "Bz Raw"
            };
            return mappingVariables;
        }

        private void VerifyIfNewSurvey(System.Data.DataTable previewSurveyDataTable, Well currentWell, ImportTemplateConfiguration selectedTemplate)
        {
            AddIsNewColumnForPreview(ref previewSurveyDataTable, MxSTemplateConstant.Yes);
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
            var duplicateList = templateConfig.MappingConfigurations.Where(x => x.IsUsableColumn == true)
                    .ToList()
                    .GroupBy(n => n.Variable.Key)
                    .Where(g => g.Count() > 1 && g.Key != null)
                    .Select(y => y.Key)
                    .ToList();

            if (templateConfig.MappingConfigurations.Any(
                    x =>
                        x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.DateTimeVariableName &&
                        x.IsUsableColumn)
                &&
                (templateConfig.MappingConfigurations.Any(
                    x =>
                        x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.DateVariableName &&
                        x.IsUsableColumn)))
            {
                duplicateList.Add(MxSTemplateConstant.DateTimeVariableName);
                duplicateList.Remove(MxSTemplateConstant.DateVariableName);
            }

            if (templateConfig.MappingConfigurations.Any(
                    x =>
                        x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.DateTimeVariableName &&
                        x.IsUsableColumn)
                &&
                (templateConfig.MappingConfigurations.Any(
                    x =>
                        x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.TimeVariableName &&
                        x.IsUsableColumn)))
            {
                duplicateList.Add(MxSTemplateConstant.DateTimeVariableName);
                duplicateList.Remove(MxSTemplateConstant.TimeVariableName);
            }

            return duplicateList.Distinct().ToList();
        }

        //public bool ValidateDateTime(ImportTemplateConfiguration templateConfig, IMessageService messageService)
        //{
        //    if ((templateConfig.MappingConfigurations.Any(
        //             x =>
        //                 x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.DateVariableName &&
        //                 x.IsUsableColumn)
        //         &&
        //         (!(templateConfig.MappingConfigurations.Any(
        //             x =>
        //                 x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.TimeVariableName &&
        //                 x.IsUsableColumn)))))
        //    {
        //        messageService.Show("Date is mapped,Time is not mapped", MxSMessageType.Warning);
        //        return false;
        //    }

        //    if ((templateConfig.MappingConfigurations.Any(
        //             x =>
        //                 x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.TimeVariableName &&
        //                 x.IsUsableColumn)
        //         &&
        //         (!(templateConfig.MappingConfigurations.Any(
        //             x =>
        //                 x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.DateVariableName &&
        //                 x.IsUsableColumn)))))
        //    {
        //        messageService.Show("Time is mapped,Date is not mapped", MxSMessageType.Warning);
        //        return false;
        //    }

        //    return true;
        //}

        //ToDo: Kiran - remove IMessageService - review above commented code
        public bool ValidateDateTime(ImportTemplateConfiguration templateConfig)
        {
            if ((templateConfig.MappingConfigurations.Any(
                     x =>
                         x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.DateVariableName &&
                         x.IsUsableColumn)
                 &&
                 (!(templateConfig.MappingConfigurations.Any(
                     x =>
                         x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.TimeVariableName &&
                         x.IsUsableColumn)))))
            {
                return false;
            }

            if ((templateConfig.MappingConfigurations.Any(
                     x =>
                         x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.TimeVariableName &&
                         x.IsUsableColumn)
                 &&
                 (!(templateConfig.MappingConfigurations.Any(
                     x =>
                         x.Variable.Key != null && x.Variable.Key == MxSTemplateConstant.DateVariableName &&
                         x.IsUsableColumn)))))
            {
                return false;
            }

            return true;
        }

        private List<DataRow> GetRowListOfMatchingRuns(DataTable previewData, Run run)
        {
            List<DataRow> rowList = new List<DataRow>();
            foreach (DataRow dr in previewData.Rows)
            {
                string rowRunNumber = ((PreviewCellModel)dr[MxSTemplateConstant.Run]).CellValue?.ToString();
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
                    item => item.Variable.Key == MxSTemplateConstant.Enabled && item.IsUsableColumn);

            bool runMapped =
                selectedImportTemplate.MappingConfigurations.Any(
                    item => item.Variable.Key == MxSTemplateConstant.Run && item.IsUsableColumn);
            if (!runMapped)
            {
                //AddColumnForVariables(tempPreviewData, TemplateConstant.Run, "", tempPreviewData.Columns.Count - 1);
                tempPreviewData.Columns.Add(new DataColumn(MxSTemplateConstant.Run, typeof(PreviewCellModel)));
                tempPreviewData.Columns[MxSTemplateConstant.Run].SetOrdinal(tempPreviewData.Columns.Count - 1);
                foreach (DataRow row in tempPreviewData.Rows)
                {
                    if (selectedImportTemplate.RunOption == MxSRunOption.Static)
                    {
                        row[MxSTemplateConstant.Run] = new PreviewCellModel()
                        {
                            CellValue = FormatRunNumber(selectedImportTemplate.RunNumber)
                        };
                    }
                    else if (selectedImportTemplate.RunOption == MxSRunOption.Depth)
                    {
                        double rowDepth = Convert.ToDouble(((PreviewCellModel)row[MxSTemplateConstant.Depth]).CellValue);
                        Run surveyRun =
                            currentWell.Runs.FirstOrDefault(Run => Run.StartDepth <= rowDepth && Run.EndDepth > rowDepth && Run.RunNumber != MxSConstant.OrphanRunNumber && Run.RunNumber != MxSConstant.DefaultPlanRunNumber);
                        if (surveyRun != null)
                        {
                            row[MxSTemplateConstant.Run] = new PreviewCellModel() { CellValue = surveyRun.RunNumber };
                        }
                        else //Create Orphan Run
                        {
                            isOrphan = true;
                            row[MxSTemplateConstant.Run] = new PreviewCellModel() { CellValue = MxSConstant.OrphanRunNumber };
                            if (enabledMapped)
                                row[MxSTemplateConstant.Enabled] = new PreviewCellModel() { CellValue = MxSConstant.OrphanRunEnabledStatus };
                        }
                    }
                    else if (selectedImportTemplate.RunOption == MxSRunOption.Time)
                    {
                        DateTime rowDataTime =
                            Convert.ToDateTime(((PreviewCellModel)row[MxSTemplateConstant.DateTimeVariableName]).CellValue);
                        Run surveyRun =
                            currentWell.Runs.FirstOrDefault(
                                Run => Run.StartTime <= rowDataTime && Run.EndTime > rowDataTime && Run.RunNumber != MxSConstant.OrphanRunNumber && Run.RunNumber != MxSConstant.DefaultPlanRunNumber);
                        if (surveyRun != null)
                        {
                            row[MxSTemplateConstant.Run] = new PreviewCellModel() { CellValue = surveyRun.RunNumber };
                        }
                        else //Create Orphan Run
                        {
                            isOrphan = true;
                            row[MxSTemplateConstant.Run] = new PreviewCellModel() { CellValue = MxSConstant.OrphanRunNumber };
                            if (enabledMapped)
                                row[MxSTemplateConstant.Enabled] = new PreviewCellModel() { CellValue = MxSConstant.OrphanRunEnabledStatus };
                        }
                    }
                    else if (selectedImportTemplate.RunOption == MxSRunOption.LastRun)
                    {
                        row[MxSTemplateConstant.Run] = new PreviewCellModel()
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
                    AddColumnForVariables(tempPreviewData, MxSTemplateConstant.Enabled, "TRUE",
                        tempPreviewData.Columns.Count - 1);
                }
                else
                {
                    AddColumnForVariables(tempPreviewData, MxSTemplateConstant.Enabled, MxSConstant.OrphanRunEnabledStatus,
                        tempPreviewData.Columns.Count - 1);
                }
            }

            bool serialNumberMapped =
                selectedImportTemplate.MappingConfigurations.Any(
                    item => item.Variable.Key == MxSTemplateConstant.SerialNumber && item.IsUsableColumn);

            if (!serialNumberMapped)
            {
                tempPreviewData.Columns.Add(new DataColumn(MxSTemplateConstant.SerialNumber, typeof(PreviewCellModel)));
                tempPreviewData.Columns[MxSTemplateConstant.SerialNumber].SetOrdinal(tempPreviewData.Columns.Count - 1);
                foreach (DataRow row in tempPreviewData.Rows)
                {
                    if (selectedImportTemplate.RunOption == MxSRunOption.Static)
                    {
                        row[MxSTemplateConstant.SerialNumber] = new PreviewCellModel()
                        {
                            CellValue = selectedImportTemplate.SerialNumber
                        };
                    }
                    else if (selectedImportTemplate.RunOption == MxSRunOption.Depth)
                    {
                        double rowDepth = Convert.ToDouble(((PreviewCellModel)row[MxSTemplateConstant.Depth]).CellValue);
                        Run surveyRun =
                            currentWell.Runs.FirstOrDefault(Run => Run.StartDepth <= rowDepth && Run.EndDepth > rowDepth && Run.RunNumber != MxSConstant.OrphanRunNumber && Run.RunNumber != MxSConstant.DefaultPlanRunNumber);
                        if (surveyRun != null)
                        {
                            row[MxSTemplateConstant.SerialNumber] = new PreviewCellModel()
                            {
                                CellValue = surveyRun.SerialNumber
                            };
                        }
                        else //For Orphan Run
                        {
                            row[MxSTemplateConstant.SerialNumber] = new PreviewCellModel()
                            {
                                CellValue = MxSConstant.OrphanRunSerialNumber
                            };
                        }
                    }
                    else if (selectedImportTemplate.RunOption == MxSRunOption.Time)
                    {
                        DateTime rowDataTime =
                            Convert.ToDateTime(((PreviewCellModel)row[MxSTemplateConstant.DateTimeVariableName]).CellValue);
                        Run surveyRun =
                            currentWell.Runs.FirstOrDefault(
                                Run => Run.StartTime <= rowDataTime && Run.EndTime > rowDataTime && Run.RunNumber != MxSConstant.OrphanRunNumber && Run.RunNumber != MxSConstant.DefaultPlanRunNumber);
                        if (surveyRun != null)
                        {
                            row[MxSTemplateConstant.SerialNumber] = new PreviewCellModel()
                            {
                                CellValue = surveyRun.SerialNumber
                            };
                        }
                        else //For Orphan Run
                        {
                            row[MxSTemplateConstant.SerialNumber] = new PreviewCellModel()
                            {
                                CellValue = MxSConstant.OrphanRunSerialNumber
                            };
                        }
                    }
                    else if (selectedImportTemplate.RunOption == MxSRunOption.LastRun)
                    {
                        row[MxSTemplateConstant.SerialNumber] = new PreviewCellModel()
                        {
                            CellValue = currentWell.Runs.Last().SerialNumber
                        };
                    }
                }
            }



            bool azimuthTypeMapped =
                selectedImportTemplate.MappingConfigurations.Any(
                    item => item.Variable.Key == MxSTemplateConstant.AzimuthType && item.IsUsableColumn);
            if (!azimuthTypeMapped)
            {
                AddColumnForVariables(tempPreviewData, MxSTemplateConstant.AzimuthType,
                    selectedImportTemplate.AzimuthType.ToString(), tempPreviewData.Columns.Count - 1);
            }

            bool pumpStatusMapped =
                selectedImportTemplate.MappingConfigurations.Any(
                    item => item.Variable.Key == MxSTemplateConstant.PumpStatus && item.IsUsableColumn);
            if (!pumpStatusMapped)
            {
                AddColumnForVariables(tempPreviewData, MxSTemplateConstant.PumpStatus, "NA",
                    tempPreviewData.Columns.Count - 1);
            }
        }

        private void QcCheckForInclinationAndLongCollarAzimuth(ImportTemplateConfiguration selectedTemplate, DataRow row, Well currentWell)
        {
            Run rowRun = currentWell.Runs.FirstOrDefault(run => run.RunNumber.Equals(FormatRunNumber(((PreviewCellModel)row[MxSTemplateConstant.Run]).CellValue?.ToString())) && run.State != MxSState.Deleted);
            if (rowRun == null) rowRun = new Run();

            bool canPerformQCInclination = CheckQCCheckInclination(selectedTemplate);
            bool canPerformQCAzimuth = CheckQCCheckAzimuth(selectedTemplate);
            if (!canPerformQCInclination && !canPerformQCAzimuth)
                return;
            var gx = ConvertRowDataToDefaultUnit(row, MxSSurveyVariableConstant.GxName, selectedTemplate);
            var gy = ConvertRowDataToDefaultUnit(row, MxSSurveyVariableConstant.GyName, selectedTemplate);
            var gz = ConvertRowDataToDefaultUnit(row, MxSSurveyVariableConstant.GzName, selectedTemplate);
            if (canPerformQCInclination)
                CheckInclinationWithMwdInc(selectedTemplate, row, gx, gy, gz, rowRun);
            if (canPerformQCAzimuth)
                CheckLongCollarAzimuthWithMwdLc(selectedTemplate, row, gx, gy, gz, rowRun);

        }

        private void CheckLongCollarAzimuthWithMwdLc(ImportTemplateConfiguration selectedTemplate, DataRow row,
            double gx, double gy, double gz, Run run)
        {
            //Do not perform tolerence verification if the cell already has other errors
            if (!((PreviewCellModel)row[MxSTemplateConstant.MWDLC]).HasError)
            {
                var azimuth = ConvertRowDataToDefaultUnit(row, MxSSurveyVariableConstant.MwdLongCollarName,
                    selectedTemplate);
                var bx = ConvertRowDataToDefaultUnit(row, MxSSurveyVariableConstant.BxName, selectedTemplate);
                var by = ConvertRowDataToDefaultUnit(row, MxSSurveyVariableConstant.ByName, selectedTemplate);
                var bz = ConvertRowDataToDefaultUnit(row, MxSSurveyVariableConstant.BzName, selectedTemplate);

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
                    ((PreviewCellModel)row[MxSTemplateConstant.MWDLC]).CellToolTip = toolTipMessage;
                    ((PreviewCellModel)row[MxSTemplateConstant.MWDLC]).CellForeground =
                        _templatePreviewVerification.GetOutRangeForegroundColor();
                    ((PreviewCellModel)row[MxSTemplateConstant.MWDLC]).CellBackground =
                        _templatePreviewVerification.GetOutRangeBackgroundColor();
                }
            }
        }

        private void CheckInclinationWithMwdInc(ImportTemplateConfiguration selectedTemplate, DataRow row, double gx,
            double gy, double gz, Run run)
        {
            //Do not perform tolerence verification if the cell already has other errors
            if (!((PreviewCellModel)row[MxSTemplateConstant.MWDInc]).HasError)
            {
                var inclination = ConvertRowDataToDefaultUnit(row, MxSSurveyVariableConstant.MwdInclinationName,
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
                    ((PreviewCellModel)row[MxSTemplateConstant.MWDInc]).CellToolTip = toolTipMessage;
                    ((PreviewCellModel)row[MxSTemplateConstant.MWDInc]).CellForeground =
                        _templatePreviewVerification.GetOutRangeForegroundColor();
                    ((PreviewCellModel)row[MxSTemplateConstant.MWDInc]).CellBackground =
                        _templatePreviewVerification.GetOutRangeBackgroundColor();
                }
            }
        }

        private double CalculateLongCollarAzimuth(RawSurvey survey, double totalCorrection)
        {
            var parameter = new MFMInputParameter
            {
                ReferenceSurvey = survey.MapRawSurveyToSurvey(),
                Survey = survey.MapRawSurveyToSurvey(),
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

        private double ConvertRowDataToDefaultUnit(DataRow dataRow, string variable, ImportTemplateConfiguration selectedTemplate)
        {
            var item = selectedTemplate.MappingConfigurations.Where(x => x.Variable.Value == variable && x.IsUsableColumn).FirstOrDefault();
            var parsed = ConvertRowData(dataRow[item.Variable.Key]);
            var variableDefaultUnit = _unitSystem.GetDefaultUnitByVariable(item.Variable.Value, true);
            var currentUnit = _unitSystem.GetDefaultUnitByVariable(item.Variable.Value, selectedTemplate.UnitSystem, true);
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
            return selectedTemplate.MappingConfigurations.FirstOrDefault(item => item.IsUsableColumn && item.Variable.Value == variable);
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
            System.Data.DataColumn isNewDataColumn = new System.Data.DataColumn(MxSTemplateConstant.IsNewColumn,
                typeof(PreviewCellModel));
            previewSurveyDataTable.Columns.Add(isNewDataColumn);
            isNewDataColumn.SetOrdinal(0); // adding New or old surevey column to first position
            foreach (DataRow dr in previewSurveyDataTable.Rows)
            {
                PreviewCellModel cellModel = new PreviewCellModel();
                dr[MxSTemplateConstant.IsNewColumn] = cellModel;
                cellModel.CellValue = defaultCellValue;
            }
        }


        private void CompareSurveys(List<DataRow> importSurveyswithRun, List<RawSurvey> serverSurveys, ImportTemplateConfiguration selectedTemplate)
        {
            foreach (var survey in importSurveyswithRun)
            {
                if (serverSurveys == null || serverSurveys.Count == 0)
                {
                    ((PreviewCellModel)survey[MxSTemplateConstant.IsNewColumn]).CellValue = MxSTemplateConstant.Yes;
                }
                else if (((PreviewCellModel)survey[MxSTemplateConstant.IsNewColumn]).CellValue.ToString() != MxSTemplateConstant.No)
                {
                    ((PreviewCellModel)survey[MxSTemplateConstant.IsNewColumn]).CellValue = serverSurveys.Exists(o => CompareAndUpdate(o, survey, selectedTemplate)) ? MxSTemplateConstant.No : MxSTemplateConstant.Yes;
                }
            }
        }

        private bool CompareAndUpdate(RawSurvey dbsurvey, DataRow importingSurveyRow, ImportTemplateConfiguration selectedTemplate)
        {
            try
            {
                var importedDepth = ConvertRowDataToDefaultUnit(importingSurveyRow, MxSSurveyVariableConstant.DepthName, selectedTemplate);
                var importedGx = ConvertRowDataToDefaultUnit(importingSurveyRow, MxSSurveyVariableConstant.GxName, selectedTemplate);
                var importedGy = ConvertRowDataToDefaultUnit(importingSurveyRow, MxSSurveyVariableConstant.GyName, selectedTemplate);
                var importedGz = ConvertRowDataToDefaultUnit(importingSurveyRow, MxSSurveyVariableConstant.GzName, selectedTemplate);
                var importedBx = ConvertRowDataToDefaultUnit(importingSurveyRow, MxSSurveyVariableConstant.BxName, selectedTemplate);
                var importedBy = ConvertRowDataToDefaultUnit(importingSurveyRow, MxSSurveyVariableConstant.ByName, selectedTemplate);
                var importedBz = ConvertRowDataToDefaultUnit(importingSurveyRow, MxSSurveyVariableConstant.BzName, selectedTemplate);

                bool time = DateTime.Equals(dbsurvey.DateTime, Convert.ToDateTime(((PreviewCellModel)importingSurveyRow[MxSTemplateConstant.DateTimeVariableName]).CellValue));
                bool depth = Convert.ToDouble(dbsurvey.Depth).CompareDoubleWithAccumulatedError(importedDepth);
                bool gs = GetValue(dbsurvey.Gx + dbsurvey.Gy + dbsurvey.Gz).CompareDoubleWithAccumulatedError(importedGx + importedGy + importedGz);
                bool bs = GetValue(dbsurvey.Bx + dbsurvey.By + dbsurvey.Bz).CompareDoubleWithAccumulatedErrorForBValues(importedBx + importedBy + importedBz);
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
            MxSSurveyVariableConstant.MwdLongCollarName,
            MxSSurveyVariableConstant.MwdInclinationName, MxSSurveyVariableConstant.DepthName,
            MxSSurveyVariableConstant.TemperatureName,
            MxSSurveyVariableConstant.GxName, MxSSurveyVariableConstant.GyName, MxSSurveyVariableConstant.GzName,
            MxSSurveyVariableConstant.BxName, MxSSurveyVariableConstant.ByName, MxSSurveyVariableConstant.BzName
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
                        mapping.Variable.Key != MxSTemplateConstant.SerialNumber)
                    {
                        cellValueInOriginals = GetPropertyValue(mapping.Variable.Value, originalSurvey,
                            ref cellValueInOriginalsDataType);
                    }
                    else if (!string.IsNullOrEmpty(mapping.Variable.Value) &&
                             mapping.Variable.Key == MxSTemplateConstant.SerialNumber)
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
                MxSTemplateConstant.DateVariableName,
                MxSTemplateConstant.TimeVariableName
            };
            string newDateValue = string.Empty;
            string newDateUnit = string.Empty;
            foreach (string columnToMerge in columnsToMerge)
            {
                ImportTemplateColumnMapping item = FindMappingByVariable(selectedTemplate, columnToMerge);
                if (item != null && row[item.ExcelVariable] != DBNull.Value)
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
            if (columnToMerge == MxSTemplateConstant.DateVariableName)
                return MxSConstants.DefaultDatePattern;
            else
                return MxSConstants.DefaultTimePattern;
        }

        private string GetDateOrTimeString(ImportTemplateColumnMapping item, DataRow row)
        {
            if (item.Variable.Key == MxSTemplateConstant.DateVariableName && row[item.ExcelVariable] != null)
            {
                string[] splittedDate = row[item.ExcelVariable].ToString().Split();
                return splittedDate[0];
            }
            else if (item.Variable.Key == MxSTemplateConstant.TimeVariableName && row[item.ExcelVariable] != null)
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
                return newDateTimeValue.ToString(MxSConstants.DefaultDateTimeFormat);
            }
            else if (ConvertToDateTimeIfDouble(dateTimeValue, dateTimeFormat, out newDateTimeValue))
            {
                return newDateTimeValue.ToString(MxSConstants.DefaultDateTimeFormat);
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
                    Expression nCalcExpression = new Expression(valueExpression, EvaluateOptions.IgnoreCase);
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
            string finalExcelFileName = ReplaceFilenameParamters(well, excelFileNamePattern);
            finalExcelFileName = GetLastModifiedFileBasedOnWildcard(inputFolder, finalExcelFileName);
            return finalExcelFileName;
        }

        private static string GetLastModifiedFileBasedOnWildcard(string inputFolder, string finalExcelFileName)
        {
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
            finalExcelFileName = finalExcelFileName.Replace("*", "");
            finalExcelFileName = finalExcelFileName.Replace("?", "");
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
            return finalExcelFileName;
        }
    }
}
