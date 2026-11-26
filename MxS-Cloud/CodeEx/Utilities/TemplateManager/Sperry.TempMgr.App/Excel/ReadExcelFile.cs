using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Data;
using System.IO;
using Excel;

using MaxSurvey.Core.Common.Interfaces.Excel;


namespace Sperry.TempMgr.App.Excel
{
    [Export(typeof(IExcelApplicationReader)), PartCreationPolicy(CreationPolicy.NonShared)]
    public class ReadExcelFile : IExcelApplicationReader
    {
        public DataSet ReadAllSheetsFromExcel(string fileName)
        {
            DataSet excelDataSet;
            using (var stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                IExcelDataReader reader = null;
                var file = new FileInfo(fileName);
                var extension = file.Extension.ToLower();
                if (extension == ".xls")
                {
                    reader = ExcelReaderFactory.CreateBinaryReader(stream);
                }
                else if (extension == ".xlsx" || extension == ".xlsm")
                {
                    reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                }
                else
                {
                    //Lijun should throw not supported exception
                    throw new NotSupportedException(file.Extension);
                }
                if (!reader.IsValid && reader.ExceptionMessage != null)
                {
                    throw new NotSupportedException(reader.ExceptionMessage);
                }
                excelDataSet = reader.AsDataSet(true);
            }
            return excelDataSet;
        }

        public IList<string> GetExcelSheets(DataTableCollection excelDataTables)
        {
            var tableList = new List<string>();
            foreach (var table in excelDataTables)
            {
                tableList.Add(table.ToString());
            }
            return tableList;
        }
    }
}
