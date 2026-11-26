//using Sperry.MxS.Core.Common.Interfaces.ISurveyImporter;
//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Sperry.MxS.Core.Common.TemplatesManager
//{
//    public class ReadExcelFile : IMxSExcelApplicationReader
//    {
//        public DataSet ReadAllSheetsFromExcel(string fileName)
//        {
//            DataSet excelDataSet;
//            using (FileStream? stream = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
//            {
//                IExcelDataReader reader = null;
//                FileInfo file = new FileInfo(fileName);
//                string? extension = file.Extension.ToLower();
//                if (extension == ".xls")
//                {
//                    reader = ExcelReaderFactory.CreateBinaryReader(stream);
//                }
//                else if (extension == ".xlsx" || extension == ".xlsm")
//                {
//                    reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
//                }
//                else
//                {
//                    //Lijun should throw not supported exception
//                    throw new NotSupportedException(file.Extension);
//                }
//                if (!reader.IsValid && reader.ExceptionMessage != null)
//                {
//                    throw new NotSupportedException(reader.ExceptionMessage);
//                }
//                excelDataSet = reader.AsDataSet(true);
//            }
//            return excelDataSet;
//        }

//        public IList<string> GetExcelSheets(DataTableCollection excelDataTables)
//        {
//            List<string> tableList = new List<string>();
//            foreach (object? table in excelDataTables)
//            {
//                tableList.Add(table.ToString());
//            }
//            return tableList;
//        }
//    }
//}
