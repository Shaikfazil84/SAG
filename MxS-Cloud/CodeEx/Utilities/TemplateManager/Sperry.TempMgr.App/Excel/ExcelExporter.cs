using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Interfaces.Excel;


namespace Sperry.TempMgr.App.Excel
{
    [Export(typeof(IExcelExporter)), PartCreationPolicy(CreationPolicy.NonShared)]
    public class ExcelExporter : IExcelExporter
    {
        internal const char ExcelColumnStartChar = ExcelConstant.ExcelColumnStartChar;
        internal const int ExcelRowStartIndex = ExcelConstant.ExcelRowStartIndex;

        public void ExportToFile(IList<string[]> datas, string fileName, string sheetName = "Sheet1")
        {
            using (var wb = new XLWorkbook())
            {
                wb.Worksheets.Add(sheetName);
                var ws = wb.Worksheets.First();
                var rowIndex = ExcelRowStartIndex;
                foreach (var row in datas)
                {
                    for (var i = 0; i < row.Length; i++)
                    {
                        AssignCellValue(ws, rowIndex, row, i);
                    }
                    rowIndex++;
                }
                wb.SaveAs(fileName);
            }
        }

        private static void AssignCellValue(IXLWorksheet ws, int rowIndex, string[] row, int i)
        {
            int first = i % 26;
            int second = i / 26;
            string cellIndex = ((char) (ExcelColumnStartChar + first)).ToString();
            if (second > 0)
                cellIndex = (char) (ExcelColumnStartChar + second - 1) + cellIndex;
            ws.Cells(cellIndex + rowIndex.ToInvariantString()).Value = row[i];
        }

        public void ExportToFileByTemplate(byte[] template, IList<string[]> datas, string fileName, string sheetName,
            char excelStartColumn = ExcelColumnStartChar, int excelStartIndex = ExcelRowStartIndex)
        {
            ExportToFileByTemplate(template, datas, fileName,
                (wb) => FindSheet(sheetName, wb),
                excelStartColumn, excelStartIndex);
        }

        private IXLWorksheet FindSheet(string sheetName, XLWorkbook wb)
        {
            if (string.IsNullOrEmpty(sheetName)) throw new ArgumentNullException("sheetName");
            var found = wb.Worksheets.FirstOrDefault(item => item.Name == sheetName);
            if (found == null) throw new ArgumentException(sheetName);
            return found;
        }

        private void ExportToFileByTemplate(byte[] template, IList<string[]> datas, string fileName,
            Func<XLWorkbook, IXLWorksheet> findSheetFunc,
            char excelStartColumn, int excelStartIndex)
        {
            using (var stream = new MemoryStream(template))
            {
                using (var wb = new XLWorkbook(stream))
                {
                    var ws = findSheetFunc(wb);
                    var rowIndex = excelStartIndex;
                    foreach (var row in datas)
                    {
                        for (var i = 0; i < row.Length; i++)
                        {
                            AssignCellValue(ws, rowIndex, row, i);
                        }
                        rowIndex++;
                    }
                    wb.SaveAs(fileName);
                }
            }
        }
    }
}
