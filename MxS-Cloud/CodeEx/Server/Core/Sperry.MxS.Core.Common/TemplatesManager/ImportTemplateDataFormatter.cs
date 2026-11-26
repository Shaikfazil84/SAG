using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.ISurveyImporter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.TemplatesManager
{
      public class MxSImportTemplateDataFormatter : IMxSImportTemplateDataFormatter
      {
            public DataTable GetFormattedDataTableForMapping(DataTable rawExcelDataTable)
            {
                  DataTable formattedDataTable = DataModelHelper.DeepClone(rawExcelDataTable);
                  DataColumn rowColumn = new DataColumn(MxSTemplateConstant.SerialNumberColumn);
                  formattedDataTable.Columns.Add(rowColumn);
                  rowColumn.SetOrdinal(0);
                  for (int i = 1; i < formattedDataTable.Columns.Count; i++)
                  {
                        formattedDataTable.Columns[i].ColumnName = IndexToColumn(i);
                  }
                  int rowNumber = 1;
                  int rowIndex = 0;
                  rawExcelDataTable.AsEnumerable().ToList().ForEach(
                      row =>
                      {
                            if (!CheckIfRowEmpty(row))
                            {
                                  formattedDataTable.Rows[rowIndex][0] = rowNumber;
                                  rowNumber++;
                                  rowIndex++;
                            }
                            else
                            {
                                  formattedDataTable.Rows.RemoveAt(rowIndex);
                            }
                      });
                  return formattedDataTable;
            }

            private bool CheckIfRowEmpty(DataRow dr)
            {
                  foreach (object? colValue in dr.ItemArray)
                  {
                        if (!string.IsNullOrEmpty(colValue.ToString()))
                              return false;
                  }
                  return true;
            }

            const int ColumnBase = 26;
            const int DigitMax = 7;
            const string Digits = MxSTemplateConstant.ExcelColumnNames;

            private static string IndexToColumn(int index)
            {
                  if (index <= 0)
                        throw new IndexOutOfRangeException(MxSTemplateConstant.IndexError);

                  if (index <= ColumnBase)
                        return Digits[index - 1].ToString();

                  StringBuilder sb = new StringBuilder().Append(' ', DigitMax);
                  int current = index;
                  int offset = DigitMax;
                  while (current > 0)
                  {
                        sb[--offset] = Digits[--current % ColumnBase];
                        current /= ColumnBase;
                  }
                  return sb.ToString(offset, DigitMax - offset);
            }
      }
}
