using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;
using System.Text;
using Sperry.Drilling;
using System.Threading;
using Sperry.NetInsiteBase;
using Halliburton.INSITE.ClassAdi;
using System.Globalization;
using Sperry;
using Sperry.Drilling30;


namespace Sperry.Drilling
{
    public class MudReader : BaseFunctions,IDisposable    
    {
        private AdiDB m_AdiDB = null;
        private DataTable dtMud;
        private List<string> mudList = new List<string>();
        
        public MudReader(AdiDB adiDB)
        {
            m_AdiDB = adiDB;
            this.dtMud = new System.Data.DataTable("tblMud");

            dtMud.Columns.Add("TimeDate", typeof(System.DateTime));
            dtMud.Columns.Add("Els", typeof(double));
            dtMud.Columns.Add("Depth", typeof(double));
            dtMud.Columns.Add("Gel10sec", typeof(double));
            dtMud.Columns.Add("Gel10min", typeof(double));
            dtMud.Columns.Add("Gel30sec", typeof(double));
            dtMud.Columns.Add("Gel30min", typeof(double));
            dtMud.Columns.Add("pH", typeof(double));
            dtMud.Columns.Add("Solids", typeof(double));
            dtMud.Columns.Add("Sand", typeof(double));
            dtMud.Columns.Add("Oil", typeof(double));
            dtMud.Columns.Add("FlowIndex", typeof(double));
            dtMud.Columns.Add("Consistency", typeof(double));
            dtMud.Columns.Add("Chloride", typeof(double));
            dtMud.Columns.Add("FluidLoss", typeof(double));
            dtMud.Columns.Add("MudWtIn", typeof(double));
            dtMud.Columns.Add("MudCompany", typeof(string));
            dtMud.Columns.Add("MudName", typeof(string));
            dtMud.Columns.Add("MudDesc", typeof(string));
            dtMud.Columns.Add("FluidType", typeof(string));
            dtMud.Columns.Add("FluidDesc", typeof(string));
            dtMud.Columns.Add("MudWtOut", typeof(double));
            dtMud.Columns.Add("PV", typeof(double));
            dtMud.Columns.Add("YP", typeof(double)); 
            dtMud.Columns.Add("FVIn", typeof(double));
            dtMud.Columns.Add("FVOut", typeof(double));
            dtMud.Columns.Add("FlowLine", typeof(string));
            dtMud.Columns.Add("TempMudOut", typeof(double));
            dtMud.Columns.Add("Water", typeof(double));
            dtMud.Columns.Add("MudOWRDesc", typeof(string));

            dtMud.Columns["TimeDate"].AllowDBNull = false;
            dtMud.Columns["Els"].AllowDBNull = false;
            dtMud.Columns["FlowIndex"].Caption = "n";



            mudList.Add("Mud Name");
            mudList.Add("Mud Company");
            mudList.Add("Mud Desc");
            mudList.Add("Fluid Type");
            mudList.Add("Fluid Desc");
            mudList.Add("Dens Mud In");
            mudList.Add("Mud Viscosity");
            mudList.Add("Mud Visc In");
            mudList.Add("Mud PV");
            mudList.Add("Yield Point");
            mudList.Add("Mud YP");
            mudList.Add("Mud Gel 10 Sec");
            mudList.Add("Mud Gel 10 Min");
            mudList.Add("Mud Gel 30 Sec");
            mudList.Add("Mud Gel 30 Min");
            mudList.Add("Fluid Loss");
            mudList.Add("Mud Filtrate");
            mudList.Add("Mud pH");
            mudList.Add("Mud Solids %");
            mudList.Add("Run Mud Solids%");
            mudList.Add("Mud Sand %");
            mudList.Add("Run Mud Sand %");
            mudList.Add("Mud Oil %");
            mudList.Add("Run Mud Oil %");
            mudList.Add("Mud Chlorides");
            mudList.Add("Mud Water %");
            mudList.Add("Run Mud OWR");
            mudList.Add("Flowline/Pit");
            mudList.Add("Dens Mud Out");
            mudList.Add("Mud Visc Out");
            mudList.Add("Dens Mud Min");
            mudList.Add("Dens Mud Max");

            
        }


        ~MudReader()
        {
            dtMud.Clear();
            mudList.Clear();
        }

        public void Dispose()
        {
            dtMud.Clear();
        }


        public List<string> GetBagDataList
        {
            get
            {
                return new List<string>(mudList.ToArray());
            }
        }

        public void LoadMud(string Well)
        {
            try
            {
                dtMud.Clear();

                StringBuilder strSQL = new StringBuilder();

                strSQL.Length = 0;
                strSQL.Append("Time & Date:::O, Fluid Type,Fluid Desc, Mud Name, Mud Company, Mud Desc, Dens Mud In, Mud Visc In, Mud PV, Mud YP, Mud Gel 10 Sec,");
                strSQL.Append("Mud Gel 10 Min, Mud Gel 30 Sec, Mud Gel 30 Min, Mud Filtrate, Mud pH, Mud Sand %, Mud Solids %, Mud Oil %,");
                strSQL.Append("Mud Water %, Mud Chlorides, Temp Mud Out, Flowline/Pit:::O, Dens Mud Out,Mud Visc Out, Mud OWR Desc");

                string varList = strSQL.ToString();
                DatasetData ds = new DatasetData(m_AdiDB, Well, 0, "Mud", "", varList);

                string szErrors = "";
                ArrayList arData = null;

				for (int i = 0; i < 2; i++)
				{
					if (ds.Read(ref arData, ref szErrors) == true)
					{
						for (int n = 0; n < arData.Count; n++)
						{
							object[] objData = (object[])arData[n];

							try
							{
								DateTime date = (DateTime)objData[ds["Time & Date"]];

								double els = ElsTime.dateTimeToEls(date);
								//   double Depth = COMSupport.CheckForNull(flds["Depth"].Base, 0.0);

								string MudCompany = COMSupport.CheckForNull(objData[ds["Mud Company"]], "");
								string MudName = COMSupport.CheckForNull(objData[ds["Mud Name"]], "");
								string MudDesc = COMSupport.CheckForNull(objData[ds["Mud Desc"]], "");
								string FluidType = COMSupport.CheckForNull(objData[ds["Fluid Type"]], "");
								string FluidDesc = COMSupport.CheckForNull(objData[ds["Fluid Desc"]], "");

								//string Type = COMSupport.CheckForNull(flds["Fluid Type"].Base, "");
								double MudWtIn = COMSupport.CheckForNull(objData[ds["Dens Mud In"]], ADI_NULL);
								double MudWtOut = COMSupport.CheckForNull(objData[ds["Dens Mud Out"]], ADI_NULL);
								double PlasticViscosity = COMSupport.CheckForNull(objData[ds["Mud PV"]], ADI_NULL);
								double YieldPoint = COMSupport.CheckForNull(objData[ds["Mud YP"]], ADI_NULL);
								double FunnelViscosityIn = COMSupport.CheckForNull(objData[ds["Mud Visc In"]], ADI_NULL);
								double FunnelViscosityOut = COMSupport.CheckForNull(objData[ds["Mud Visc Out"]], ADI_NULL);
								double FluidLoss = COMSupport.CheckForNull(objData[ds["Mud Filtrate"]], ADI_NULL);
								double Gel10sec = COMSupport.CheckForNull(objData[ds["Mud Gel 10 Sec"]], ADI_NULL);
								double Gel10min = COMSupport.CheckForNull(objData[ds["Mud Gel 10 Min"]], ADI_NULL);
								double Gel30sec = COMSupport.CheckForNull(objData[ds["Mud Gel 30 Sec"]], ADI_NULL);
								double Gel30min = COMSupport.CheckForNull(objData[ds["Mud Gel 30 Min"]], ADI_NULL);
								double pH = COMSupport.CheckForNull(objData[ds["Mud pH"]], ADI_NULL);
								double Solids = COMSupport.CheckForNull(objData[ds["Mud Solids %"]], ADI_NULL);
								double Sand = COMSupport.CheckForNull(objData[ds["Mud Sand %"]], ADI_NULL);
								double Oil = COMSupport.CheckForNull(objData[ds["Mud Oil %"]], ADI_NULL);
								double Water = COMSupport.CheckForNull(objData[ds["Mud Water %"]], ADI_NULL);

								//double FlowIndex = COMSupport.CheckForNull(flds["Mud Flow Ind"].Base, ADI_NULL);
								//double Consistency = COMSupport.CheckForNull(flds["Mud Consistency"].Base, ADI_NULL);
								double Chlorides = COMSupport.CheckForNull(objData[ds["Mud Chlorides"]], ADI_NULL);
								//string Additives = COMSupport.CheckForNull(flds["Additives"], "");
								string Flowline = COMSupport.CheckForNull(objData[ds["Flowline/Pit"]], "");
								double TempMudOut = COMSupport.CheckForNull(objData[ds["Temp Mud Out"]], ADI_NULL);
								string MudOWRDesc = COMSupport.CheckForNull(objData[ds["Mud OWR Desc"]], "");


								DataRow row = dtMud.NewRow();

								row["TimeDate"] = date;
								row["Els"] = els;
								//       row["Depth"] = Depth;
								row["MudCompany"] = MudCompany;
								row["MudName"] = MudName;
								row["MudDesc"] = MudDesc;
								row["FluidType"] = FluidType;
								row["FluidDesc"] = FluidDesc;

								row["MudWtIn"] = MudWtIn;
								row["MudWtOut"] = MudWtOut;
								row["PV"] = PlasticViscosity;
								row["YP"] = YieldPoint;
								row["FVIn"] = FunnelViscosityIn;
								row["FVOut"] = FunnelViscosityOut;
								row["FluidLoss"] = FluidLoss;
								row["Gel10sec"] = Gel10sec;
								row["Gel10min"] = Gel10min;
								row["Gel30sec"] = Gel30sec;
								row["Gel30min"] = Gel30min;
								row["pH"] = pH;
								row["Solids"] = Solids;
								row["Sand"] = Sand;
								row["Oil"] = Oil;
								row["Flowline"] = Flowline;
								row["Water"] = Water;

								//row["FlowIndex"] = FlowIndex;
								//row["Consistency"] = Consistency;
								row["Chloride"] = Chlorides;
								row["MudOWRDesc"] = MudOWRDesc;

								dtMud.Rows.Add(row);



							}
							catch (Exception ex)
							{
								throw ex;

							}
						}

						dtMud.AcceptChanges();

						if (arData != null)
							arData.Clear();


						break;
					}
					else
					{
						if (i == 0)
							continue;
						else
						{
							if (szErrors.Trim() == "")
								szErrors = "Read Failed";
						
							throw new Exception(szErrors);
						}
					}
				}
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Mud - Loading", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
                
           
        }

        public double GetLastMudWieght(string sWell, double startEls, double endEls)
        {
            double MudWtIn = ADI_NULL;

            try
            {
                
                string szRowFilter = string.Format("Els >= {0:F5} AND Els <= {1:F5}", startEls, endEls);

                DataView dvMud = new DataView(dtMud, szRowFilter, "Els ASC", DataViewRowState.CurrentRows);

                if (dvMud.Count > 0)
                {
                    int nRow = dvMud.Count - 1;
                    

                    DataRowView dvRow = dvMud[nRow];
                    DataRow dr = dvRow.Row;

                    MudWtIn = COMSupport.CheckForNull(dr["MudWtIn"], ADI_NULL);
                    

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                MessageBox.Show(ex.Message, "Mud Data", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            return MudWtIn;
        }


        public void WriteLastMudDataToBagData(string sWell, double startEls, double endEls, ref BagData bgDaily)
        {
            string szRowFilter = string.Format("Els >= {0:F5} AND Els <= {1:F5}", startEls, endEls);
            WriteLastMudDataToBagData(szRowFilter, ref bgDaily);
        }

        
        public void WriteLastMudDataToBagData(string szRowFilter, ref BagData bgDaily)
        {

            try
            {


                DataView dvMud = new DataView(dtMud, szRowFilter, "Els ASC", DataViewRowState.CurrentRows);

                if (dvMud.Count > 0)
                {
                    DataRow dr =null;

                    double MudWtMin = double.MaxValue;
                    double MudWtMax = double.MinValue;
                    double MudWtSum = 0.0;
                    int count = 0;
                    foreach (DataRowView dvRow1 in dvMud)
                    {
                        dr = dvRow1.Row;
                        double MudWt = COMSupport.CheckForNull(dr["MudWtIn"], ADI_NULL);
                        if (IsValid(MudWt))
                        {
                            MudWtMin = MudWt;
                            MudWtMax = MudWt;
                            break;
                        }

                    }
                
     
                    foreach (DataRowView dvRow1 in dvMud)
                    {
                        dr = dvRow1.Row;
                        double MudWt = COMSupport.CheckForNull(dr["MudWtIn"], ADI_NULL);
                        if (IsValid(MudWt)) 
                        {                            
                            
                            if (MudWt < MudWtMin)
                                MudWtMin = MudWt;
                            else if (MudWt > MudWtMax)
                                MudWtMax = MudWt;

                            MudWtSum += MudWt;
                            count++;
                        }

                    }

                    if (IsValid(MudWtMin))
                        bgDaily["Dens Mud Min"].Base = MudWtMin;

                    if (IsValid(MudWtMax))
                        bgDaily["Dens Mud Max"].Base = MudWtMax;



                    int nRow = dvMud.Count - 1;
                    DataRowView dvRow = dvMud[nRow];
                    dr = dvRow.Row;



                    DateTime Time = COMSupport.CheckForNull(dr["TimeDate"], new DateTime(1900, 1, 1));
                    // double Depth = COMSupport.CheckForNull(dr["Depth"], 0.0);

                    string MudCompany = COMSupport.CheckForNull(dr["MudCompany"], "");
                    string MudName = COMSupport.CheckForNull(dr["MudName"], "");
                    string MudDesc = COMSupport.CheckForNull(dr["MudDesc"], "");
                    string FluidType = COMSupport.CheckForNull(dr["FluidType"], "");
                    string FluidDesc = COMSupport.CheckForNull(dr["FluidDesc"], "");

                    double MudWtIn = COMSupport.CheckForNull(dr["MudWtIn"], ADI_NULL);
                    double MudWtOut = COMSupport.CheckForNull(dr["MudWtOut"], ADI_NULL);


                    double PlasticViscosity = COMSupport.CheckForNull(dr["PV"], ADI_NULL);
                    double YieldPoint = COMSupport.CheckForNull(dr["YP"], ADI_NULL);
                    double FunnelViscosityIn = COMSupport.CheckForNull(dr["FVIn"], ADI_NULL);
                    double FunnelViscosityOut = COMSupport.CheckForNull(dr["FVOut"], ADI_NULL);


                    double FluidLoss = COMSupport.CheckForNull(dr["FluidLoss"], ADI_NULL);
                    double Gel10sec = COMSupport.CheckForNull(dr["Gel10sec"], ADI_NULL);
                    double Gel10min = COMSupport.CheckForNull(dr["Gel10min"], ADI_NULL);
                    double Gel30sec = COMSupport.CheckForNull(dr["Gel30sec"], ADI_NULL);
                    double Gel30min = COMSupport.CheckForNull(dr["Gel30min"], ADI_NULL);
                    double pH = COMSupport.CheckForNull(dr["pH"], ADI_NULL);
                    double Solids = COMSupport.CheckForNull(dr["Solids"], ADI_NULL);
                    double Sand = COMSupport.CheckForNull(dr["Sand"], ADI_NULL);
                    double Oil = COMSupport.CheckForNull(dr["Oil"], ADI_NULL);
                    double FlowIndex = COMSupport.CheckForNull(dr["FlowIndex"], ADI_NULL);
                    //double Consistency = COMSupport.CheckForNull(dr["Consistency"], ADI_NULL);
                    double Chlorides = COMSupport.CheckForNull(dr["Chloride"], ADI_NULL);
                    string Flowline = COMSupport.CheckForNull(dr["Flowline"], "");
                    double Water = COMSupport.CheckForNull(dr["Water"], ADI_NULL);
                    string MudOWRDesc = COMSupport.CheckForNull(dr["MudOWRDesc"], "");


                    bgDaily["Mud Name"].Base = MudName;
                    bgDaily["Mud Company"].Base = MudCompany;
                    bgDaily["Mud Desc"].Base = MudDesc;

                    bgDaily["Fluid Type"].Base = FluidType;
                    bgDaily["Fluid Desc"].Base = FluidDesc;


                    if (count > 0)
                    {
                        if (IsValid(MudWtSum))
                            bgDaily["Dens Mud In"].Base = MudWtSum / count;
                    }

                    if (IsValid(FunnelViscosityIn))
                    {
                        bgDaily["Mud Viscosity"].Base = FunnelViscosityIn; // DataCenter variable
                        bgDaily["Mud Visc In"].Base = FunnelViscosityIn;
                    }

                    if (IsValid(PlasticViscosity))
                        bgDaily["Mud PV"].Base = PlasticViscosity;

                    if (IsValid(YieldPoint))
                    {
                        bgDaily["Yield Point"].Base = YieldPoint;
                        bgDaily["Mud YP"].Base = YieldPoint;
                    }

                    if (IsValid(Gel10sec))
                        bgDaily["Mud Gel 10 Sec"].Base = Gel10sec;

                    if (IsValid(Gel10min))
                        bgDaily["Mud Gel 10 Min"].Base = Gel10min;

                    if (IsValid(Gel30sec))
                        bgDaily["Mud Gel 30 Sec"].Base = Gel30sec;

                    if (IsValid(Gel30min))
                        bgDaily["Mud Gel 30 Min"].Base = Gel30min;

                    if (IsValid(FluidLoss))
                    {
                        bgDaily["Fluid Loss"].Base = FluidLoss; // DataCenter variable
                        bgDaily["Mud Filtrate"].Base = FluidLoss;
                    }

                    if (IsValid(pH))
                        bgDaily["Mud pH"].Base = pH;

                    if (IsValid(Solids))
                    {
                        bgDaily["Mud Solids %"].Base = Solids;
                        bgDaily["Run Mud Solids%"].Base = Solids.ToString("F2");

                    }

                    if (IsValid(Sand))
                    {
                        bgDaily["Mud Sand %"].Base = Sand;
                        bgDaily["Run Mud Sand %"].Base = Sand.ToString("F2");
                    }

                    if (IsValid(Oil))
                    {
                        bgDaily["Mud Oil %"].Base = Oil;
                        bgDaily["Run Mud Oil %"].Base = Oil.ToString("F2");
                    }

                    if (IsValid(Chlorides))
                        bgDaily["Mud Chlorides"].Base = Chlorides;

                    if (IsValid(Water))
                        bgDaily["Mud Water %"].Base = Water;


                    bgDaily["Run Mud OWR"].Base = MudOWRDesc;




                    bgDaily["Flowline/Pit"].Option = null;
                    bgDaily["Dens Mud Out"].Base = null;
                    bgDaily["Mud Visc Out"].Base = null;

                    if (Flowline.Trim() == "Flowline")
                    {
                        bgDaily["Flowline/Pit"].Option = "Flowline";

                        if (IsValid(MudWtOut))
                            bgDaily["Dens Mud Out"].Base = MudWtOut;

                        if (IsValid(FunnelViscosityOut))
                            bgDaily["Mud Visc Out"].Base = FunnelViscosityOut;
                    }

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                MessageBox.Show(ex.Message, "Mud - Writing", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

    }



    public class PWDDLDiagVPA_Reader : BaseFunctions, IDisposable
    {

        private AdiDB m_AdiDB = null;
        private DataTable dtPWD;
        private DataColumn dcDateTime;
        private DataColumn dcEls;
        private DataColumn dcMeanCounts;
        private DataColumn dcThreshCounts;

        
        public PWDDLDiagVPA_Reader(AdiDB adiDB)
        {
            m_AdiDB = adiDB;
            dtPWD = new System.Data.DataTable();
            dcDateTime = new System.Data.DataColumn();
            dcEls = new System.Data.DataColumn();
            dcMeanCounts = new System.Data.DataColumn();
            dcThreshCounts = new System.Data.DataColumn();



            this.dtPWD.Columns.AddRange(new System.Data.DataColumn[] {
            dcDateTime,
            dcEls,
            dcMeanCounts,
            dcThreshCounts});

            this.dtPWD.TableName = "tblPWD";


            this.dcDateTime.AllowDBNull = false;
            this.dcDateTime.ColumnName = "TimeDate";
            this.dcDateTime.DataType = typeof(System.DateTime);
            // 
            // dcMeanCounts
            // 
            this.dcMeanCounts.ColumnName = "MeanCounts";
            this.dcMeanCounts.DataType = typeof(int);
            // 
            // dcThreshCounts
            // 
            this.dcThreshCounts.ColumnName = "ThreshCounts";
            this.dcThreshCounts.DataType = typeof(int);

            this.dcEls.AllowDBNull = false;
            this.dcEls.ColumnName = "Els";
            this.dcEls.DataType = typeof(double);

        }


        ~PWDDLDiagVPA_Reader()
        {
            Dispose();
        }

        public void Dispose()
        {
            dtPWD.Clear();
        }


        public void LoadCounts(string sWell, string sRun, string Descripiton)
        {
            dtPWD.Clear();

            try
            {

                string varList = "Time & Date:::O, Mean Counts, Thresh Counts";
                DatasetData ds = new DatasetData(m_AdiDB, sWell, m_AdiDB.ConvertToRunNumber(sRun), "PWD DL Diag VPA", Descripiton, varList);

                // objData[ds
                string szErrors = "";
                ArrayList arData = null;
                if (ds.Read(ref arData, ref szErrors) == true)
                {
                    for (int n = 0; n < arData.Count; n++)
                    {
                        object[] objData = (object[])arData[n];

                        DateTime date = (DateTime)objData[ds["Time & Date"]];

                        double els = ElsTime.dateTimeToEls(date);

                        int nMeanCounts = COMSupport.CheckForNull(objData[ds["Mean Counts"]], -1);
                        int nThreshCounts = COMSupport.CheckForNull(objData[ds["Thresh Counts"]], -1);


                        DataRow row = dtPWD.NewRow();

                        row["TimeDate"] = date;
                        row["Els"] = els;
                        row["MeanCounts"] = nMeanCounts;
                        row["ThreshCounts"] = nThreshCounts;

                        dtPWD.Rows.Add(row);

                    }

                    dtPWD.AcceptChanges();

                    if (arData != null)
                        arData.Clear(); 
                }
                else
                {
                    throw new Exception(szErrors);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Record = 'PWD DL Diag VPA' - Loading", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        public void GetPWDData(double startEls, double endEls, ref int avgPWD,
                                                               ref int avgDWN,
                                                               ref int startValuePWD,
                                                               ref int startValueDWN,
                                                               ref int endValuePWD,
                                                               ref int endValueDWN)
        {

            try
            {
                string szRowFilter = string.Format("Els >= {0:F5} AND Els <= {1:F5}", startEls, endEls);

                int nMeanCounts = 0;
                int nThreshCounts = 0;
                
                DataView dvPWD = new DataView(dtPWD, szRowFilter, "Els ASC", DataViewRowState.CurrentRows);

                if (dvPWD.Count == 0) return;

                GetCounts(ref dvPWD, ref nMeanCounts, ref nThreshCounts);
                startValuePWD = nMeanCounts;
                startValueDWN = nThreshCounts;

                dvPWD = null;

                dvPWD = new DataView(dtPWD, szRowFilter, "Els DESC", DataViewRowState.CurrentRows);

                GetCounts(ref dvPWD, ref nMeanCounts, ref nThreshCounts);

                endValuePWD = nMeanCounts;
                endValueDWN = nThreshCounts;


                dvPWD = new DataView(dtPWD, szRowFilter, "Els ASC", DataViewRowState.CurrentRows);
                int c1 = 0;
                int c2 = 0;
                long sumMean = 0;
                long sumThres = 0;
                foreach (DataRowView dvRow in dvPWD)
                {
                    DataRow dr = dvRow.Row;

                    nMeanCounts = (int)COMSupport.CheckForNull(dr["MeanCounts"], -1);
                    if (nMeanCounts > -1)
                    {
                        sumMean += nMeanCounts;
                        c1++;
                    }
                    nThreshCounts = (int)COMSupport.CheckForNull(dr["ThreshCounts"], -1);
                    if (nThreshCounts > -1)
                    {
                        sumThres += nThreshCounts;
                        c2++;
                    }

                }

                if (c1 > 0)
                {
                    avgPWD = (int)Math.Round((double)sumMean / c1, 0);
                }

                if (c2 > 0)
                {
                    avgDWN = (int)Math.Round((double)sumThres / c2, 0);
                }
                               
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                MessageBox.Show(ex.Message, "Mud - Writing", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }


        }


        public void GetCounts(ref DataView dvPWD, ref int nMeanCounts, ref int nThreshCounts)
        {

            nMeanCounts = -1;
            nThreshCounts = -1;
            int nMeanCountsTmp = -1;
            int nThreshCountsTmp = -1;

            bool bfoundMeanCount = false;
            bool bfoundThreshCount = false;

            if (dvPWD.Count > 0)
            {

                foreach (DataRowView dvRow1 in dvPWD)
                {
                    DataRow dr1 = dvRow1.Row;

                    object oMean = getCell(dr1["MeanCounts"]);

                    if (oMean != null && bfoundMeanCount == false)
                    {
                        nMeanCountsTmp = (int)COMSupport.CheckForNull(dr1["MeanCounts"], -1);
                        if (nMeanCountsTmp > -1)
                        {
                            nMeanCounts = nMeanCountsTmp;
                            bfoundMeanCount = true;
                        }
                    }

                    object oThresh = getCell(dr1["ThreshCounts"]);
                    if (oThresh != null && bfoundThreshCount == false)
                    {

                        nThreshCountsTmp = (int)COMSupport.CheckForNull(dr1["ThreshCounts"], -1);
                        if (nThreshCountsTmp > -1)
                        {
                            nThreshCounts = nThreshCountsTmp;
                            bfoundThreshCount = true;
                        }
                    }


                    if (bfoundMeanCount && bfoundThreshCount)
                        break;
                }
            }
        }
    }
    public class PWDDLDiagCW_Reader : BaseFunctions, IDisposable 
    {

        private AdiDB m_AdiDB = null;
        private DataTable dtPWD;
        private DataColumn dcDateTime;
        private DataColumn dcEls;
        private DataColumn dcSDCounts;


        public PWDDLDiagCW_Reader(AdiDB adiDB)
        {
            m_AdiDB = adiDB;
            dtPWD = new System.Data.DataTable();
            dcDateTime = new System.Data.DataColumn();
            dcEls = new System.Data.DataColumn();
            dcSDCounts = new System.Data.DataColumn();
            



            this.dtPWD.Columns.AddRange(new System.Data.DataColumn[] {
            dcDateTime,
            dcEls,
            dcSDCounts});

            this.dtPWD.TableName = "tblPWD";


            this.dcDateTime.AllowDBNull = false;
            this.dcDateTime.ColumnName = "TimeDate";
            this.dcDateTime.DataType = typeof(System.DateTime);
            // 
            // dcMeanCounts
            // 
            this.dcSDCounts.ColumnName = "SDCounts";
            this.dcSDCounts.DataType = typeof(double);
            
            this.dcEls.AllowDBNull = false;
            this.dcEls.ColumnName = "Els";
            this.dcEls.DataType = typeof(double);
            
        }


        ~PWDDLDiagCW_Reader()
        {
            Dispose();
        }

        public void Dispose()
        {
            dtPWD.Clear();
        }


        public void LoadCounts(string sWell,string sRun,string Descripiton)
        {
            dtPWD.Clear();
            
            try
            {
                string varList = "Time & Date:::O, SD Counts";
                
                DatasetData ds = new DatasetData(m_AdiDB, sWell, m_AdiDB.ConvertToRunNumber(sRun), "PWD DL Diag CW", Descripiton, varList);

              // objData[ds
                string szErrors = "";
                ArrayList arData = null;
                if (ds.Read(ref arData, ref szErrors) == true)
                {
                    for (int n = 0; n < arData.Count; n++)
                    {
                        object[] objData = (object[])arData[n];

                        DateTime date = (DateTime)objData[ds["Time & Date"]];

                        double els = ElsTime.dateTimeToEls(date);

                        object objVal = getCell(objData[ds["SD Counts"]]);

                        DataRow row = dtPWD.NewRow();

                        row["TimeDate"] = date;
                        row["Els"] = els;

                        if (objVal == null)
                            row["SDCounts"] = DBNull.Value;
                        else
                        {
                            double nSDCounts = COMSupport.CheckForNull(objData[ds["SD Counts"]], ADI_NULL);
                            row["SDCounts"] = nSDCounts;
                        }

                        dtPWD.Rows.Add(row);

                        
                    }

                    dtPWD.AcceptChanges();

                    if (arData != null)
                        arData.Clear();
                }
                else
                {
                    throw new Exception(szErrors);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Record = 'PWD DL Diag CW' - Loading", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
         
        }

        //public void LoadCounts2(string sWell,string sRun,string Descripiton)
        //{
        //    dtPWD.Clear();

        //    IDataset dsPWD = new CoAdi.DatasetClass();

        //    try
        //    {

        //        StringBuilder strSQL = new StringBuilder();
        //        strSQL.Append("SELECT Time & Date, SD Counts FROM ");
        //        strSQL.Append(sWell);
        //        strSQL.Append("|");
        //        strSQL.Append(sRun);
        //        strSQL.Append("|PWD DL Diag CW|");
        //        if (Descripiton != "")
        //            strSQL.Append(Descripiton);

                
        //        dsPWD.Open(strSQL.ToString(), m_cn);
               
        //        Fields flds = dsPWD.Fields;
        //        if (dsPWD.Count > 0)
        //        {
        //            while (!dsPWD.EOR)
        //            {
        //                DateTime date = (DateTime)flds["Time & Date"].Option;

        //                double els = ElsTime.dateTimeToEls(date);
                                               
        //                object objVal = getCell(flds["SD Counts"].Base);
                        
        //                DataRow row = dtPWD.NewRow();

        //                row["TimeDate"] = date;
        //                row["Els"] = els;

        //                if (objVal == null)
        //                    row["SDCounts"] = DBNull.Value;
        //                else
        //                {
        //                    double nSDCounts = COMSupport.CheckForNull(flds["SD Counts"].Base, ADI_NULL);
        //                    row["SDCounts"] = nSDCounts;
        //                }
                      
        //                dtPWD.Rows.Add(row);

        //                dsPWD.MoveNext();
        //            }
        //            dtPWD.AcceptChanges();


        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "Mud - Loading", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        //    }
        //    finally
        //    {

        //        dsPWD.Close();
        //    }
        //}


        public void GetPWDData(double startEls, double endEls, ref double avgSD,
                                                               ref double startValueSD,
                                                               ref double endValueSD)
                                                                  
        {

            try
            {
                string szRowFilter = string.Format("Els >= {0:F5} AND Els <= {1:F5}", startEls, endEls);

                DataView dvPWD = new DataView(dtPWD, szRowFilter, "Els ASC", DataViewRowState.CurrentRows);

                double nSDCounts = ADI_NULL;

                if (dvPWD.Count == 0) return;


                GetCounts(ref dvPWD, ref nSDCounts);
                startValueSD = nSDCounts;
                
                dvPWD = null;

                dvPWD = new DataView(dtPWD, szRowFilter, "Els DESC", DataViewRowState.CurrentRows);

                GetCounts(ref dvPWD, ref nSDCounts);

                endValueSD = nSDCounts;
                
                dvPWD = new DataView(dtPWD, szRowFilter, "Els ASC", DataViewRowState.CurrentRows);
                
                int c1 = 0;
                
                double sumMean = 0;
                foreach (DataRowView dvRow1 in dvPWD)
                {
                    DataRow dr1 = dvRow1.Row;

                    object oMean = getCell(dr1["SDCounts"]);
                    if (oMean != null)
                    {
                        nSDCounts = COMSupport.CheckForNull(dr1["SDCounts"], ADI_NULL);
                        if (nSDCounts > 0)
                        {
                            sumMean += nSDCounts;
                            c1++;
                        }
                    }
                   

                }
                
                if (c1 > 0)
                {
                    avgSD = Math.Round((double)sumMean / c1,0);
                }

                
                
                
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                MessageBox.Show(ex.Message, "Mud - Writing", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }


        }
       
        public void GetCounts(ref DataView dvPWD, ref double nSDCounts)
        {

            nSDCounts = ADI_NULL;

            bool bfoundSDCount = false;

            if (dvPWD.Count > 0)
            {

                foreach (DataRowView dvRow1 in dvPWD)
                {
                    DataRow dr1 = dvRow1.Row;

                    object oMean = getCell(dr1["SDCounts"]);
                    if (oMean != null && bfoundSDCount == false)
                    {
                        nSDCounts = (double)COMSupport.CheckForNull(dr1["SDCounts"], ADI_NULL);
                        bfoundSDCount = true;
                    }
                    
                    if (bfoundSDCount)
                        break;
                }
            }
        }
    
    }


    public class PWDPressure_Reader : BaseFunctions, IDisposable 
    {
        private AdiDB m_AdiDB = null;
        private DataTable dtPWD;
        private DataColumn dcDateTime;
        private DataColumn dcEls;
        private DataColumn dcDiffPress;
        public const string DateTimeFormat = "MM/dd/yyyy HH:mm:ss";
        
        
        public PWDPressure_Reader(AdiDB adiDB)
        {
            m_AdiDB = adiDB;
            dtPWD = new System.Data.DataTable();
            dcDateTime = new System.Data.DataColumn();
            dcEls = new System.Data.DataColumn();
            dcDiffPress = new System.Data.DataColumn();




            this.dtPWD.Columns.AddRange(new System.Data.DataColumn[] {
            dcDateTime,
            dcEls,
            dcDiffPress});

            this.dtPWD.TableName = "tblPWD";


            this.dcDateTime.AllowDBNull = false;
            this.dcDateTime.ColumnName = "TimeDate";
            this.dcDateTime.DataType = typeof(System.DateTime);
            // 
            // dcMeanCounts
            // 
            this.dcDiffPress.ColumnName = "DiffPress";
            this.dcDiffPress.DataType = typeof(double);

            this.dcEls.AllowDBNull = false;
            this.dcEls.ColumnName = "Els";
            this.dcEls.DataType = typeof(double);

        }


        ~PWDPressure_Reader()
        {
            Dispose();
        }

        public void Dispose()
        {
            dtPWD.Clear();
        }


        public void LoadCounts(string sWell, string sRun, string Descripiton)
        {
            dtPWD.Clear();
                      
            try
            {
                string varList = "Time & Date:::O, Diff Press";
                
                DatasetData ds = new DatasetData(m_AdiDB, sWell, m_AdiDB.ConvertToRunNumber(sRun), "PWD Diff Press", Descripiton, varList);

                string szErrors = "";
                ArrayList arData = null;
                if (ds.Read(ref arData, ref szErrors) == true)
                {
                    for (int n = 0; n < arData.Count; n++)
                    {
                        object[] objData = (object[])arData[n];

                        DateTime date = (DateTime)objData[ds["Time & Date"]];

                        double els = ElsTime.dateTimeToEls(date);

                        double dDiffPress = COMSupport.CheckForNull(objData[ds["Diff Press"]], ADI_NULL);
                        
                        DataRow row = dtPWD.NewRow();

                        row["TimeDate"] = date;
                        row["Els"] = els;
                        row["DiffPress"] = dDiffPress;

                        dtPWD.Rows.Add(row);

                    }
                    dtPWD.AcceptChanges();

                    if (arData != null)
                        arData.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Record = 'PWD Diff Press' - Loading", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }


//        public void LoadCounts2(string sWell, string sRun, string Descripiton)
//        {
//            dtPWD.Clear();

//            IDataset dsPWD = new CoAdi.DatasetClass();

//            try
//            {

//                StringBuilder strSQL = new StringBuilder();
//                strSQL.Append("SELECT Time & Date, Diff Press FROM ");
//                strSQL.Append(sWell);
//                strSQL.Append("|");
//                strSQL.Append(sRun);
//                strSQL.Append("|PWD Diff Press|");
//                if (Descripiton != "")
//                    strSQL.Append(Descripiton);


//                dsPWD.Open(strSQL.ToString(), m_cn);

//                Fields flds = dsPWD.Fields;
//                if (dsPWD.Count > 0)
//                {
//                    while (!dsPWD.EOR)
//                    {
//                        DateTime date = (DateTime)flds["Time & Date"].Option;

//                        double els = ElsTime.dateTimeToEls(date);

//                        double dDiffPress = COMSupport.CheckForNull(flds["Diff Press"].Base, ADI_NULL);
                        

//                        DataRow row = dtPWD.NewRow();

//                        row["TimeDate"] = date;
//                        row["Els"] = els;
//                        row["DiffPress"] = dDiffPress;

//                        dtPWD.Rows.Add(row);

//                        dsPWD.MoveNext();
////                        Console.WriteLine(string.Format("{0} {1:F2}",date.ToString(DateTimeFormat),nDiffPress));
//                    }
//                    dtPWD.AcceptChanges();


//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show(ex.Message, "Mud - Loading", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//            }
//            finally
//            {

//                dsPWD.Close();
//            }
//        }


        public void GetPWDData(double startEls, double endEls, ref double avgDiff,
                                                               ref double startValueDiff,
                                                               ref double endValueDiff)

                                                               
        {

            try
            {

                avgDiff = ADI_NULL;
                startValueDiff = ADI_NULL;
                endValueDiff = ADI_NULL;

                string szRowFilter = string.Format("Els >= {0:F5} AND Els <= {1:F5}", startEls, endEls);

                DataView dvPWD = new DataView(dtPWD, szRowFilter, "Els ASC", DataViewRowState.CurrentRows);

                if (dvPWD.Count == 0) return;
                                
                double dDiffPress = ADI_NULL;

                if (dvPWD.Count == 0) return;
                
                GetCounts(ref dvPWD, ref dDiffPress);
                startValueDiff = dDiffPress;

                dvPWD = null;

                dvPWD = new DataView(dtPWD, szRowFilter, "Els DESC", DataViewRowState.CurrentRows);

                GetCounts(ref dvPWD, ref dDiffPress);

                endValueDiff = dDiffPress;

                dvPWD = new DataView(dtPWD, szRowFilter, "Els ASC", DataViewRowState.CurrentRows);
                    
                
                int c1 = 0;
                
                double sumMean = 0;
                foreach (DataRowView dvRow1 in dvPWD)
                {
                    DataRow dr1 = dvRow1.Row;

                    dDiffPress = COMSupport.CheckForNull(dr1["DiffPress"], ADI_NULL);
                    if (IsValid(dDiffPress))
                    {
                        sumMean += dDiffPress;
                        c1++;
                    }
                }

                if (c1 > 0)
                {
                    avgDiff = Math.Round((double)sumMean / c1, 0);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                MessageBox.Show(ex.Message, "Mud - Writing", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }


        }

        public void GetCounts(ref DataView dvPWD, ref double dDiffPress)
        {

            dDiffPress = ADI_NULL;
            double dDiffPressTmp = ADI_NULL;

            bool bfoundDiffPress = false;

            if (dvPWD.Count > 0)
            {

                foreach (DataRowView dvRow1 in dvPWD)
                {
                    DataRow dr1 = dvRow1.Row;

                    object oMean = getCell(dr1["DiffPress"]);
                    if (oMean != null && bfoundDiffPress == false)
                    {
                        dDiffPressTmp = (double)COMSupport.CheckForNull(dr1["DiffPress"], ADI_NULL);
                     //   DateTime date = (DateTime)dr1["TimeDate"];
                    //    Console.WriteLine(string.Format("{0} {1:F2}", date.ToString(DateTimeFormat), dDiffPress));
                        if (IsValid(dDiffPressTmp))
                        {
                            dDiffPress = dDiffPressTmp;
                            bfoundDiffPress = true;
                        }
                    }

                    if (bfoundDiffPress)
                        break;
                }
            }
        }

    }


    public class FormationTopsReader : BaseFunctions, IDisposable
    {

        private AdiDB m_AdiDB = null;
        private DataTable dtTops;
        private DataColumn dcDepth;
        private DataColumn dcFormation;
        private DataColumn dcTVD;
        private DataColumn dcLithName;
        private DataColumn dcFormationDesc;
        private DataColumn dcPeriod;
        private DataColumn dcEpoch;
        private DataColumn dcRun;

        //private UnitType m_utPressure;
        public const string DateTimeFormat = "MM/dd/yyyy HH:mm:ss";


        public FormationTopsReader(AdiDB adiDB)
        {
            m_AdiDB = adiDB;
            dtTops = new System.Data.DataTable();
            dcDepth = new System.Data.DataColumn();
            dcTVD = new System.Data.DataColumn();
            dcFormation = new System.Data.DataColumn();
            dcLithName = new System.Data.DataColumn();
            dcFormationDesc = new System.Data.DataColumn();
            dcPeriod = new System.Data.DataColumn();
            dcEpoch = new System.Data.DataColumn();
            dcRun = new System.Data.DataColumn();


            this.dtTops.Columns.AddRange(new System.Data.DataColumn[] {
            dcRun,
            dcDepth,
            dcTVD,
            dcFormation,
            dcLithName,
            dcFormationDesc,
            dcPeriod,
            dcEpoch
            });

            //"LithName"
            //"FormationDesc"
            //"Period"
            //"Epoch"


            this.dtTops.TableName = "tblFormationTops";

            this.dcRun.AllowDBNull = true;
            this.dcRun.ColumnName = "Run";
            this.dcRun.DataType = typeof(int);

            this.dcDepth.AllowDBNull = false;
            this.dcDepth.ColumnName = "Depth";
            this.dcDepth.DataType = typeof(double);

            this.dcFormation.ColumnName = "Formation";
            this.dcFormation.DataType = typeof(string);
            this.dcFormation.AllowDBNull = true;

            this.dcLithName.ColumnName = "LithName";
            this.dcLithName.DataType = typeof(string);
            this.dcLithName.AllowDBNull = true;

            this.dcFormationDesc.ColumnName = "FormationDesc";
            this.dcFormationDesc.DataType = typeof(string);
            this.dcLithName.AllowDBNull = true;

            this.dcPeriod.ColumnName = "Period";
            this.dcPeriod.DataType = typeof(int);
            this.dcLithName.AllowDBNull = true;

            this.dcEpoch.ColumnName = "Epoch";
            this.dcEpoch.DataType = typeof(int);
            this.dcLithName.AllowDBNull = true;

            this.dcTVD.ColumnName = "TVD";
            this.dcTVD.DataType = typeof(double);
            this.dcTVD.AllowDBNull = true;

        }


        ~FormationTopsReader()
        {
            Dispose();
        }

        public void Dispose()
        {
            dtTops.Clear();
        }


        public void GetFormationTop(string sWell, double endDepth, ref BagData bgDaily)
        {
            dtTops.Clear();

            //dtTops.ImportRow(
            try
            {
                if (endDepth < 0.001) return;

                string varList = "Depth, Formation, TVD, Lith Name, Form Tops Desc, Period, Epoch";


                DatasetData ds = new DatasetData(m_AdiDB, sWell, 0, "Formation Tops", "Formation Tops", varList);

                string szErrors = "";
                ArrayList arData = null;

                if (ds.Read(ref arData, ref szErrors) == true)
                {

                    if (arData != null && arData.Count > 0)
                    {
                        for (int n = 0; n < arData.Count; n++)
                        {
                            object[] objData = (object[])arData[n];

                            double dDepthBase = COMSupport.CheckForNull(objData[ds["Depth"]], 0.0);

                            DataRow row = dtTops.NewRow();

                            row["Depth"] = dDepthBase;
                            row["TVD"] = COMSupport.CheckForNull(objData[ds["TVD"]], 0.0); ;
                            row["Formation"] = COMSupport.CheckForNull(objData[ds["Formation"]], "");
                            row["LithName"] = COMSupport.CheckForNull(objData[ds["Lith Name"]], "");
                            row["FormationDesc"] = COMSupport.CheckForNull(objData[ds["Form Tops Desc"]], "");
                            row["Period"] = COMSupport.CheckForNull(objData[ds["Period"]], -1);
                            row["Epoch"] = COMSupport.CheckForNull(objData[ds["Epoch"]], -1);


                            dtTops.Rows.Add(row);
                        }
                    }
                    dtTops.AcceptChanges();


                    string szRowFilter = "Depth >= 0.0 AND " + "Depth <= " + endDepth;

                    DataView dv = new DataView(dtTops, szRowFilter, "Depth ASC", DataViewRowState.CurrentRows);

                    if (dv.Count > 0)
                    {
                        DataRowView dvRow = dv[dv.Count - 1];

                        bgDaily["Formation Depth"].Base = COMSupport.CheckForNull(dvRow["Depth"], 0.0);
                        bgDaily["FTops 1 TVD"].Base = COMSupport.CheckForNull(dvRow["TVD"], 0.0);

                        bgDaily["Formation"].Base = COMSupport.CheckForNull(dvRow["Formation"], "");

                    }

                    if (arData != null)
                        arData.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Record = 'Formation Tops' - Loading", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        //foreach (DataRow datarow in dr)
        //  {
        //      datatable.ImportRow(datarow);
        //  }

        public DataTable CreateClone()
        {
            return dtTops.Clone();
        }
        //public DataTable ReadFormationTops(string sWell)
        //{
        public DataTable ReadFormationTops(string sWell, int nRun)
        {
            DataTable dtRead = new DataTable();

            dtTops.Clear();
            dtRead = dtTops.Clone();


            try
            {
               
                string varList = "Depth, Formation, TVD, Lith Name, Form Tops Desc, Period, Epoch";


                DatasetData ds = new DatasetData(m_AdiDB, sWell, 0, "Formation Tops", "Formation Tops", varList);

                string szErrors = "";
                ArrayList arData = null;

                if (ds.Read(ref arData, ref szErrors) == true)
                {

                    if (arData != null && arData.Count > 0)
                    {
                        for (int n = 0; n < arData.Count; n++)
                        {
                            object[] objData = (object[])arData[n];

                            double dDepthBase = COMSupport.CheckForNull(objData[ds["Depth"]], 0.0);

                            DataRow row = dtTops.NewRow();

                            row["Depth"] = dDepthBase;
                            row["Run"] = nRun;
                            row["TVD"] = COMSupport.CheckForNull(objData[ds["TVD"]], 0.0); ;
                            row["Formation"] = COMSupport.CheckForNull(objData[ds["Formation"]], "");
                            row["LithName"] = COMSupport.CheckForNull(objData[ds["Lith Name"]], "");
                            row["FormationDesc"] = COMSupport.CheckForNull(objData[ds["Form Tops Desc"]], "");
                            row["Period"] = COMSupport.CheckForNull(objData[ds["Period"]], -1);
                            row["Epoch"] = COMSupport.CheckForNull(objData[ds["Epoch"]], -1);


                            dtTops.Rows.Add(row);
                        }
                    }
                    dtTops.AcceptChanges();

                    dtRead = dtTops.Copy();


                    if (arData != null)
                        arData.Clear();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Record = 'Formation Tops' - Loading", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            return dtRead;
        }

        public void WriteFormationTops(string sWell, string Description, ref DataTable dtTopsWrite)
        {

            ArrayList arData = new ArrayList();
            try
            {

                string varList = "Run Number,Depth, Formation, Lith Name, Form Tops Desc, Period, Epoch";
                DatasetData ds = new DatasetData(m_AdiDB, sWell, 0, "FTops Params", Description, varList);

                string szErrors = "";
                DataView dvTops = new DataView(dtTopsWrite, "", "", DataViewRowState.CurrentRows);

                foreach (DataRowView dr in dvTops)
                {
                    object[] objData = new object[7];

//                    Console.WriteLine(getCell(dr["Run"]).ToString() + " " + getCell(dr["Depth"]).ToString());
                    objData[ds["Run Number"]] = getCell(dr["Run"]);
                    objData[ds["Depth"]] = getCell(dr["Depth"]);
                    objData[ds["Formation"]] = getCell(dr["Formation"]);
                    objData[ds["Lith Name"]] = getCell(dr["LithName"]);
                    objData[ds["Form Tops Desc"]] = getCell(dr["FormationDesc"]);
                    objData[ds["Period"]] = getCell(dr["Period"]);
                    objData[ds["Epoch"]] = getCell(dr["Epoch"]);

                    arData.Add(objData);

                }


                //ds.ClearRecordData();

                if (ds.Write(ref arData, ref szErrors, true) == false)
                {
                    MessageBox.Show("Error : " + szErrors, "Record = 'Formation Tops' - Writing", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Record = 'Formation Tops' - Writing", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            finally
            {
                arData.Clear();
            }

        }

    }

    public class SurveyTable : BaseFunctions, IDisposable
    {
        //Inclination,Azimuth:

        private AdiDB m_AdiDB = null;
        private DataTable dtSurveys;
        private DataColumn dcDepth;
        private DataColumn dcInclination;
        private DataColumn dcAzimuth;
        

        //private UnitType m_utPressure;
        public const string DateTimeFormat = "MM/dd/yyyy HH:mm:ss";


        public SurveyTable(AdiDB adiDB)
        {
            m_AdiDB = adiDB;
            dtSurveys = new System.Data.DataTable();
            dcDepth = new System.Data.DataColumn();
            dcInclination = new System.Data.DataColumn();
            dcAzimuth = new System.Data.DataColumn();
            

            this.dtSurveys.Columns.AddRange(new System.Data.DataColumn[] {
            dcDepth,
            dcInclination,
            dcAzimuth
            });

            //"LithName"
            //"FormationDesc"
            //"Period"
            //"Epoch"


            this.dtSurveys.TableName = "tblSurveys";

            this.dcDepth.AllowDBNull = false;
            this.dcDepth.ColumnName = "Depth";
            this.dcDepth.DataType = typeof(double);

            this.dcInclination.AllowDBNull = false;
            this.dcInclination.ColumnName = "Inclination";
            this.dcInclination.DataType = typeof(double);

            this.dcAzimuth.AllowDBNull = false;
            this.dcAzimuth.ColumnName = "Azimuth";
            this.dcAzimuth.DataType = typeof(double);

            
        }

        public DataTable CreateTable(ArrayList arData, SurveyDescReader ds)
        {

            DataTable dtRead = new DataTable();

            dtRead = dtSurveys.Clone();

            
            try
            {
                if (arData != null)
                {
                    for (int n = 0; n < arData.Count; n++)
                    {
                        object[] objData = (object[])arData[n];
                        //if (objData[ds["Depth"]] != null && objData[ds["Inclination"]] != null)
                        //{

                        //    float depth = (float)(m_utDepth.BaseToOption(Convert.ToDouble(objData[ds["Depth"]]), null));
                        //    float Inclination = Convert.ToSingle(objData[ds["Inclination"]]);

                        //}

                        double dDepth = COMSupport.CheckForNull(objData[ds["Depth"]], -1.0);

                        if (dDepth > -1.0)
                        {
                            DataRow row = dtSurveys.NewRow();

                            row["Depth"] = dDepth;
                            row["Inclination"] = COMSupport.CheckForNull(objData[ds["Inclination"]], 0.0); ;
                            row["Azimuth"] = COMSupport.CheckForNull(objData[ds["Azimuth"]], "");

                            dtSurveys.Rows.Add(row);
                        }
                    }
                    dtSurveys.AcceptChanges();

                    dtRead = dtSurveys.Copy();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - SurveyTable.CreateTable()", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            finally
            {
                arData.Clear();
            }

            return dtRead;
        }

        ~SurveyTable()
        {
            Dispose();
        }

        public void Dispose()
        {
            dtSurveys.Clear();
        }
    }


    public class RunInfoReader : BaseFunctions, IDisposable
    {
        private AdiDB m_AdiDB = null;
        private DataTable dtRunInfo;

        public RunInfoReader(AdiDB adiDB)
        {
            m_AdiDB = adiDB;
            this.dtRunInfo = new System.Data.DataTable("tblMud");

            dtRunInfo.Columns.Add("Run", typeof(int));
            dtRunInfo.Columns.Add("StartEls", typeof(double));
            dtRunInfo.Columns.Add("EndEls", typeof(double));
            dtRunInfo.Columns.Add("StartTime", typeof(DateTime));
            dtRunInfo.Columns.Add("EndTime", typeof(DateTime));

            dtRunInfo.Constraints.Add("RunConstraint", dtRunInfo.Columns["Run"], true);
            dtRunInfo.Columns["Run"].AllowDBNull = false;
            dtRunInfo.Columns["StartEls"].AllowDBNull = false;
            dtRunInfo.Columns["EndEls"].AllowDBNull = false;
            dtRunInfo.Columns["StartTime"].AllowDBNull = false;
            dtRunInfo.Columns["EndTime"].AllowDBNull = false;


        }

        public DataTable LoadAllRunInfo(string sWell)
        {
            DataTable dtRead = new DataTable();

            dtRunInfo.Clear();
            dtRead = dtRunInfo.Clone();

            List<string> sRunList = new List<string>();

            BagData bgRunInfo = new BagData(m_AdiDB);

            sRunList = m_AdiDB.QueryRunList(sWell, false);
			if (sRunList != null)
			{
				foreach (string sRun in sRunList)
				{
					try
					{
						int nRun = m_AdiDB.ConvertToRunNumber(sRun);

						if (bgRunInfo.Open(sWell, nRun, "Run Info", ""))
						{
							//double els = ElsTime.dateTimeToEls(date);
							if (bgRunInfo["Start Time"].Base != null && bgRunInfo["Start Time"].Option != null &&
								bgRunInfo["End Time"].Base != null && bgRunInfo["End Time"].Option != null)
							{
								DataRow row = dtRunInfo.NewRow();

								row["Run"] = nRun;

								row["StartEls"] = bgRunInfo["Start Time"].Base;
								row["StartTime"] = bgRunInfo["Start Time"].Option;

								row["EndEls"] = bgRunInfo["End Time"].Base;
								row["EndTime"] = bgRunInfo["End Time"].Option;

								dtRunInfo.Rows.Add(row);
							}

						}
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message + " - RunInfoReader.LoadAllRunInfo()", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

					}
				}

				dtRunInfo.AcceptChanges();

				dtRead = dtRunInfo.Copy();
			}
            
			return dtRead;

        }

        public bool FindRunForDate(DateTime MudDate,ref int nRunFound)//,ref string szError)
        {
            bool bstatus = false;

            //DateTime dtMud = new DateTime(2011, 10, 9, 7, 58, 1);
            double ElsToday = ElsTime.dateTimeToEls(MudDate);

            try
            {


                string szRowFilter = string.Format("{0:F0} >= StartEls AND {1:F0} <= EndEls", ElsToday, ElsToday);
                DataView dvRunInfo = new DataView(dtRunInfo, szRowFilter, "StartEls ASC", DataViewRowState.CurrentRows);

                string szError = "";
                int nRun = -1;
                int count = 0;
                // find run that lies in date range
                foreach (DataRowView dvRow in dvRunInfo)
                {
                    DataRow dr = dvRow.Row;
                    int tempRun = COMSupport.CheckForNull(dr["Run"], 0);
                    if (nRun > 0)
                    {
                        if (nRun != tempRun)
                        {
                            bstatus = false;
                            szError = string.Format("Runs {0:D4} and {1:D4} have overlapping date ranges.\nCannot update Run Info.", nRun, tempRun);
                            MessageBox.Show(szError, "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                            break;
                        }
                    }
                    if (tempRun > 0)
                    {
                        count++;
                        nRun = tempRun;
                    }
                }

                if (dvRunInfo.Count > 0)
                {
                    bstatus = count == dvRunInfo.Count;
                    if (bstatus)
                        nRunFound = nRun;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - RunInfoReader.FindRunForDate()", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

            }

            return bstatus;
        }

        public bool GetTimeRange(int nRun, ref double elsStart, ref double elsEnd)
        {
            bool bstatus = false;


            string szRowFilter = string.Format("Run = '{0}'", nRun);
            DataView dvRunInfo = new DataView(dtRunInfo, szRowFilter, "StartEls ASC", DataViewRowState.CurrentRows);

            if (dvRunInfo.Count == 1)
            {
                DataRow dr = dvRunInfo[0].Row;

                //row["Run"] = nRun;
                
                elsStart = COMSupport.CheckForNull(dr["StartEls"],0.0);
                elsEnd = COMSupport.CheckForNull(dr["EndEls"], 0.0);
                                
                bstatus = true;
            }

            return bstatus;

        }   
        //Console.WriteLine(nRun.ToString());
            //foreach (object obj in dr.ItemArray)
            //{
            //    Console.Write(obj.ToString() + ", ");
            //}
            //Console.WriteLine("");


        

        public void Dispose()
        {
            dtRunInfo.Clear();
        }
    }


    public class BaseFunctions
    {

        public const double ADI_NULL = -999.25;

        public object getCell(object obj)
        {
            if (obj == DBNull.Value || obj == null)
                return null;
            return obj;
        }

        public bool IsValid(double data)
        {
            return Math.Abs(data - ADI_NULL) > 0.01;
        }

    }



}


