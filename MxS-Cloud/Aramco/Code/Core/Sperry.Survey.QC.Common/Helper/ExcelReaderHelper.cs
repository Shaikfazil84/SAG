using ClosedXML.Excel;
using Sperry.Survey.QC.Common.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Sperry.Survey.QC.Common.Helper
{
    public static class ExcelReaderHelper
    {
        public static (List<T>, Dictionary<string, string>) ReadSheetWithHeaders<T>(string path) where T : new()
        {
            string sheetName = "Sheet1";
            using (var workbook = new XLWorkbook(path))
            {
                var worksheet = workbook.Worksheet(sheetName)
                                ?? throw new ArgumentException($"Worksheet '{sheetName}' not found.");

                var lastRow = worksheet.LastRowUsed().RowNumber();
                var lastColumn = worksheet.LastColumnUsed().ColumnNumber();

                var headers = new Dictionary<int, string>();
                var units = new Dictionary<string, string>();
                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                          .ToDictionary(p => p.Name, p => p, StringComparer.OrdinalIgnoreCase);

                var dataList = new List<T>();

                for (int col = 1; col <= lastColumn; col++)
                {
                    string header = worksheet.Cell(1, col).GetValue<string>()?.Trim();
                    if (!string.IsNullOrEmpty(header) && properties.ContainsKey(header))
                    {
                        headers[col] = header;
                    }
                }

                for (int col = 1; col <= lastColumn; col++)
                {
                    if (headers.ContainsKey(col))
                    {
                        units[headers[col]] = worksheet.Cell(2, col).GetValue<string>()?.Trim();
                    }
                }

                for (int row = 3; row <= lastRow; row++)
                {
                    var data = new T();
                    foreach (var kvp in headers)
                    {
                        int col = kvp.Key;
                        string propertyName = kvp.Value;
                        var property = properties[propertyName];
                        object value;
                        string unit = units.ContainsKey(propertyName) ? units[propertyName] : "";

                        if (property.PropertyType == typeof(double))
                        {
                            double numericValue = worksheet.Cell(row, col).GetDouble();
                            if (unit == "[m]")
                            {
                                numericValue *= 3.28084;
                            }
                            value = numericValue;
                        }
                        else if (property.PropertyType == typeof(DateTime))
                        {
                            value = worksheet.Cell(row, col).GetDateTime();
                        }
                        else
                        {
                            value = Convert.ChangeType(worksheet.Cell(row, col).GetValue<string>(), property.PropertyType);
                        }
                        property.SetValue(data, value);
                    }
                    dataList.Add(data);
                }
                return (dataList, units);
            }
        }
    }
}
