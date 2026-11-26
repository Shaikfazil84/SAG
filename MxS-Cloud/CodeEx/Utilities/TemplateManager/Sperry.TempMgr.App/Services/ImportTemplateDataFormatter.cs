using System;
using System.ComponentModel.Composition;
using System.Data;
using System.Linq;
using System.Text;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Infrastructure.Interfaces.Template;
using MaxSurvey.Core.Infrastructure.Utilities;

namespace Sperry.TempMgr.App
{
    [Export(typeof(IImportTemplateDataFormatter))]
    [PartCreationPolicy(CreationPolicy.NonShared)]
    public class ImportTemplateDataFormatter : IImportTemplateDataFormatter
    {
        public DataTable GetFormattedDataTableForMapping(DataTable rawExcelDataTable)
        {
            DataTable formattedDataTable = DataModelHelper.DeepClone(rawExcelDataTable);
            DataColumn rowColumn = new DataColumn(TemplateConstant.SerialNumberColumn);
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
            foreach (var colValue in dr.ItemArray)
            {
                if (!string.IsNullOrEmpty(colValue.ToString()))
                    return false;
            }
            return true;
        }

        const int ColumnBase = 26;
        const int DigitMax = 7;
        const string Digits = TemplateConstant.ExcelColumnNames;

        private static string IndexToColumn(int index)
        {
            if (index <= 0)
                throw new IndexOutOfRangeException(TemplateConstant.IndexError);

            if (index <= ColumnBase)
                return Digits[index - 1].ToString();

            var sb = new StringBuilder().Append(' ', DigitMax);
            var current = index;
            var offset = DigitMax;
            while (current > 0)
            {
                sb[--offset] = Digits[--current % ColumnBase];
                current /= ColumnBase;
            }
            return sb.ToString(offset, DigitMax - offset);
        }
    }
}
