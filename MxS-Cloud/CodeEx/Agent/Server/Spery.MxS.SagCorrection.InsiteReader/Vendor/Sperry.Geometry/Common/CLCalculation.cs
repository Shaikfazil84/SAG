using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Threading.Tasks;
using Halliburton.INSITE.ClassAdi;

namespace CLModel
{
    public class CLCalculation
    {
        public string CName { get; set; }  // collar name
        public double BM { get; set; }  // Bending moment
        public double Incl { get; set; } // Inclination
        public double Dls { get; set; }  // Dog leg severity
        public double Loc { get; set; }  // Collar location
        public double CLife { get; set; } // Collar life, base life before Dt
        public double Dt { get; set; } // interval to calculate the number of cycles, unit in minute
        public double NumCycleFailure { get; set; } // number of cycles to failure
        public double NumCycleInterval { get; set; } // number of cycles during interval
        public double RPM { get; set; } // Average RPM  to calculate NumCycleInterval
        public double ULife { get; set; } // used life during Dt
        public AdiDB DB { get; set; }
        public string aWell { get; set; }
        public string aRun { get; set; }

        public double[] BMArray { get; set; }
        public double[] CycleArray { get; set; }

        public double ReadCollarInitLife()
        {
            if (DB != null)
            {
                AdiDataSet ds = new AdiDataSet(DB, "Regulus Info", "",
                AdiRecord.OpenMode.Write | AdiRecord.OpenMode.NoTruncate | AdiRecord.OpenMode.Create,
                false,
                true,
                true);// Relaxed mode: Variable will not be loaded automatically./

                ds.Well = aWell;
                ds.Run = aRun;

                ds.Well = aWell;
                ds.Run = aRun;

                if (ds.Open())
                {
                    object obj = null;

                    //read bag data for variable "Gamma Ray A".
                    if (ds.ReadBagData(ref obj, "Start Life", AdiVariable.VariableType.VT_FLOAT, "Percent"))
                    {
                        CLife = Convert.ToDouble(obj)/100;
                    }
                    
                    //read bag data for variable "Depth".
                    if (ds.ReadBagData(ref obj, "Actual Life", AdiVariable.VariableType.VT_FLOAT, "Percent"))
                    {

                    }

                    if (ds.ReadBagData(ref obj, "Name", AdiVariable.VariableType.VT_STRING, "Unitless"))
                    {
                        string sname = Convert.ToString(obj);
                    }
                    ds.Close();

                }
                ds.Dispose();
            }
 
            return CLife;
        }

        public double WriteCollarInitLife(double life)
        {
            if (DB != null)
            {
                AdiDataSet ds = new AdiDataSet(DB, "Regulus Info", "",
                AdiRecord.OpenMode.Write | AdiRecord.OpenMode.NoTruncate | AdiRecord.OpenMode.Create,
                false,
                true,
                true);// Relaxed mode: Variable will not be loaded automatically./

                ds.Well = aWell;
                ds.Run = aRun;

                if (ds.Open())
                {
                    //write bag data for variable "Gamma Ray A".
                    ds.WriteBagData(90, "Start Life", AdiVariable.VariableType.VT_FLOAT, "Percent");
                    //write bag data for variable "Depth".
                    ds.WriteBagData(life, "Actual Life", AdiVariable.VariableType.VT_DOUBLE, "Percent");
                    ds.WriteBagData("Regulus 1", "Name", AdiVariable.VariableType.VT_STRING, "Unitless");
                    ds.Close();
                }
                ds.Dispose();
            }
            double initLife = CLife;
            return CLife;
        }
        public CLCalculation()
        {
            Loc = double.MaxValue;
            BM = 0.0;
            Incl = 0.0;
            Dls = 0.0;
            CLife = 1.0;
            Dt = 0.0;
            NumCycleFailure = double.MaxValue;
            NumCycleInterval = 0.0;
            RPM = 0.0;
            ULife = 0.0;
        }

        //public static DataTable ImportSheet(string fileName)
        //{
        //    var datatable = new DataTable();
        //    var workbook = new XLWorkbook(fileName);
        //    var xlWorksheet = workbook.Worksheet(1);
        //    var range = xlWorksheet.Range(xlWorksheet.FirstCellUsed(), xlWorksheet.LastCellUsed());

        //    var col = range.ColumnCount();
        //    var row = range.RowCount();

        //    //if a datatable already exists, clear the existing table 
        //    datatable.Clear();
        //    for (var i = 1; i <= col; i++)
        //    {
        //        var column = xlWorksheet.Cell(1, i);
        //        datatable.Columns.Add(column.Value.ToString());
        //    }

        //    var firstHeadRow = 0;
        //    foreach (var item in range.Rows())
        //    {
        //        if (firstHeadRow != 0)
        //        {
        //            var array = new object[col];
        //            for (var y = 1; y <= col; y++)
        //            {
        //                array[y - 1] = item.Cell(y).Value;
        //            }

        //            datatable.Rows.Add(array);
        //        }
        //        firstHeadRow++;
        //    }
        //    return datatable;
        //}

        // this method need to be implemented after we get the lookup tables

        /// <summary>
        /// Imports Data from Microsoft Excel File.
        /// </summary>
        /// <param name="FileName">Filename from which data need to import</param>
        /// <returns>List of DataTables, based on the number of sheets</returns>
        private List<DataTable> ImportExcel(string FileName)
        {
            List<DataTable> _dataTables = new List<DataTable>();
            string _ConnectionString = string.Empty;
            string _Extension = Path.GetExtension(FileName);
            //Checking for the extensions, if XLS connect using Jet OleDB
            if (_Extension.Equals(".xls", StringComparison.CurrentCultureIgnoreCase))
            {
                _ConnectionString =
                    "Provider=Microsoft.Jet.OLEDB.4.0; Data Source={0};Extended Properties=Excel 8.0";
            }
            //Use ACE OleDb
            else if (_Extension.Equals(".xlsx", StringComparison.CurrentCultureIgnoreCase))
            {
                _ConnectionString =
                    "Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties=Excel 8.0";
            }

            DataTable dataTable = null;

            using (OleDbConnection oleDbConnection =
                new OleDbConnection(string.Format(_ConnectionString, FileName)))
            {
                oleDbConnection.Open();
                //Getting the meta data information.
                //This DataTable will return the details of Sheets in the Excel File.
                DataTable dbSchema = oleDbConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables_Info, null);
                foreach (DataRow item in dbSchema.Rows)
                {
                    //reading data from excel to Data Table
                    using (OleDbCommand oleDbCommand = new OleDbCommand())
                    {
                        oleDbCommand.Connection = oleDbConnection;
                        oleDbCommand.CommandText = string.Format("SELECT * FROM [{0}]",
                            item["TABLE_NAME"].ToString());
                        using (OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter())
                        {
                            oleDbDataAdapter.SelectCommand = oleDbCommand;
                            dataTable = new DataTable(item["TABLE_NAME"].ToString());
                            oleDbDataAdapter.Fill(dataTable);
                            _dataTables.Add(dataTable);
                        }
                    }
                }
            }
            return _dataTables;
        }

        public void ImportBMCycle(string filePath)
        {

            List<DataTable> worksheets = ImportExcel(filePath);
            foreach (var item in worksheets)
            {
                List<double> itemBM = new List<double>();
                List<double> itemCycle = new List<double>();
                double bm;
                double cycle;
                foreach (DataRow row in item.Rows)
                {
                    string dr = row[0].ToString();
                    string sname = worksheets[0].ToString();
                    bm = Convert.ToDouble(row[1]);
                    cycle = Convert.ToDouble(row[0]);
                    itemBM.Add(bm);
                    itemCycle.Add(cycle);
                    //add to array
                }
                BMArray = itemBM.ToArray();
                CycleArray = itemCycle.ToArray();
            }
        }

        private double LinearInterpretation(double x1, double y1, double x2, double y2, double x)
        {
            double y;
            double m = (y2 - y1) / (x2 - x1);
            double b = (y1 * x2 - y2 * x1) / (x2 - x1);
            y = m * x + b;

            return y;
        }
        private int FindArrayIndex(double bm)
        {
            int idx = 0;
            int arrayLength = BMArray.Length;

            for (int i=0; i< arrayLength; i++)
            {
                if (BMArray[i] < bm)
                {
                    idx = i;
                    break;
                }
            }

            return idx;
        }
        private double FindBMCycle(double bm)
        {
            double cycle = 0;
            int arrayLength = BMArray.Length;

            if (bm >= BMArray[0])
            {
                cycle = CycleArray[0];
            }
            else if (bm <= BMArray[arrayLength - 1])
            {
                cycle = CycleArray[arrayLength - 1];
            }
            else
            {
                int idx = FindArrayIndex(bm);
                cycle = LinearInterpretation(BMArray[idx-1],CycleArray[idx-1],BMArray[idx], CycleArray[idx], bm);
            }
            return cycle;
        }
        private double CycleLifeLookup(double bm, double incl, double dls)
        {
            double numCycleFailure = 100000;
            if (BMArray.Length > 0)
            {
                numCycleFailure = FindBMCycle(bm);
            }
            return numCycleFailure;
        }
        public double LifeCalculate()
        {
            try
            {
                NumCycleFailure = CycleLifeLookup(BM, Incl, Dls);
                NumCycleInterval = Dt * RPM;
                ULife = NumCycleInterval / NumCycleFailure;
                CLife = CLife - ULife;
            }
            catch
            {

            }
            return CLife;
        }

        public double LifeCalculate(double bm, double incl, double dls, double dt, double rpm)
        {
            BM = bm;
            Incl = incl;
            Dls = dls;
            Dt = dt;
            RPM = rpm;

            CLife = LifeCalculate();

            return CLife;
        }

        public void WriteRTCollarLife()
        {
            if (DB != null)
            {
                AdiDataSet ds1 = new AdiDataSet(DB, "RT Collar Life", "",
                AdiRecord.OpenMode.Write | AdiRecord.OpenMode.NoTruncate | AdiRecord.OpenMode.Create,
                false,
                true,
                true);// Relaxed mode: Variable will not be loaded automatically./

                ds1.Well = aWell;
                ds1.Run = aRun;

                if (ds1.Open())
                {
                    //write bag data for variable "Gamma Ray A".
                    ds1.WriteBagData(90, "Start Life", AdiVariable.VariableType.VT_FLOAT, "Percent");
                    //write bag data for variable "Depth".
                    ds1.WriteBagData(70, "Actual Life", AdiVariable.VariableType.VT_DOUBLE, "Percent");
                    ds1.WriteBagData("Regulus 1", "Name", AdiVariable.VariableType.VT_STRING, "Unitless");
                    ds1.Close();
                }
                ds1.Dispose();
            }

            return;
        }
    }
}
