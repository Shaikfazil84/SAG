using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;
using Sperry.MxS.Core.Common.Interfaces.ISurveyImporter;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.Core.Common.ImportSurveys;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Constants;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using NPOI.HSSF.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using CellType = NPOI.SS.UserModel.CellType;

namespace Sperry.MxS.Processor.Services
{
    public class MxSServerExcelImportService : IMxSServerExcelImportService
    {
        private IMxSImportTemplateDataFormatter _importTemplateDataFormatter;
        private IMxSPreviewHelperService _previewHelperService;
        private object _lock = new object();

        public MxSServerExcelImportService(IMxSImportTemplateDataFormatter importTemplateDataFormatter,
                                                IMxSPreviewHelperService previewHelperService)
        {
            _importTemplateDataFormatter = importTemplateDataFormatter;
            _previewHelperService = previewHelperService;
        }

        public DataTable ImportSurveysToDataTable(string fullFilePath, Well importToWell, ImportTemplateConfiguration selectedImportTemplate, ref string errorMessage)
        {
            lock (_lock)
            {
                DataSet? dataSet = null;
                if (Path.GetExtension(fullFilePath) == ".xls")
                {
                    dataSet = ReadAllExcelSheetsFromXLS(fullFilePath);
                }
                else
                {
                    dataSet = ReadAllSheetsFromExcel(fullFilePath);
                }
                if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables.Contains(selectedImportTemplate.SelectedSheet))
                {
                    DataTable dataTable = new DataTable();
                    DataTable formattedDataTableForMapping = _importTemplateDataFormatter.GetFormattedDataTableForMapping(dataSet.Tables[selectedImportTemplate.SelectedSheet]);

                    if (formattedDataTableForMapping.Rows.Count == 0)
                    {
                        errorMessage = MxSTemplateConstant.SheetExistingErrorMessage;
                        return null;
                    }

                    dataTable = LoadAndFormatData(formattedDataTableForMapping, selectedImportTemplate, importToWell);
                    bool isValidationOk = true;
                    DataTable result = _previewHelperService.FormatDataTableForPreview(dataTable, selectedImportTemplate, importToWell, ref isValidationOk);
                    if (!isValidationOk)
                    {
                        errorMessage = "Validation errors while importing surveys";
                    }
                    return result;
                }
                else
                {
                    errorMessage = MxSTemplateConstant.SheetExistingErrorMessage;
                }
                return null;
            }
        }

        public DataTable ImportIfsSurveysToDataTable(string fullFilePath, Well importToWell, ImportTemplateConfiguration selectedImportTemplate, ref string errorMessage)
        {
            lock (_lock)
            {
                DataSet? dataSet = null;
                if (Path.GetExtension(fullFilePath) == ".xls")
                {
                    dataSet = ReadAllExcelSheetsFromXLS(fullFilePath);
                }
                else
                {
                    dataSet = ReadAllSheetsFromExcelPreserveColumns(fullFilePath);
                }
                if (dataSet != null && dataSet.Tables.Count > 0 && dataSet.Tables.Contains(selectedImportTemplate.SelectedSheet))
                {
                    DataTable dataTable = new DataTable();
                    DataTable formattedDataTableForMapping = _importTemplateDataFormatter.GetFormattedDataTableForMapping(dataSet.Tables[selectedImportTemplate.SelectedSheet]);

                    if (formattedDataTableForMapping.Rows.Count == 0)
                    {
                        errorMessage = MxSTemplateConstant.SheetExistingErrorMessage;
                        return null;
                    }

                    // S.No column is at index 0; actual Excel columns start at index 1.
                    int excelColumnCount = formattedDataTableForMapping.Columns.Count - 1;
                    if (excelColumnCount < 2)
                    {
                        errorMessage = "The uploaded Excel file does not match the assigned template. At least 2 data columns (Depth and Inclination) are required.";
                        return null;
                    }

                    dataTable = LoadAndFormatData(formattedDataTableForMapping, selectedImportTemplate, importToWell);
                    bool isValidationOk = true;
                    DataTable result = _previewHelperService.FormatIfsDataTableForPreview(dataTable, selectedImportTemplate, importToWell, ref isValidationOk);

                    // A mandatory IFS column (Depth / MWD Inc) that is entirely empty means the file doesn't match the assigned template.
                    string mandatoryColumnError = string.Empty;
                    if (!_previewHelperService.ValidateIfsMandatoryColumnData(result, ref mandatoryColumnError))
                    {
                        errorMessage = mandatoryColumnError;
                        return null;
                    }

                    if (!isValidationOk)
                    {
                        errorMessage = "Validation errors while importing surveys";
                    }
                    return result;
                }
                else
                {
                    errorMessage = MxSTemplateConstant.SheetExistingErrorMessage;
                }
                return null;
            }
        }

        public List<string> GetColumns(DataTable formattedPreviewSurveyData)
        {
            List<string> list = new List<string>();
            foreach (DataColumn column in formattedPreviewSurveyData.Columns)
            {
                list.Add(GetColumnHeader(column.ColumnName));
            }

            return list;
        }

        private string GetColumnHeader(string header)
        {
            string text = header.ToString();
            if (!string.IsNullOrEmpty(text) && _previewHelperService.ColumnHeaderDictionary.Keys.Contains(text) && !_previewHelperService.ColumnHeaderDictionary[text].Equals("unitless"))
            {
                header = header + " (" + _previewHelperService.ColumnHeaderDictionary[text] + ")";
            }

            return header;
        }

        public IEnumerable<SurveyRow<ResultSurveyValue>> GetRows(DataTable formattedPreviewSurveyData)
        {
            List<SurveyRow<ResultSurveyValue>> list = new List<SurveyRow<ResultSurveyValue>>();
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            foreach (DataColumn column in formattedPreviewSurveyData.Columns)
            {
                dictionary.Add(column.ColumnName, column.Ordinal);
            }

            foreach (DataRow row in formattedPreviewSurveyData.Rows)
            {
                SurveyRow<ResultSurveyValue> surveyRow = new SurveyRow<ResultSurveyValue>();
                foreach (int value in dictionary.Values)
                {
                    if (value >= 0 && row[value] is PreviewCellModel)
                    {
                        PreviewCellModel previewCellModel = (PreviewCellModel)row[value];
                        ResultSurveyValue resultSurveyValue = new ResultSurveyValue
                        {
                            Value = previewCellModel.CellValue,
                            ToolTip = previewCellModel.CellToolTip,
                            State = MxSImportState.None
                        };
                        if (previewCellModel.HasError)
                        {
                            resultSurveyValue.State = MxSImportState.Error;
                        }
                        else if (!string.IsNullOrEmpty(previewCellModel.CellToolTip))
                        {
                            resultSurveyValue.State = MxSImportState.Warning;
                        }
                        else if (dictionary.TryGetValue(MxSConstant.columnName, out int dateAndTimeIndex) && previewCellModel.CellValue == string.Empty && (!dictionary.TryGetValue(MxSConstant.serialNumber, out int serialNumberIndex)))
                        {
                            resultSurveyValue.Value = previewCellModel.CellValue = MxSConstant.minDateTime;
                        }
                        surveyRow.Values.Add(resultSurveyValue);
                    }
                    else
                    {
                        surveyRow.Values.Add(new ResultSurveyValue
                        {
                            Value = "",
                            ToolTip = "",
                            State = MxSImportState.None
                        });
                    }
                }
                list.Add(surveyRow);
            }
            return list;
        }

        public DataSet ReadAllSheetsFromExcel(string fileName)
        {
            var dataSet = new DataSet();

            using (var workbook = new XLWorkbook(fileName))
            {
                foreach (IXLWorksheet worksheet in workbook.Worksheets)
                {
                    var dataTable = new DataTable(worksheet.Name);

                    var rows = worksheet.RowsUsed().ToList();
                    if (rows.Count > 0)
                    {
                        var maxColumns = rows.Max(row => row.CellsUsed().Count());

                        for (int columnIndex = 1; columnIndex <= maxColumns; columnIndex++)
                        {
                            dataTable.Columns.Add("Column" + columnIndex, typeof(object));
                        }
                        foreach (var row in rows)
                        {
                            var newRow = dataTable.NewRow();
                            for (int columnIndex = 1; columnIndex <= maxColumns; columnIndex++)
                            {
                                var cell = row.Cell(columnIndex);
                                newRow[columnIndex - 1] = GetCellValue(cell);
                            }
                            dataTable.Rows.Add(newRow);
                        }
                    }
                    dataSet.Tables.Add(dataTable);
                }
            }
            return dataSet;
        }

        // Uses positional column index to preserve empty intermediate columns.
        public DataSet ReadAllSheetsFromExcelPreserveColumns(string fileName)
        {
            var dataSet = new DataSet();

            using (var workbook = new XLWorkbook(fileName))
            {
                foreach (IXLWorksheet worksheet in workbook.Worksheets)
                {
                    var dataTable = new DataTable(worksheet.Name);

                    var rows = worksheet.RowsUsed().ToList();
                    if (rows.Count > 0)
                    {
                        var maxColumns = rows.Max(row => row.LastCellUsed()?.Address.ColumnNumber ?? 0);

                        for (int columnIndex = 1; columnIndex <= maxColumns; columnIndex++)
                        {
                            dataTable.Columns.Add("Column" + columnIndex, typeof(object));
                        }
                        foreach (var row in rows)
                        {
                            var newRow = dataTable.NewRow();
                            for (int columnIndex = 1; columnIndex <= maxColumns; columnIndex++)
                            {
                                var cell = row.Cell(columnIndex);
                                newRow[columnIndex - 1] = GetCellValue(cell);
                            }
                            dataTable.Rows.Add(newRow);
                        }
                    }
                    dataSet.Tables.Add(dataTable);
                }
            }
            return dataSet;
        }

        private object GetCellValue(IXLCell cell)
        {
            if (cell.DataType == XLDataType.Text)
            {
                return cell.GetString();
            }
            else if (cell.DataType == XLDataType.DateTime)
            {
                if (cell.TryGetValue(out DateTime dateTimeValue))
                {
                    return dateTimeValue;
                }
                else
                {
                    return null;
                }
            }
            else if (cell.DataType == XLDataType.Number)
            {
                if (cell.TryGetValue(out double numericValue))
                {
                    return numericValue;
                }
                else
                {
                    return null;
                }
            }
            else if (cell.DataType == XLDataType.Boolean)
            {
                if (cell.TryGetValue(out bool boolValue))
                {
                    return boolValue;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }

        public DataSet ReadAllExcelSheetsFromXLS(string fileName)
        {
            using (var xlsWorkbook = new HSSFWorkbook(File.OpenRead(fileName)))
            {
                using (var xlsxWorkbook = new XSSFWorkbook())
                {
                    DataSet dataSet = new DataSet();

                    for (int i = 0; i < xlsWorkbook.NumberOfSheets; i++)
                    {
                        try
                        {
                            var xlsSheet = xlsWorkbook.GetSheetAt(i);
                            var xlsxSheet = xlsxWorkbook.CreateSheet(xlsSheet.SheetName);

                            DataTable dataTable = new DataTable(xlsSheet.SheetName);

                            // Calculate max columns across ALL rows, not just the first row
                            int maxColumns = 0;
                            for (int rowIndex = 0; rowIndex <= xlsSheet.LastRowNum; rowIndex++)
                            {
                                var row = xlsSheet.GetRow(rowIndex);
                                if (row != null && row.LastCellNum > maxColumns)
                                {
                                    maxColumns = row.LastCellNum;
                                }
                            }

                            for (int columnIndex = 0; columnIndex < maxColumns; columnIndex++)
                            {
                                dataTable.Columns.Add("Column" + (columnIndex + 1), typeof(object));
                            }

                            var firstRow = xlsSheet.GetRow(0);

                            if (firstRow != null)
                            {
                                var dataRow = dataTable.NewRow();
                                for (int k = 0; k < firstRow.LastCellNum; k++)
                                {
                                    var xlsCell = firstRow.GetCell(k);
                                    if (xlsCell != null)
                                    {
                                        dataRow[k] = xlsCell.ToString();
                                    }
                                }
                                dataTable.Rows.Add(dataRow);
                            }

                            for (int j = 1; j <= xlsSheet.LastRowNum; j++)
                            {
                                var xlsRow = xlsSheet.GetRow(j);

                                if (xlsRow != null && xlsRow.Cells.Any(cell => !string.IsNullOrWhiteSpace(cell.ToString())))
                                {
                                    var dataRow = dataTable.NewRow();

                                    for (int k = 0; k < xlsRow.LastCellNum; k++)
                                    {
                                        var xlsCell = xlsRow.GetCell(k);

                                        if (xlsCell != null)
                                        {
                                            if (xlsCell.CellType == NPOI.SS.UserModel.CellType.Numeric)
                                            {
                                                if (DateUtil.IsCellDateFormatted(xlsCell))
                                                {
                                                    DateTime dateTime = xlsCell.DateCellValue;
                                                    if (dateTime.Date == new DateTime(1899, 12, 31))
                                                    {
                                                        string formattedTime = dateTime.ToString("HH:mm:ss");
                                                        dataRow[k] = formattedTime;
                                                    }
                                                    else
                                                    {
                                                        string formattedDateTime = "";
                                                        if (dateTime.ToString("HH:mm:ss") == "00:00:00")
                                                        {
                                                            formattedDateTime = dateTime.ToString("yyyy-MM-dd");
                                                        }
                                                        else
                                                        {
                                                            formattedDateTime = xlsCell.DateCellValue.ToString("yyyy-MM-ddTHH:mm:ss");
                                                        }
                                                        dataRow[k] = formattedDateTime;
                                                    }
                                                }
                                                else
                                                {
                                                    dataRow[k] = xlsCell.NumericCellValue;
                                                }
                                            }
                                            else if (xlsCell.CellType == NPOI.SS.UserModel.CellType.Boolean)
                                            {
                                                dataRow[k] = xlsCell.BooleanCellValue;
                                            }
                                            else if (xlsCell.CellType == NPOI.SS.UserModel.CellType.Formula)
                                            {
                                                dataRow[k] = xlsCell.DateCellValue.ToString("yyyy-MM-ddTHH:mm:ss");
                                            }
                                            else
                                            {
                                                dataRow[k] = xlsCell.ToString();
                                            }
                                        }
                                    }
                                    dataTable.Rows.Add(dataRow);
                                }
                            }

                            dataSet.Tables.Add(dataTable);
                        }
                        catch (Exception ex)
                        {
                            return dataSet;
                        }
                    }

                    return dataSet;
                }
            }
        }


        public DataTable LoadAndFormatData(DataTable excelData, ImportTemplateConfiguration selectedImportTemplate, Well currentWell)
        {
            try
            {
                if (excelData.Rows.Count > 0)
                {
                    DataColumn dataColumn = new DataColumn("RowSelectionColumn", typeof(bool));
                    dataColumn.DefaultValue = true;
                    excelData.Columns.Add(dataColumn);
                    dataColumn.SetOrdinal(0);
                    selectedImportTemplate.UnitSystem = currentWell.UnitSystem.ToString();
                }

                return excelData;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
