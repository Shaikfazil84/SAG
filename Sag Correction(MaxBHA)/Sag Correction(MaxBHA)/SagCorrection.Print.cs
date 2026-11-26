using System;
using System.Collections.Generic;
using System.Text;
using Halliburton.INSITE.ClassAdi;
using GeometryControl;
using GenericBHAModel;
using System.Collections;
using System.Collections.Specialized;
using Sperry.NetInsiteBase;
using System.Drawing;
using System.IO;
using System.Data;
using C1.Win.C1FlexGrid;
using System.Windows.Forms;
using C1.C1Excel;
using Sperry.Reports;
using System.Drawing.Printing;

namespace Sag_Correction_MaxBHA
{
    partial class SagCorrection
    {
        public string SurveyDescription
        {
            get
            {
                if (this.rbtnAdvance.Checked)
                    return "ASurv_" + m_sDescription;
                else
                    return "BSurv_" + m_sDescription;
            }
        }

        public string PrintDescription(string description)
        {
            return "Prn" + description;
        }

        Dictionary<string, int> _RatePlotNameDict = new Dictionary<string, int>();

        private void AddSubReport(ref Report rd, string subReport, string well, string run, string description, out Report rs)
        {
            rs = new Report(subReport, well, run, description);
            rd.Add(rs);
        }

        private void AddSubReport(ref Report rd, string subReport, string well, string run, string description)
        {
            rd.Add(subReport, well, run, description);
        }

        private Dictionary<string, string> _descriptions = new Dictionary<string, string>();

        public void printMaxBHAReport(frmPrint frmPrint, bool isPreview)
        {
            #region new report

            Cursor.Current = Cursors.WaitCursor;
            _descriptions.Clear();

            string sPath = GetIDASPath("DATAPATH") + @"\SperryReports\Application Generated\DD\Sag Correction\";

            Report report;
            Report subReport;

            string name = "Sag Correction Report";
            report = new Report(sPath + @"Sag Correction Report.srdf", m_sWell, m_Run.ToString(), "");
            string sWell = m_sWell;
            string sRun = m_Run.ToString();
            string desc = SurveyDescription;

            AddSubReport(ref report, sPath + @"Definitions\Drilling Header_unitindependent.srdf", sWell, sRun, "");

            AddSubReport(ref report, sPath + @"Definitions\Subreport_Run and Drill String.srdf", sWell, sRun, desc);
            AddSubReport(ref report, sPath + @"Definitions\Drillstring Cumulative_unitindependent.srdf", sWell, sRun, m_sDescription);
            AddSubReport(ref report, sPath + @"Definitions\Subreport_Schematics.srdf", sWell, sRun, desc);
            AddSubReport(ref report, sPath + @"Definitions\Subreport_Comments.srdf", sWell, sRun, desc);
            
            

            if (SurveyCalculated == true && SurveyPrint == true)
            {
                AddSubReport(ref report, sPath + @"Definitions\Subreport_Survey Correction.srdf", sWell, sRun, m_sDescription, out subReport);
                AddSubReport(ref subReport, sPath + @"Definitions\Subreport_Survey Correction Geometry Operation Parameters.srdf", sWell, sRun, desc);
                AddSubReport(ref subReport, sPath + @"Definitions\Subreport_Survey Correction Hole Geometry.srdf", sWell, sRun, desc);
                AddSubReport(ref subReport, sPath + @"Definitions\Subreport_Survey Correction Tool Type Description.srdf", sWell, sRun, desc);
                AddSubReport(ref subReport, sPath + @"Definitions\Subreport_Survey Correction Result.srdf", sWell, sRun, desc);
                string resultReportName = sPath + @"Definitions\Subreport_Survey Correction Result";
                if (IsGeoPilot)
                {
                    resultReportName += " GEO";
                }
                if (cbHoleSize.Checked)
                {
                    resultReportName += " ACAL";
                }
                resultReportName += " Table.srdf";
                AddSubReport(ref subReport, resultReportName, sWell, sRun, desc);
                AddSubReport(ref subReport, sPath + @"Definitions\Subreport_Survey Correction Plot.srdf", sWell, sRun, desc);

                if (rbDualSurvey.Checked)
                {
                    AddSubReport(ref subReport, sPath + @"Definitions\Subreport_Survey Correction Result 2.srdf", sWell, sRun, desc);
                    string resultReportName2 = sPath + @"Definitions\Subreport_Survey Correction Result";
                    if (IsGeoPilot)
                    {
                        resultReportName2 += " GEO";
                    }
                    if (cbHoleSize.Checked)
                    {
                        resultReportName2 += " ACAL";
                    }
                    resultReportName2 += " Table 2.srdf";
                    AddSubReport(ref subReport, resultReportName2, sWell, sRun, desc);
                    AddSubReport(ref subReport, sPath + @"Definitions\Subreport_Survey Correction Plot 2.srdf", sWell, sRun, desc);
                }
            }

            report.Generate(isPreview, m_adiDB.Server);

            #endregion

            Cursor.Current = Cursors.Default;
        }

        private AdiDataSet InitAdiDataSet(string record, string desc, AdiRecord.OpenMode mode)
        {
            AdiDataSet ads = new AdiDataSet(m_adiDB, record, desc, mode);
            ads.Well = m_sWell;
            ads.Run = m_adiDB.ConvertToRunAlias(m_Run);
            ads.RealTimeMode = false;

            return ads;
        }

        private AdiDataSet InitAdiDataSet(string record, string desc, AdiRecord.OpenMode mode, bool bagDataMode)
        {
            AdiDataSet ads = InitAdiDataSet(record, desc,
                AdiDataSet.OpenMode.Read);
            ads.BagDataMode = bagDataMode;

            return ads;
        }

        private string GetToolType(string record, string desc)
        {
            AdiDataSet ads = InitAdiDataSet(record, desc,
                AdiDataSet.OpenMode.Read, true);

            string toolType = string.Empty;
            object obj = null;
            if (ads.Open())
            {
                if (ads.ReadBagData(ref obj, "Tool Type Desc", AdiVariable.VariableType.VT_STRING, null))
                {
                    toolType = (string)obj;
                }
            }
            ads.Close();

            return toolType;
        }

        private bool CheckMaxBHAWhirlColumn(string desc, int col)
        {
            AdiDataSet ads = InitAdiDataSet("MaxBHA Whirl", desc,
                AdiDataSet.OpenMode.Read);

            double value = 0.0;
            if (ads.Open())
            {
                int count = 0;
                bool b = ads.Read(1, ref count);
                if (b == false)
                    return false;

                ads.GetValue(col + 2, 0, ref value);
                ads.Close();
            }

            if (value != 0.0)
                return true;
            else
                return false;
        }
        /// <summary>
        /// Check if there are values in certain column in a description
        /// </summary>
        /// <param name="record">record name</param>
        /// <param name="desc">descrition user want to check</param>
        /// <param name="columnName">column user want to check</param>
        /// <param name="unit">unit of the column</param>
        /// <returns>true: there are values</returns>
        private bool CheckDescriptionColumn(string record, string desc, int col)
        {
            AdiDataSet ads = InitAdiDataSet(record, desc, AdiDataSet.OpenMode.Read | AdiRecord.OpenMode.Shared);

            double value = 0.0;
            if (ads.Open())
            {
                int count = 0;
                if (ads.Read(10, ref count))
                {
                    for (int i = 0; i < count; i++)
                    {
                        ads.GetValue(col, i, ref value);
                        if (value != 0.0)
                        {
                            break;
                        }
                    }
                }
                ads.Close();
            }
            return (value != 0.0);
        }

        public List<string> GetPlotListFromRecord(string description)
        {
            List<string> plotList = new List<string>();

            AdiDataSet ads = InitAdiDataSet("MaxBHA WhirlCh", description,
                AdiDataSet.OpenMode.Read | AdiRecord.OpenMode.Shared);
            if (ads.Open())
            {
                int count = 0;
                ads.Read(ads.GetNumberOfRecords(), ref count);
                for (int i = 0; i < count; i++)
                {
                    string plotName = string.Empty;
                    ads.GetValue(0, i, ref plotName);
                    plotList.Add(plotName);
                }
            }
            ads.Close();

            return plotList;
        }

        private List<string> GetPrintingPlotList(GroupBox groupBox)
        {
            List<string> plotList = new List<string>();
            foreach (Control control in groupBox.Controls[0].Controls)
            {
                CheckBox checkBox = control as CheckBox;
                if (checkBox == null || checkBox.Checked == false)
                    continue;

                plotList.Add(checkBox.Text);
            }
            return plotList;
        }

        private bool ASurveyCalculated = false;
        private bool BSurveyCalculated = false;
        public bool SurveyCalculated
        {
            get
            {
                if (this.rbtnAdvance.Checked)
                    return ASurveyCalculated;
                else
                    return BSurveyCalculated;
            }
            set
            {
                if (this.rbtnAdvance.Checked)
                    ASurveyCalculated = value;
                else
                    BSurveyCalculated = value;
            }
        }
        
        public bool SurveyPrint = true;

        public List<string> PrintCheckBoxStatusList = new List<string>();

        public void ResetPrintStatus()
        {
            PrintCheckBoxStatusList.Clear();

            SurveyCalculated = false;
        }

        private void ResetPrintStatus(bool isBasicMode)
        {
            if (isBasicMode == true)
            {
                BSurveyCalculated = false;
            }
            else
            {
                ASurveyCalculated = false;
            }
        }

        private void SaveResultsToDatabase(CalculationOption calcOption)
        {
            string desc = null;

            if (calcOption == CalculationOption.CALC_OPT_SURVEYCORRECT)
            {
                desc = SurveyDescription;
                SaveGeometryBagData(desc);
                SaveSurvey(desc);
                ReportReady = SurveyCalculated = true;
            }

            SaveResults(calcOption, desc);
        }

        public void SaveComment()
        {
            AdiDataSet ads = InitAdiDataSet("MaxBHA WellInfo", SurveyDescription,
                AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);

            if (ads.Open())
            {
                AdiBagData bd = new AdiBagData(ads, "", AdiBagData.OpenMode.Write);
                StringCollection ar = new StringCollection();

                ar.Add("Comment");

                bd.AddVariables(ar);

                int i = 0;
                if (bd.Open())
                {
                    bd.PutTextValue(i++, 0, this.comment);
                }
                bd.Write();
                bd.Close();
            }
            ads.Close();
        }
        public void LoadComment()
        {
            comment = "";

            AdiDataSet ads = InitAdiDataSet("MaxBHA WellInfo", SurveyDescription,
                AdiDataSet.OpenMode.Read);

            if (ads.Open())
            {
                AdiBagData bd = new AdiBagData(ads, "", AdiBagData.OpenMode.Read);
                StringCollection ar = new StringCollection();

                ar.Add("Comment");

                bd.AddVariables(ar);

                int i = 0;
                if (bd.Open() && bd.Read())
                {
                    bd.GetValue(0, 0, ref comment);
                }

                bd.Close();
            }
            ads.Close();
        }

        private string GetVariableValue(string inputValue)
        {
            string[] value = inputValue.Trim().Split('@');
            string returnValue = value[1];
            return returnValue;
        }

        private void SaveSurvey(string description)
        {
            string rec;
            C1FlexGrid fg;
            SurveyCorrectionCalc calc;
            string graphdesc;
            List<SurveyCorrectionData> svylist;
            string sensorName;

            if (firstSurvey)
            {
                rec = "MaxBHA Survey";
                fg = fgSurvey1;
                calc = SurveyCalc1;
                graphdesc = "Inclination";
                svylist = surveyList1;
                sensorName = cbSvySensor1.Text;
            }
            else
            {
                rec = "MaxBHA Survey 2";
                fg = fgSurvey2;
                calc = SurveyCalc2;
                graphdesc = "Inclination2";
                svylist = surveyList2;
                sensorName = cbSvySensor2.Text;
            }

            AdiDataSet ads = InitAdiDataSet(rec, description,
                AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);

            int num = fg.Rows.Count - 1;

            if (ads.Open())
            {
                ads.AllocateBitFieldsAndBuffers(num);
                for (int index = 0; index < num; index++)
                {
                    Row row = fg.Rows[index + 1];
                    if (row["Depth"] is double)
                    {
                        ads.SetValue(0, index, (double)row["Depth"] / m_utDepth);
                    }
                    else
                    {
                        ads.SetValue(0, index, double.Parse(((string)row["Depth"]).Replace("*", "")) / m_utDepth);
                    }
                    if (this.cbHoleSize.Checked == true)
                    {
                        if (row["HoleSize"] is string)
                            ads.SetValue(1, index, double.Parse(tbSingleHz.Text) / m_utDiameter);
                        else
                            ads.SetValue(1, index, (double)row["HoleSize"] / m_utDiameter);
                    }
                    ads.SetValue(2, index, (double)row["Inclination"]);
                    ads.SetValue(3, index, (double)row["Azimuth"]);
                    if (row["CorrctedInclination"] == "")
                    {
                        ads.SetBitField(4, index, false);
                        ads.SetBitField(5, index, false);
                        ads.SetBitField(8, index, false);
                    }
                    else
                    {
                        ads.SetValue(4, index, (double)row["CorrctedInclination"]);
                        ads.SetValue(5, index, (double)row["DeltaInclination"]);
                        ads.SetValue(8, index, row["DLS"].ToString());
                    }

                    if (MaxBHAToolType == ToolType.GEOPILOT)
                    {
                        ads.SetValue(6, index, row["GPDeflection"].ToString());
                        ads.SetValue(7, index, row["GPToolface"].ToString());
                    }
                    SurveyCorrectionData survey = svylist[index];
                    ads.SetValue(9, index, survey.TVD1.ToString("0.000"));
                    ads.SetValue(10, index, survey.TVD2.ToString("0.000"));

                    if (MaxBHAToolType == ToolType.MOTOR)
                    {
                        ads.SetValue(11, index, survey.Toolface.ToString("0.00"));
                    }

                }
                ads.Write(num, false);
            }
            ads.Close();
            ads.BagDataMode = true;
            AdiDataSet.OpenMode mode = (AdiDataSet.OpenMode)(AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Shared | AdiDataSet.OpenMode.NoTruncate);
            ads.Mode = mode;

            if (ads.Open())
            {
                AdiBagData bd = new AdiBagData(ads, "", AdiBagData.OpenMode.Write);
                StringCollection ar = new StringCollection();
                ar.Add("Graph Title1");
                ar.Add("Graph1");
                ar.Add("Graph Title2");
                ar.Add("Graph2");
                ar.Add("Svy to Bit");
                ar.Add("Sensor Name");
                ar.Add("Depth");
                ar.Add("Hole Diameter");
                ar.Add("Inclination");
                ar.Add("Azimuth");
                ar.Add("Corrected Inc");
                ar.Add("Delta Inc");
                ar.Add("GP Deflection");
                ar.Add("Toolface Grav");
                ar.Add("DogLeg Severity");
                ar.Add("Run Name");
                ar.Add("Survey Desc");
                ar.Add("Survey Desc Out");
                ar.Add("ToolPara Name1");
                ar.Add("ToolPara Value1");
                ar.Add("ToolPara Value2");
                ar.Add("ToolPara Name3");
                ar.Add("ToolPara Value3");
                ar.Add("Start Depth");
                ar.Add("End Depth");
                ar.Add("Tool Type Desc");
                bd.AddVariables(ar);

                int i = 0;
                string str = tabResultChart.SelectedTab.Text;
                if (bd.Open())
                {
                    bd.PutTextValue(i++, 0, graphdesc);
                    Bitmap bitm = GetPlotBitMap(graphdesc);
                    MemoryStream memStr = new MemoryStream();
                    bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                    byte[] barrImage = memStr.ToArray();
                    bd.PutVariantValue(barrImage, i++, 0);

                    /* taken out for now since results are wrong
                    bd.PutTextValue(i++, 0, "TVD");
                    bitm = GetPlotBitMap("TVD");
                    memStr = new MemoryStream();
                    bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                    barrImage = memStr.ToArray();
                    bd.PutVariantValue(barrImage, i++, 0);
                    bitm = GetPlotBitMap(str);
*/

                    i++;
                    i++;

                    bd.PutVariantValue(calc.arg.surveytobit / m_utDepth, i++, 0);
                    bd.PutTextValue(i++, 0, sensorName);

                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);

                    bd.PutTextValue(i++, 0, calc.arg.well);
                    bd.PutTextValue(i++, 0, calc.arg.descInput);
                    bd.PutTextValue(i++, 0, calc.arg.descOutput);
                    bd.PutTextValue(i++, 0, "Hole Size (ACAL)");
                    if (cbHoleSize.Checked)
                    {
                        bd.PutTextValue(i++, 0, comboBoxHoleSize.Text);
                    }
                    else
                    {
                        bd.PutTextValue(i++, 0, "N/A");
                    }
                    if (IsGeoPilot)
                    {
                        bd.PutTextValue(i++, 0, cbSvyToolface.Text);
                        bd.PutTextValue(i++, 0, tbSvyDeflecRec.Text);
                        bd.PutTextValue(i++, 0, cbSvyDeflec.Text);
                    }
                    else
                    {
                        bd.PutTextValue(i++, 0, "");
                        bd.PutTextValue(i++, 0, "");
                        bd.PutTextValue(i++, 0, "");
                    }
                    bd.PutVariantValue(calc.arg.startDepth / m_utDepth, i++, 0);//double.Parse(tbSvyStart.Text) / m_utDepth, i++, 0);
                    bd.PutVariantValue(calc.arg.endDepth / m_utDepth, i++, 0);//double.Parse(tbSvyEnd.Text) / m_utDepth, i++, 0);

                    bd.PutTextValue(i++, 0, MaxBHAToolType.ToString());
                }
                bd.Write();
                bd.Close();
            }
            ads.Close();
        }


        public Bitmap ReadGraphFromInSite(string description, string graphTitle)
        {
            string record = string.Empty;
            if (graphTitle == "Schematic")
            {
                record = "MaxBHA Geometry";
            }
            else
            {
                record = "MaxBHA Survey";
            }
            return ReadBagGraph(record, description, graphTitle);
        }

        private Bitmap ReadRecordGraph(string record, string description, string graphTitle)
        {
            AdiDB adiDB = new AdiDB();
            adiDB.Initialize(m_sServer);
            adiDB.Well = m_sWell;
            adiDB.Run = m_Run.ToString();

            AdiDataSet sourceAds = new AdiDataSet(adiDB, record, description,
                AdiDataSet.OpenMode.Read);
            sourceAds.Well = adiDB.Well;
            sourceAds.Run = adiDB.Run;
            sourceAds.RealTimeMode = false;

            Bitmap bitmap = null;
            if (sourceAds.Open())
            {
                int count = 0;
                string title = string.Empty;
                sourceAds.Read(sourceAds.GetNumberOfRecords(), ref count);
                for (int i = 0; i < count; i++)
                {
                    sourceAds.GetValue(0, i, ref title);
                    if (string.IsNullOrEmpty(title) == false && title == graphTitle)
                    {
                        byte[] bytes = null;
                        sourceAds.GetValue(1, i, ref bytes);
                        bitmap = new Bitmap(new MemoryStream(bytes));
                    }
                }
            }
            sourceAds.Close();

            return bitmap;
        }

        private Bitmap ReadBagGraph(string record, string description, string graphTitle)
        {
            AdiDB adiDB = new AdiDB();
            adiDB.Initialize(m_sServer);
            adiDB.Well = m_sWell;
            adiDB.Run = m_Run.ToString();

            AdiDataSet sourceAds = new AdiDataSet(adiDB, record, description,
                AdiDataSet.OpenMode.Read);
            sourceAds.Well = adiDB.Well;
            sourceAds.Run = adiDB.Run;
            sourceAds.RealTimeMode = false;

            sourceAds.BagDataMode = true;

            object obj = null;
            Bitmap bitmap = null;
            if (sourceAds.Open())
            {
                if (graphTitle == "Schematic")
                {
                    if (sourceAds.ReadBagData(ref obj, "Graph", AdiVariable.VariableType.VT_NONE, null))
                    {
                        byte[] bytes = (byte[])obj;
                        bitmap = new Bitmap(new MemoryStream(bytes));
                    }
                }
                else
                {
                    for (int i = 1; i <= 6; i++)
                    {
                        string title = string.Empty;
                        if (sourceAds.ReadBagData(ref obj, "Graph Title" + i.ToString(), AdiVariable.VariableType.VT_STRING, null))
                        {
                            title = (string)obj;
                            if (string.IsNullOrEmpty(title) == false && title == graphTitle)
                            {
                                if (sourceAds.ReadBagData(ref obj, "Graph" + i.ToString(), AdiVariable.VariableType.VT_NONE, null))
                                {
                                    byte[] bytes = (byte[])obj;
                                    bitmap = new Bitmap(new MemoryStream(bytes));
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            sourceAds.Close();

            return bitmap;
        }

        private void SaveBagGraphToPrint(string record, AdiDataSet sourceAds, AdiDataSet destAds)
        {
            sourceAds.BagDataMode = true;

            object graph = null;
            if (sourceAds.Open())
            {
                sourceAds.ReadBagData(ref graph, "Graph", AdiVariable.VariableType.VT_NONE, null);
            }
            sourceAds.Close();

            destAds.BagDataMode = true;
            AdiDataSet.OpenMode mode = (AdiDataSet.OpenMode)(AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Shared | AdiDataSet.OpenMode.NoTruncate);
            destAds.Mode = mode;
            if (destAds.Open())
            {
                destAds.WriteBagData(graph, "Graph", AdiVariable.VariableType.VT_NONE, string.Empty);
            }
            destAds.Close();
        }

        private void SaveBagPlotsToPrint(string recordName, string sourceDesc, string destDesc, List<string> plotList)
        {
            AdiDataSet sourceAds = InitAdiDataSet(recordName, sourceDesc,
                AdiDataSet.OpenMode.Read, true);

            string caloption = string.Empty;
            List<KeyValuePair<string, object>> plots = new List<KeyValuePair<string, object>>();
            object graphSchematics = null;
            string firstValue = string.Empty;
            string secondValue = string.Empty;
            if (sourceAds.Open())
            {
                object obj = null;

                if (sourceAds.ReadBagData(ref obj, "Cal Option", AdiVariable.VariableType.VT_STRING, null))
                {
                    caloption = (string)obj;
                }
                if (sourceAds.ReadBagData(ref obj, "Schematic", AdiVariable.VariableType.VT_NONE, null))
                {
                    graphSchematics = obj;
                }
                if (sourceAds.ReadBagData(ref obj, "Parameter 1", AdiVariable.VariableType.VT_STRING, null))
                {
                    firstValue = (string)obj;
                }
                if (sourceAds.ReadBagData(ref obj, "Parameter 2", AdiVariable.VariableType.VT_STRING, null))
                {
                    secondValue = (string)obj;
                }
                for (int i = 1; i <= 6; i++)
                {
                    string graphTitle = string.Empty;
                    object graph = null;
                    if (sourceAds.ReadBagData(ref obj, "Graph Title" + i.ToString(), AdiVariable.VariableType.VT_STRING, null))
                    {
                        graphTitle = (string)obj;
                        if (string.IsNullOrEmpty(graphTitle) == false && plotList.Contains(graphTitle) == true)
                        {
                            if (sourceAds.ReadBagData(ref obj, "Graph" + i.ToString(), AdiVariable.VariableType.VT_NONE, null))
                            {
                                graph = obj;
                            }
                            if (graph != null)
                            {
                                KeyValuePair<string, object> plot = new KeyValuePair<string, object>(graphTitle, graph);
                                plots.Add(plot);
                            }
                        }
                    }
                }
            }
            sourceAds.Close();

            AdiDataSet destAds = InitAdiDataSet(recordName, destDesc,
                AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);
            destAds.WriteMode = AdiDataSet.DataSetWriteMode.StoreData | AdiDataSet.DataSetWriteMode.Overwrite;
            destAds.BagDataMode = true;

            if (destAds.Open())
            {
                destAds.WriteBagData(caloption, "Cal Option", AdiVariable.VariableType.VT_STRING, string.Empty);
                destAds.WriteBagData(graphSchematics, "Schematic", AdiVariable.VariableType.VT_NONE, string.Empty);
                destAds.WriteBagData(firstValue, "Parameter 1", AdiVariable.VariableType.VT_STRING, string.Empty);
                destAds.WriteBagData(secondValue, "Parameter 2", AdiVariable.VariableType.VT_STRING, string.Empty);
                for (int i = 1; i <= plots.Count; i++)
                {
                    destAds.WriteBagData(plots[i - 1].Key, "Graph Title" + i.ToString(), AdiVariable.VariableType.VT_STRING, string.Empty);
                    destAds.WriteBagData(plots[i - 1].Value, "Graph" + i.ToString(), AdiVariable.VariableType.VT_NONE, string.Empty);
                }
            }
            destAds.Close();
        }

        private void SaveRecPlotsToPrint(string sourceDescription, string destDescription, List<string> plotList)
        {
            AdiDataSet sourceAds = InitAdiDataSet("MaxBHA WhirlCh", sourceDescription,
                AdiDataSet.OpenMode.Read);

            List<KeyValuePair<string, byte[]>> plots = new List<KeyValuePair<string, byte[]>>();
            if (sourceAds.Open())
            {
                int count = 0;
                string graphTitle = string.Empty;
                sourceAds.Read(sourceAds.GetNumberOfRecords(), ref count);
                for (int i = 0; i < count; i++)
                {
                    sourceAds.GetValue(0, i, ref graphTitle);
                    if (plotList.Contains(graphTitle) == true)
                    {
                        byte[] graph = null;
                        sourceAds.GetValue(1, i, ref graph);

                        KeyValuePair<string, byte[]> plot = new KeyValuePair<string, byte[]>(graphTitle, graph);
                        plots.Add(plot);
                    }
                }
            }
            sourceAds.Close();

            AdiDataSet destAds = InitAdiDataSet("MaxBHA WhirlCh", destDescription,
                AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);
            destAds.WriteMode = AdiDataSet.DataSetWriteMode.StoreData | AdiDataSet.DataSetWriteMode.Overwrite;

            if (destAds.Open())
            {
                destAds.AllocateBitFieldsAndBuffers(plots.Count);

                for (int i = 0; i < plots.Count; i++)
                {
                    destAds.SetValue(0, i, plots[i].Key);
                    destAds.SetValue(1, i, plots[i].Value);
                }
                destAds.Write(plots.Count, false);
            }
            destAds.Close();

            SaveBagGraphToPrint("MaxBHA WhirlCh", sourceAds, destAds);
        }

        private void SaveModeData()
        {
            AdiDataSet ads = InitAdiDataSet("MaxBHA Geometry", m_sDescription,
                AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);
            SaveGeometry(ads);
            SaveSchematicsBagData(ads);

            ads.Dispose();
        }

        private void SaveGeometry(AdiDataSet ads)
        {
            int num = geoControl.Count;
            foreach (GeometryControl.Component comp in geoControl)
            {
                foreach (GeometryControl.Component subcomp in comp.SubComponents)
                {
                    if (subcomp.Type == ComponentType.Insert && !subcomp.Name.StartsWith("DM "))
                    {
                        continue;
                    }
                    num++;
                }
            }

            if (ads.Open())
            {
                ads.AllocateBitFieldsAndBuffers(num);
                int index = 0;
                int compIndex = 0;
                double totalLength = 0;
                foreach (GeometryControl.Component comp in geoControl)
                {
                    ads.SetValue(0, index, compIndex + 1);

                    Object obj = null;
                    ads.SetValue(1, index, comp.Name);

                    obj = comp.Parameters["OD"].Base;
                    double OD = 0.0;
                    if (obj != null) OD = Convert.ToDouble(obj);
                    ads.SetValue(3, index, OD);

                    obj = comp.Parameters["ID"].Base;
                    double ID = 0.0;
                    if (obj != null) ID = Convert.ToDouble(obj);
                    ads.SetValue(4, index, ID);

                    obj = comp.Parameters["Stiffness ID"].Base;
                    double SID = 0.0;
                    if (obj != null) SID = Convert.ToDouble(obj);
                    if (SID != 0) ads.SetValue(12, index, SID);

                    obj = comp.Parameters["Gauge"].Base;
                    double gauge = 0.0;
                    if (obj != null)
                    {
                        gauge = Convert.ToDouble(obj);
                        ads.SetValue(5, index, gauge);
                    }

                    obj = comp.Parameters["Weight"].Base;
                    double weight = 0.0;
                    if (obj != null) weight = Convert.ToDouble(obj);
                    ads.SetValue(6, index, weight);

                    obj = comp.Parameters["Length"].Base;
                    double length = 0.0;
                    if (obj != null)
                    {
                        length = Convert.ToDouble(obj);
                        totalLength += length;
                    }
                    ads.SetValue(8, index, length);

                    ads.SetValue(11, index, totalLength);

                    if (comp.Category != "EZ-Pilot")
                    {
                        obj = comp.Parameters["Gauge"].Base;
                        if (obj != null)
                        {
                            gauge = Convert.ToDouble(obj);
                            ads.SetValue(5, index, gauge);
                            if (obj != null)
                            {
                                obj = comp.Parameters["Dist From Btm"].Base;

                                double t = 0;
                                double dtobtm = Convert.ToDouble(obj);
                                if (dtobtm > 0)
                                    t = totalLength - length + dtobtm;
                                else
                                {
                                    if (comp.Class != "Bit")
                                        t = totalLength - length / 2;
                                }

                                ads.SetValue(9, index, t);
                            }
                        }
                        else if (comp.Category == "Geo-Pilot" && comp.Name.CompareTo("Geo-Pilot 5200 Flex Collar") == 0)    // special case with non-guage component
                        {
                            double t = 0;
                            t = totalLength - length + 10.462;
                            ads.SetValue(9, index, t);
                        }
                    }

                    if (comp.Class == "Motor" || comp.Class == "Turbine")
                    {
                        obj = comp.Parameters["Bend Angle"].Base;
                        if (obj != null)
                        {
                            obj = comp.Parameters["Bend Distance"].Base;
                            if (obj != null)
                            {
                                double dtobtm = Convert.ToDouble(obj);
                                double t = totalLength - length + dtobtm;
                                ads.SetValue(9, index, t);
                            }
                        }
                    }

                    foreach (GeometryControl.Component subcomp in comp.SubComponents)
                    {
                        if (subcomp.Name.StartsWith("DM ") || subcomp.Type != ComponentType.Insert)
                        {
                            index++;
                            ads.SetValue(1, index, "-- " + subcomp.Name);
                            obj = subcomp.Parameters["Gauge"].Base;
                            if (obj != null)
                            {
                                gauge = Convert.ToDouble(obj);
                                ads.SetValue(5, index, gauge);
                            }
                            obj = subcomp.Parameters["Dist From Btm"].Base;
                            if (obj != null)
                            {
                                double dtobtm = Convert.ToDouble(obj);
                                if (dtobtm <= 0)
                                    dtobtm = length / 2;
                                double t = totalLength - length + dtobtm;
                                ads.SetValue(9, index, t);
                            }
                        }
                    }// end foreach subcomp                      

                    index++;
                    compIndex++;
                }// end foreach comp

            }
            ads.Write(num, false);
            ads.Close();
        }

        private void SaveSchematicsBagData(AdiDataSet ads)
        {
            ads.BagDataMode = true;
            AdiDataSet.OpenMode mode = (AdiDataSet.OpenMode)(AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create | AdiDataSet.OpenMode.Shared | AdiDataSet.OpenMode.NoTruncate);
            ads.Mode = mode;

            if (ads.Open())
            {
                AdiBagData bd = new AdiBagData(ads, "", AdiBagData.OpenMode.Write);
                StringCollection ar = new StringCollection();

                ar.Add("DataSource");
                ar.Add("DataSource Name");
                ar.Add("Drill String");
                ar.Add("Description");

                ar.Add("Time & Date");
                bd.AddVariables(ar);

                int i = 0;
                if (bd.Open())
                {
                    bd.PutTextValue(i++, 0, "Run:");
                    bd.PutTextValue(i++, 0, ads.Run);
                    bd.PutTextValue(i++, 0, "Drill String:");
                    bd.PutTextValue(i++, 0, m_sDescription);

                    double now = ElsTime.dateTimeToEls(DateTime.Today);
                    bd.PutVariantValue(now, i++, 0); // current time&date

                    bd.Write();
                    bd.Close();
                }

                Bitmap bitm = GetSchematicsBitMapHorizontal();
                MemoryStream memStr = new MemoryStream();
                bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                byte[] barrImage = memStr.ToArray();

                ads.WriteBagData(barrImage, "Graph", AdiVariable.VariableType.VT_NONE, string.Empty);
            }
            ads.Close();
        }

        private void SaveGeometryBagData(string description)
        {
            AdiDataSet ads = InitAdiDataSet("MaxBHA Geometry", description,
                AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);

            #region bagdata
            ads.BagDataMode = true;
            AdiDataSet.OpenMode mode = (AdiDataSet.OpenMode)(AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create | AdiDataSet.OpenMode.Shared | AdiDataSet.OpenMode.NoTruncate);
            ads.Mode = mode;

            if (ads.Open())
            {
                AdiBagData bd = new AdiBagData(ads, "", AdiBagData.OpenMode.Write);
                StringCollection ar = new StringCollection();
                ar.Add("Cal Option");
                ar.Add("Bit Number");
                ar.Add("Bit Size");

                ar.Add("DataSource");
                ar.Add("DataSource Name");
                ar.Add("Drill String");
                ar.Add("Description");

                ar.Add("Inclination");
                ar.Add("Mud Weight");
                ar.Add("DogLeg Severity");
                ar.Add("Formation Index");
                ar.Add("weight");

                ar.Add("Hole Number");
                ar.Add("Hole Depth1");
                ar.Add("Hole Diameter1");
                ar.Add("Hole MudWeight1");
                ar.Add("Hole Depth2");
                ar.Add("Hole Diameter2");
                ar.Add("Hole MudWeight2");
                ar.Add("Hole Depth3");
                ar.Add("Hole Diameter3");
                ar.Add("Hole MudWeight3");
                ar.Add("Hole Depth4");
                ar.Add("Hole Diameter4");
                ar.Add("Hole MudWeight4");
                ar.Add("Hole Depth5");
                ar.Add("Hole Diameter5");
                ar.Add("Hole MudWeight5");

                ar.Add("Tool Type Desc");
                ar.Add("ToolPara Name1");
                ar.Add("ToolPara Value1");
                ar.Add("ToolPara Name2");
                ar.Add("ToolPara Value2");
                ar.Add("ToolPara Name3");
                ar.Add("ToolPara Value3");
                ar.Add("ToolPara Name4");
                ar.Add("ToolPara Value4");
                ar.Add("ToolPara Name5");
                ar.Add("ToolPara Value5");
                ar.Add("ToolPara Name6");
                ar.Add("ToolPara Value6");
                ar.Add("ToolPara Name7");
                ar.Add("ToolPara Value7");
                ar.Add("ToolPara Name8");
                ar.Add("ToolPara Value8");

                ar.Add("Time & Date");
                //bd.GetTextValue();
                bd.AddVariables(ar);

                int i = 0;
                if (bd.Open())
                {
                    string calculationOption = "Survey Correction";
                    bd.PutTextValue(i++, 0, calculationOption);

                    bd.PutTextValue(i++, 0, bm.GetStablizer(0).numBlade.ToString());
                    bd.PutVariantValue(bm.GetStablizer(0).gauge, i++, 0);

                    bd.PutTextValue(i++, 0, "Run:");
                    bd.PutTextValue(i++, 0, ads.Run);
                    bd.PutTextValue(i++, 0, "Drill String:");
                    bd.PutTextValue(i++, 0, m_sDescription);

                    i++;

                    try { bd.PutVariantValue(Double.Parse(tbMud.Text) / m_utMudDensity, i++, 0); }
                    catch { i++; }

                    i++;

                    try { bd.PutVariantValue(0.0, i++, 0); }
                    catch { i++; }

                    bd.PutVariantValue(0, i++, 0);

                    #region get hole config

                    bd.PutVariantValue(bm.HoleSizes.Count, i++, 0);

                    foreach (HoleConfigData Hd in bm.HoleSizes)
                    {
                        bd.PutVariantValue(Hd.distance, i++, 0);
                        bd.PutVariantValue(Hd.gauge, i++, 0);
                        bd.PutVariantValue(Hd.wob, i++, 0);
                    }
                    i += (5 - bm.HoleSizes.Count) * 3;
                    //}
                    #endregion

                    #region tool type

                    if (this.MaxBHAToolType == ToolType.MOTOR_ROT)
                    {
                        bd.PutTextValue(i++, 0, "Rotary");
                        i += 16;
                    }
                    else if (this.MaxBHAToolType == ToolType.GEOPILOT)
                    {
                        bd.PutTextValue(i++, 0, "Geo-Pilot");
                        bd.PutTextValue(i++, 0, "GP Deflection:");
                        bd.PutTextValue(i++, 0, this.cbSvyDeflec.Text);
                        bd.PutTextValue(i++, 0, "GP Toolface:");
                        bd.PutTextValue(i++, 0, this.cbSvyToolface.Text);
                        // End Xianhui Luo 2009-07-20

                        i += 2;

                        i += 10;
                        // End Xianhui Luo 2009-07-20
                    }
                    else if (this.MaxBHAToolType == ToolType.EZPILOT)
                    {
                        bd.PutTextValue(i++, 0, "EZ-Pilot");
                        bd.PutTextValue(i++, 0, "Cam Size:");
                        bd.PutTextValue(i++, 0, rstToolParam.camSize.ToString("0.00") + " mm");
                        bd.PutTextValue(i++, 0, "HPad Gauge:");
                        bd.PutTextValue(i++, 0, rstToolParam.gauge.ToString("0.00") + " in");
                        bd.PutTextValue(i++, 0, "HPad Location:");
                        bd.PutTextValue(i++, 0, rstToolParam.HPadDisToBtm.ToString("0.00") + " in");
                        bd.PutTextValue(i++, 0, "Opt,L Cam:");
                        bd.PutTextValue(i++, 0, rstToolParam.optCam.ToString("0.00") + " mm");
                        bd.PutTextValue(i++, 0, "RHous@Contact:");
                        bd.PutTextValue(i++, 0, rstToolParam.Rhous_Maj.ToString("0.00") + " in");
                        bd.PutTextValue(i++, 0, "Lwall@Contact:");
                        bd.PutTextValue(i++, 0, rstToolParam.LwallToBtm.ToString("0.00") + " in");
                        bd.PutTextValue(i++, 0, "Moment Tolerance:");
                        bd.PutTextValue(i++, 0, rstToolParam.CONV_LIMIT.ToString("0.00") + " ");
                        bd.PutTextValue(i++, 0, "Length Change:");
                        bd.PutTextValue(i++, 0, rstToolParam.LengthChange.ToString("0.00") + " in");
                    }
                    else if (this.MaxBHAToolType == ToolType.VPILOT)
                    {
                        bd.PutTextValue(i++, 0, "V-Pilot");
                        bd.PutTextValue(i++, 0, "Max Pad Force:");
                        bd.PutTextValue(i++, 0, this.tbMPF.Text + " " + GetUnitName("Force"));
                        bd.PutTextValue(i++, 0, "Max Pad Extent:");
                        bd.PutTextValue(i++, 0, this.tbMPE.Text + " " + GetUnitName("Pipe diameter"));
                        i += 12;
                    }
                    else if (this.MaxBHAToolType == ToolType.MOTOR)
                    {
                        string bendangle = "";
                        string benddistance = "";
                        string toolname = "Motor";
                        foreach (GeometryControl.Component c in geoControl)
                        {
                            if (c.Class == "Motor" || c.Class == "Turbine")
                            {
                                if (c.Class == "Turbine")
                                    toolname = "Turbine";
                                if(c.Parameters["Bend Angle"].Option != null)
                                    bendangle = ((double)c.Parameters["Bend Angle"].Option).ToString("#0.00");
                                if (c.Parameters["Bend Distance"].Option != null)
                                    benddistance = ((double)c.Parameters["Bend Distance"].Option).ToString("#0.00");
                                break;
                            }
                        }
                        bd.PutTextValue(i++, 0, toolname);
                        bd.PutTextValue(i++, 0, "Bend Dist from Btm:");
                        bd.PutTextValue(i++, 0, benddistance + " " + GetUnitName("Depth"));
                        bd.PutTextValue(i++, 0, "Bend Angle:");
                        bd.PutTextValue(i++, 0, bendangle + " " + GetUnitName("Hole angle"));

                        i += 2;
                        // End Xianhui Luo 2009-07-20

                        i += 2;

                        i += 8;
                        // End Xianhui Luo 2009-07-20
                    }
                    else if (this.MaxBHAToolType == ToolType.MOTOR_ROT)
                    {
                        string bendangle = "";
                        string benddistance = "";
                        foreach (GeometryControl.Component c in geoControl)
                        {
                            if (c.Class == "Motor" || c.Class == "Turbine")
                            {
                                bendangle = ((double)c.Parameters["Bend Angle"].Option).ToString("#0.00");
                                benddistance = ((double)c.Parameters["Bend Distance"].Option).ToString("#0.00");
                                break;
                            }
                        }
                        bd.PutTextValue(i++, 0, "Motor");
                        bd.PutTextValue(i++, 0, "Bend Dist from Btm:");
                        bd.PutTextValue(i++, 0, benddistance + " " + GetUnitName("Depth"));
                        bd.PutTextValue(i++, 0, "Bend Angle:");
                        bd.PutTextValue(i++, 0, bendangle + " " + GetUnitName("Hole angle"));
                        bd.PutTextValue(i++, 0, "Toolface:");
                        bd.PutTextValue(i++, 0, "Rotary");

                        i += 10;
                    }
                    double now = ElsTime.dateTimeToEls(DateTime.Now);
                    bd.PutVariantValue(now, i++, 0); // current time&date
                    #endregion

                    bd.Write();
                    bd.Close();
                }
                ads.Close();

                if (ads.Open())
                {
                    Bitmap bitm = GetSchematicsBitMapHorizontal();
                    MemoryStream memStr = new MemoryStream();
                    bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                    byte[] barrImage = memStr.ToArray();

                    ads.WriteBagData(barrImage, "Graph", AdiVariable.VariableType.VT_NONE, string.Empty);
                }
                ads.Close();
            }
            #endregion
        }

        private void SaveResults(CalculationOption calcOption, string desc)
        {
            AdiDataSet ads = InitAdiDataSet("MaxBHA results", desc,
                AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Create);

            int num = bm.NumStab;

                if (ads.Open())
                {
                    ads.AllocateBitFieldsAndBuffers(1);
                    ads.SetValue(1, 0, "N/A");
                    ads.SetValue(2, 0, "N/A");
                    ads.SetValue(3, 0, "N/A");
                    ads.SetValue(4, 0, "N/A");
                    ads.SetValue(5, 0, "N/A");
                    ads.SetValue(6, 0, "N/A");
                    ads.Write(1, false);
                }
                ads.Close();

            ads.BagDataMode = true;
            AdiDataSet.OpenMode mode = (AdiDataSet.OpenMode)(AdiDataSet.OpenMode.Write | AdiDataSet.OpenMode.Shared | AdiDataSet.OpenMode.NoTruncate);
            ads.Mode = mode;

            string selectedTabText = tabResultChart.SelectedTab.Text;
            if (ads.Open())
            {
                AdiBagData bd = new AdiBagData(ads, "", AdiBagData.OpenMode.Write);
                StringCollection ar = new StringCollection();
                ar.Add("Length Total");
                ar.Add("Side Force");
                ar.Add("BHA Deflection");
                ar.Add("BHA Slope");
                ar.Add("Shear Force");
                ar.Add("Bending Moment");
                ar.Add("Graph");
                ar.Add("Graph Title1");
                ar.Add("Graph1");
                ar.Add("Graph Title2");
                ar.Add("Graph2");           // 10
                ar.Add("Graph Title3");
                ar.Add("Graph3");
                ar.Add("Graph Title4");
                ar.Add("Graph4");
                ar.Add("Graph Title5");
                ar.Add("Graph5");
                ar.Add("Graph Title6");          //title name of bending stress plot -- add by xiaobin, 04/07/2009
                ar.Add("Graph6");                //plot picture of bending stress -- add by xiaobin, 04/07/2009
                ar.Add("ActPadExt Name");
                ar.Add("ActPadExt");         // 20
                ar.Add("FormIndex Name");
                ar.Add("Formation Index");
                ar.Add("ToolPara Name1");  //23
                ar.Add("ToolPara Value1");
                ar.Add("ToolPara Name2");
                ar.Add("ToolPara Value2");
                ar.Add("ToolPara Name3");
                ar.Add("ToolPara Value3");
                ar.Add("ToolPara Name4");
                ar.Add("ToolPara Value4");
                ar.Add("ToolPara Name5");
                ar.Add("ToolPara Value5");
                ar.Add("ToolPara Name6");
                ar.Add("ToolPara Value6");
                ar.Add("ToolPara Name7");
                ar.Add("ToolPara Value7");
                ar.Add("Cal Option");  //37
                ar.Add("Schematic");
                ar.Add("Comment");
                ar.Add("Formation Index");

                bd.AddVariables(ar);

                int i = 0;
                if (bd.Open())
                {
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);
                    bd.PutVariantValue(0, i++, 0);

                    Bitmap bitm = GetSchematicsBitMapHorizontal();
                    MemoryStream memStr = new MemoryStream();
                    bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                    byte[] barrImage = memStr.ToArray();
                    bd.PutVariantValue(barrImage, i++, 0);

                    #region get plots
                    if (calcOption == CalculationOption.CALC_OPT_FORCE || calcOption == CalculationOption.CALC_OPT_RATE
                        || calcOption == CalculationOption.CALC_OPT_FORMATIONINDEX)
                    {
                        if (this.profileFlag == true)
                        {
                            bd.PutTextValue(i++, 0, "Profile");
                            bitm = GetPlotBitMap("Profile");
                            memStr = new MemoryStream();
                            bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                            barrImage = memStr.ToArray();
                            bd.PutVariantValue(barrImage, i++, 0);
                        }

                        if (this.slopeFlag == true)
                        {
                            bd.PutTextValue(i++, 0, "Slope");
                            bitm = GetPlotBitMap("Slope");
                            memStr = new MemoryStream();
                            bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                            barrImage = memStr.ToArray();
                            bd.PutVariantValue(barrImage, i++, 0);
                        }

                        if (this.deflectionFlag == true)
                        {
                            bd.PutTextValue(i++, 0, "Deflection");
                            bitm = GetPlotBitMap("Deflection");
                            memStr = new MemoryStream();
                            bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                            barrImage = memStr.ToArray();
                            bd.PutVariantValue(barrImage, i++, 0);
                        }

                        if (this.shearFlag == true)
                        {
                            bd.PutTextValue(i++, 0, "Shear Force");
                            bitm = GetPlotBitMap("Shear Force");
                            memStr = new MemoryStream();
                            bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                            barrImage = memStr.ToArray();
                            bd.PutVariantValue(barrImage, i++, 0);
                        }

                        if (this.bendingFlag == true)
                        {
                            bd.PutTextValue(i++, 0, "Bending Moment");
                            bitm = GetPlotBitMap("Bending Moment");
                            memStr = new MemoryStream();
                            bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                            barrImage = memStr.ToArray();
                            bd.PutVariantValue(barrImage, i++, 0);
                        }

                        //TODO add by xiaobin, 04/07/2009
                        if (this.stressFlag == true)
                        {
                            bd.PutTextValue(i++, 0, "Bending Stress");
                            bitm = GetPlotBitMap("Bending Stress");
                            memStr = new MemoryStream();
                            bitm.Save(memStr, System.Drawing.Imaging.ImageFormat.Jpeg);
                            barrImage = memStr.ToArray();
                            bd.PutVariantValue(barrImage, i++, 0);
                        }
                    }
                    #endregion

                    i = 23;  // 21 to 23 fix by xiaobin -- 04/16/2009

                    i = 37;
                    string calculationOption = "Survey Correction";
                    bd.PutTextValue(i++, 0, calculationOption);

                    //Bitmap bitm2 = GetSchematicsBitMapHorizontalPlain();
                    bitm = GetSchematicsBitMapHorizontalPlain();

                    if (bitm != null)
                    {
                        MemoryStream memStr2 = new MemoryStream();
                        bitm.Save(memStr2, System.Drawing.Imaging.ImageFormat.Jpeg);
                        byte[] barrImage2 = memStr2.ToArray();
                        bd.PutVariantValue(barrImage2, i++, 0);// add plain bha schematic
                    }
                    else
                        i++;

                    bd.PutTextValue(i++, 0, lbStatus2.Text);// add warning message to report

                    try { bd.PutVariantValue(0.0, i++, 0); }// add formation index to results (only applies to formation index report)
                    catch { i++; }
                }

                bd.Write();
                bd.Close();
            }
            ads.Close();

            GetPlotBitMap(selectedTabText);
        }

        public List<Parameter> ReadParametersFromInSite(string record, List<Parameter> parameters, string description)
        {
            return ReadParametersFromInSite(record, parameters, description, false);
        }

        public List<Parameter> ReadParametersFromInSite(string record, List<Parameter> parameters, string description, bool isToolPara)
        {
            AdiDataSet ads = InitAdiDataSet(record, description,
                AdiDataSet.OpenMode.Read, true);

            object obj = null;
            if (ads.Open())
            {
                for (int i = parameters.Count - 1; i >= 0; i--)
                {
                    if (ads.ReadBagData(ref obj, parameters[i].SavedName, parameters[i].VariableType, null))
                    {
                        if (parameters[i].VariableType == AdiVariable.VariableType.VT_DOUBLE)
                        {
                            double value = (double)obj;
                            if (parameters[i].SavedName == "Mud Weight")
                            {
                                value = value * m_utMudDensity;
                            }
                            else if (parameters[i].SavedName.StartsWith("Hole Diameter") == true)
                            {
                                value = value * m_utDiameter;
                            }
                            else if (parameters[i].SavedName.StartsWith("Hole MudWeight") == true)
                            {
                                value = value * m_utWeight;
                            }
                            else if (parameters[i].SavedName.StartsWith("DogLeg Severity") == true)
                            {
                                value = value * m_utDogleg * 100;
                            }
                            else if (parameters[i].ShortUnit != null)
                            {
                                value = value * m_units[parameters[i].ShortUnit].FromBase(1.0);
                            }
                            obj = value.ToString("0.0##");
                        }
                        parameters[i].Value = obj.ToString();
                    }
                    else
                        parameters.RemoveAt(i);
                }

                if (isToolPara == true)
                {
                    for (int i = 1; i <= 8; i++)
                    {
                        string name = string.Empty;
                        if (ads.ReadBagData(ref obj, "ToolPara Name" + i.ToString(), AdiVariable.VariableType.VT_STRING, null))
                        {
                            name = (string)obj;
                            if (string.IsNullOrEmpty(name) == false)
                            {
                                if (ads.ReadBagData(ref obj, "ToolPara Value" + i.ToString(), AdiVariable.VariableType.VT_STRING, null))
                                {
                                    string value = (string)obj;
                                    Parameter parameter = new Parameter(name, string.Empty, value);
                                    parameters.Add(parameter);
                                }
                            }
                        }
                    }
                }
            }
            ads.Close();

            return parameters;
        }

        #region Export to Excel
        public void ExportResultData(List<string> calcOptionList)
        {
            if (CreateADIExcelExport())
            {
                //Create and open Excel file
                //user input folder and file name
                string fileName = "Calculations";
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "Excel Files (*.xls)|*.xls";
                dialog.FileName = fileName;
                if (dialog.ShowDialog() == DialogResult.Cancel)
                {
                    return;
                }
                fileName = dialog.FileName;

                //write data to excel object 
                C1XLBook book = new C1XLBook();
                XLSheet sheetWellInfo = book.Sheets[0];
                sheetWellInfo.Name = "Well Info";
                //Set style
                SetExcelFormat(book);
                //Export first page data
                ExportWellInfo(sheetWellInfo);
                //Export calculation result
                foreach (string calcOption in calcOptionList)
                {
                    string description = SurveyDescription;

                    XLSheet sheetCalculation = book.Sheets.Add();
                    sheetCalculation.Name = "SurveyCorrectionData";

                    ExportSurvey(sheetCalculation, description);
                }

                //Save and close Excel file 
                try
                {
                    book.Save(fileName);
                    DlgExportExcel dlg = new DlgExportExcel();
                    dlg.FileName = fileName;
                    dlg.Message = "The tabular data of Calculations have been exported into file \"" + fileName + "\".";
                    dlg.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(" Failed to export data. Error Message: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void ExportResultData(string calcOption)
        {
            if (CreateADIExcelExport())
            {
                string description = SurveyDescription;
                //Create and open Excel file
                //user input folder and file name
                string fileName = "SurveyCorrectionData";
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "Excel Files (*.xls)|*.xls";
                dialog.FileName = fileName;
                if (dialog.ShowDialog() == DialogResult.Cancel)
                {
                    return;
                }
                fileName = dialog.FileName;

                //write data to excel object 
                C1XLBook book = new C1XLBook();
                XLSheet sheetWellInfo = book.Sheets[0];
                sheetWellInfo.Name = "Well Info";
                XLSheet sheetCalculation = book.Sheets.Add();
                sheetCalculation.Name = "Calculation";
                //Set style
                SetExcelFormat(book);
                //Export first page data
                ExportWellInfo(sheetWellInfo);
                //Export calculation result
                ExportSurvey(sheetCalculation, description);
                //Save and close Excel file 
                try
                {
                    book.Save(fileName);
                    DlgExportExcel dlg = new DlgExportExcel();
                    dlg.FileName = fileName;
                    dlg.Message = "The tabular data of " + calcOption + " have been exported into file \"" + fileName + "\".";
                    dlg.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(" Failed to export data. Error Message: " + ex.Message, "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        XLStyle titleStyle = null;
        XLStyle titleStyle2 = null;
        XLStyle headerStyle = null;
        XLStyle[] contentStyle = null;
        XLStyle contentHighlight = null;
        XLStyle infoNameStyle = null;
        XLStyle[] leftStyle = null;

        private void SetExcelFormat(C1XLBook book)
        {
            string fontName = "Times New Roman";
            titleStyle = new XLStyle(book);
            titleStyle2 = new XLStyle(book);
            headerStyle = new XLStyle(book);
            contentHighlight = new XLStyle(book);

            titleStyle.AlignHorz = XLAlignHorzEnum.Center;
            Font titleFont = new Font(fontName, 16, FontStyle.Bold);
            titleStyle.Font = titleFont;
            titleStyle.ForeColor = Color.DarkBlue;

            titleStyle2.AlignHorz = XLAlignHorzEnum.Left;
            Font titleFont2 = new Font(fontName, 12, FontStyle.Bold);
            titleStyle2.Font = titleFont2;
            titleStyle2.ForeColor = Color.DarkBlue;

            headerStyle.SetBorderStyle(XLLineStyleEnum.Thin);
            headerStyle.AlignHorz = XLAlignHorzEnum.Center;
            headerStyle.BackColor = Color.LightBlue;
            headerStyle.ForeColor = Color.Black;
            headerStyle.AlignHorz = XLAlignHorzEnum.Center;
            Font headerFont = new Font(fontName, 10, FontStyle.Bold);
            headerStyle.Font = headerFont;

            Font contentFont = new Font(fontName, 10);
            contentStyle = new XLStyle[8];
            for (int i = 0; i < 8; i++)
            {
                contentStyle[i] = new XLStyle(book);
                contentStyle[i].SetBorderStyle(XLLineStyleEnum.Thin);
                contentStyle[i].Font = contentFont;
                contentStyle[i].ForeColor = Color.DarkBlue;
            }
            contentStyle[1].Format = "0";
            contentStyle[2].Format = "0.0";
            contentStyle[3].Format = "0.00";
            contentStyle[4].Format = "0.000";
            contentStyle[5].Format = "0.0000";
            contentStyle[6].Format = "0.00000";
            contentStyle[7].Format = "0.0##";

            contentHighlight.SetBorderStyle(XLLineStyleEnum.Thin);
            Font highlightFont = new Font(fontName, 10, FontStyle.Bold);
            contentHighlight.Font = highlightFont;
            contentHighlight.ForeColor = Color.Red;
            contentHighlight.BackColor = Color.Yellow;
            contentHighlight.ForeColor = Color.Red;

            infoNameStyle = new XLStyle(book);
            infoNameStyle.AlignHorz = XLAlignHorzEnum.Right;
            infoNameStyle.ForeColor = Color.DarkBlue;
            Font infoFont = new Font(fontName, 10, FontStyle.Bold);
            infoNameStyle.Font = infoFont;

            leftStyle = new XLStyle[6];
            for (int i = 0; i < 6; i++)
            {
                leftStyle[i] = new XLStyle(book);
                leftStyle[i].AlignHorz = XLAlignHorzEnum.Left;
                leftStyle[i].Font = infoFont;
                leftStyle[i].ForeColor = Color.DarkBlue;
            }
            leftStyle[1].Format = "DD-MMM-YYYY";
            leftStyle[2].Format = "0";
            leftStyle[3].Format = "0.0";
            leftStyle[4].Format = "0.00";
            leftStyle[5].Format = "0.0###";
        }

        private void SetExcelColumnWidth(XLSheet sheet, int[] widthArray)
        {
            for (int i = 0; i < widthArray.Length; i++)
            {
                if (widthArray[i] >= 0)
                {
                    sheet.Columns[i].Width = C1XLBook.PixelsToTwips(widthArray[i]);
                }
            }
        }

        private void WriteExcelTableData(XLSheet sheet, XLStyle style, int rowIndex, int startColIndex, List<string> rowData, List<XLStyle> formatStyle)
        {
            //exception prevention
            if (rowData == null)
            {
                return;
            }

            int colIndex = startColIndex;
            for (int i = 0; i < rowData.Count; i++)
            {
                if (formatStyle != null && i < formatStyle.Count && formatStyle[i] != null)
                {
                    float result;
                    if (float.TryParse(rowData[i], out result) == true)
                    {
                        sheet[rowIndex, colIndex].SetValue(result, formatStyle[i]);
                    }
                    else
                    {
                        sheet[rowIndex, colIndex].SetValue(rowData[i], style);
                    }
                    colIndex++;
                }
                else
                {
                    sheet[rowIndex, colIndex++].SetValue(rowData[i], style);
                }
            }
        }

        private List<string> GetDataFromDataset(AdiDataSet ads, int bufferIndex)
        {
            List<string> data = new List<string>();
            for (int i = 0; i < ads.VariableList.Count; i++)
            {
                switch (ads.VariableList[i].VarType)
                {
                    case AdiVariable.VariableType.VT_FLOAT:
                        float f = 0f;
                        if (ads.GetValue(i, bufferIndex, ref f))
                        {
                            data.Add(f.ToString());
                        }
                        else
                        {
                            data.Add("");
                        }
                        break;
                    default:
                        string text = "";
                        if (ads.GetTextValue(ref text, i, bufferIndex))
                        {
                            data.Add(text);
                        }
                        else
                        {
                            data.Add("");
                        }
                        break;
                }
            }
            return data;
        }

        AdiDB _adi_ExcelExport;
        private bool CreateADIExcelExport()
        {
            // define database object
            try
            {
                _adi_ExcelExport = new AdiDB();
                _adi_ExcelExport.Initialize(m_sServer);
                _adi_ExcelExport.Well = m_sWell;
                _adi_ExcelExport.Run = m_Run.ToString();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void WriteExcelTable(XLSheet sheet, ref int rowIndex, int startCol, AdiDataSet ads, string recordName, string description, bool calculatedFields, bool relaxMode,
                                     List<AdiVarInfo> variables, List<string> titleName, List<string> uintName, List<XLStyle> formatStyle)
        {
            if (ads == null)
            {
                ads = new AdiDataSet(_adi_ExcelExport, recordName, description,
                    AdiDataSet.OpenMode.Read | AdiDataSet.OpenMode.Shared, calculatedFields, relaxMode);
                ads.Well = _adi_ExcelExport.Well;
                ads.Run = _adi_ExcelExport.Run;
                ads.RealTimeMode = false;
            }
            ads.BagDataMode = false;
            ads.AddVariables(variables);
            // read data from database and write data into excel file 
            if (ads.Open())
            {
                int count = 0;
                //Write column title
                List<string> columnName = new List<string>();
                for (int i = 0; i < ads.VariableList.Count; i++)
                {
                    if (titleName != null && i < titleName.Count && String.IsNullOrEmpty(titleName[i]) == false)
                    {
                        columnName.Add(titleName[i]);
                    }
                    else
                    {
                        columnName.Add(ads.VariableList[i].CurveLabel);
                    }

                }

                WriteExcelTableData(sheet, headerStyle, rowIndex, startCol, columnName, null);
                //Write unit of column
                rowIndex++;
                List<string> columnUnit = new List<string>();
                Sperry.Reports.Utils.ShortNameConversion snc = new Sperry.Reports.Utils.ShortNameConversion();
                for (int i = 0; i < ads.VariableList.Count; i++)
                {
                    if (uintName != null && i < uintName.Count && String.IsNullOrEmpty(uintName[i]) == false)
                    {
                        columnUnit.Add("(" + snc.ConvertShortName(uintName[i]) + ")");
                    }
                    else if (ads.VariableList[i].UnitOptionShortName.Trim() != "")
                    {
                        columnUnit.Add("(" + snc.ConvertShortName(ads.VariableList[i].UnitOptionShortName) + ")");
                    }
                    else
                    {
                        columnUnit.Add("");
                    }
                }
                WriteExcelTableData(sheet, headerStyle, rowIndex, startCol, columnUnit, null);

                List<string> data = null;
                while (ads.Read(10, ref count) && count > 0)
                {
                    for (int i = 0; i < count; i++)
                    {
                        data = GetDataFromDataset(ads, i);
                        WriteExcelTableData(sheet, contentStyle[0], ++rowIndex, startCol, data, formatStyle);
                    }
                }
                ads.Close();
            }
        }

        private void WriteExcelBagData(XLSheet sheet, List<BagDataInformation> bagdata)
        {
            foreach (BagDataInformation data in bagdata)
            {
                sheet[data.RowIndex, data.ColIndex].SetValue(data.Para.DisplayName, infoNameStyle);
                if (data.Style != null)
                {
                    if (data.Style.Format.Equals("DD-MMM-YYYY"))
                    {
                        DateTime date;
                        if (DateTime.TryParse(data.Para.Value, out date) == true)
                        {
                            sheet[data.RowIndex, data.ColIndex + 1].SetValue(date, data.Style);
                        }
                        else
                        {
                            sheet[data.RowIndex, data.ColIndex + 1].SetValue(data.Para.Value, leftStyle[0]);
                        }

                    }
                    else
                    {
                        float result;
                        if (float.TryParse(data.Para.Value, out result) == true)
                        {
                            sheet[data.RowIndex, data.ColIndex + 1].SetValue(result, data.Style);
                        }
                        else
                        {
                            sheet[data.RowIndex, data.ColIndex + 1].SetValue(data.Para.Value, leftStyle[0]);
                        }
                    }
                }
                else
                {
                    sheet[data.RowIndex, data.ColIndex + 1].SetValue(data.Para.Value, leftStyle[0]);
                }
            }
        }

        private class BagDataInformation
        {
            public Parameter Para;
            public int RowIndex;
            public int ColIndex;
            public XLStyle Style;

            public BagDataInformation(Parameter para, int rowIndex, int colIndex, XLStyle style)
            {
                this.Para = para;
                this.RowIndex = rowIndex;
                this.ColIndex = colIndex;
                this.Style = style;
            }
        }

        private void ExportWellInfo(XLSheet sheetWellInfo)
        {
            #region ** Excel Print Setup **
            sheetWellInfo.PrintSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            sheetWellInfo.PrintSettings.MarginLeft = 0.85;
            sheetWellInfo.PrintSettings.MarginRight = 0.8;
            sheetWellInfo.PrintSettings.MarginTop = 0.55;
            sheetWellInfo.PrintSettings.MarginBottom = 0.55;
            sheetWellInfo.PrintSettings.Landscape = true;
            sheetWellInfo.PrintSettings.FitPagesAcross = 1;

            sheetWellInfo.PrintSettings.Header = "&L&B  Well Information from MaxBHA&R&BPowered by INSITE    ";
            sheetWellInfo.PrintSettings.Footer = "&L&B  Halliburton Sperry Drilling&R&BPage &P    ";
            #endregion

            #region ** Excel format and header **
            sheetWellInfo[0, 0].Value = "Well Information";
            sheetWellInfo.MergedCells.Add(new XLCellRange(0, 0, 0, 10));
            sheetWellInfo[0, 0].Style = titleStyle;
            int[] widthArray = new int[] { 120, 230, 80, 80, 100, 80, 80, 100, 80, 80, 150 };
            SetExcelColumnWidth(sheetWellInfo, widthArray);
            #endregion **

            int rowIndex = 2;
            List<Parameter> parameters = new List<Parameter>();
            parameters.Add(new Parameter("Customer Name:", "Customer Name", AdiVariable.VariableType.VT_STRING));
            parameters.Add(new Parameter("Field Name:", "Field Name", AdiVariable.VariableType.VT_STRING));
            parameters.Add(new Parameter("Job Number:", "Job Number", AdiVariable.VariableType.VT_STRING));
            parameters.Add(new Parameter("Lease Name:", "Lease Name", AdiVariable.VariableType.VT_STRING));
            parameters.Add(new Parameter("Rig Name:", "Rig Name", AdiVariable.VariableType.VT_STRING));
            parameters.Add(new Parameter("Well Name:", "Well Name", AdiVariable.VariableType.VT_STRING));

            AdiDB adiDb = new AdiDB();
            adiDb.Initialize(m_sServer);
            adiDb.Well = m_sWell;
            adiDb.Run = "Well Based";

            AdiDataSet adiDS = new AdiDataSet(adiDb, "Well Info", "", AdiRecord.OpenMode.Read);
            adiDS.BagDataMode = true;
            adiDS.Well = adiDb.Well;
            adiDS.Run = adiDb.Run;
            adiDS.RealTimeMode = false;

            if (adiDS.Open())
            {
                object obj = null;
                for (int i = parameters.Count - 1; i >= 0; i--)
                {
                    if (adiDS.ReadBagData(ref obj, parameters[i].SavedName, parameters[i].VariableType, null))
                    {
                        parameters[i].Value = obj.ToString();
                    }
                    else
                    {
                        parameters.RemoveAt(i);
                    }
                }
            }

            List<BagDataInformation> bagdatas = new List<BagDataInformation>();
            int colIndex = 0;
            int col2 = 9;
            foreach (Parameter para in parameters)
            {
                bagdatas.Add(new BagDataInformation(para, rowIndex, colIndex, null));
                if (colIndex == 0)
                {
                    colIndex = col2;
                }
                else
                {
                    colIndex = 0;
                    rowIndex++;
                }
            }
            if (colIndex == col2)
            {
                rowIndex++;
            }
            WriteExcelBagData(sheetWellInfo, bagdatas);

            //Read drillstring information
            //TODO: xiaobin need to add exportation of export data according user 's selection
            bagdatas.Clear();
            parameters.Clear();
            parameters.Add(new Parameter("Run#:", "DataSource Name", AdiVariable.VariableType.VT_STRING));
            parameters.Add(new Parameter("Drillstring:", "Description", AdiVariable.VariableType.VT_STRING));
            parameters.Add(new Parameter("Date:", "Time & Date", AdiVariable.VariableType.VT_NONE));
            string record = "MaxBHA Geometry";
            FillBagData(bagdatas, parameters, record, m_sDescription, false, ref rowIndex, 0, 3, 6);
            foreach (BagDataInformation bg in bagdatas)
            {
                if (bg.Para.SavedName == "Time & Date")
                {
                    //bg.FormatString = "DD-MMM-YYYY";
                    bg.Style = leftStyle[1];
                }
            }
            WriteExcelBagData(sheetWellInfo, bagdatas);

            //record data
            //Set the variables' information, include order of the column in Excel
            List<AdiVarInfo> variables = new List<AdiVarInfo>();
            List<XLStyle> formatStyle = new List<XLStyle>();
            List<string> titleName = new List<string>();
            List<string> unitName = new List<string>();




            variables.Add(new AdiVarInfo("Item", null, AdiVariable.VariableType.VT_SHORT));
            formatStyle.Add(contentStyle[1]);
            titleName.Add("Item");
            unitName.Add("#");

            variables.Add(new AdiVarInfo("Component", null, AdiVariable.VariableType.VT_STRING));
            formatStyle.Add(null);
            titleName.Add("Description");
            unitName.Add(null);

            variables.Add(new AdiVarInfo("OD", GetUnitName("Pipe diameter"), AdiVariable.VariableType.VT_DOUBLE));
            formatStyle.Add(contentStyle[4]);
            titleName.Add("");
            unitName.Add(null);

            variables.Add(new AdiVarInfo("ID", GetUnitName("Pipe diameter"), AdiVariable.VariableType.VT_DOUBLE));
            formatStyle.Add(contentStyle[4]);
            titleName.Add("");
            unitName.Add(null);

            variables.Add(new AdiVarInfo("Stiffness ID", GetUnitName("Pipe diameter"), AdiVariable.VariableType.VT_DOUBLE));
            formatStyle.Add(contentStyle[4]);
            titleName.Add("Stiff ID");
            unitName.Add(null);

            variables.Add(new AdiVarInfo("Gauge Length", GetUnitName("Pipe diameter"), AdiVariable.VariableType.VT_DOUBLE));
            formatStyle.Add(contentStyle[4]);
            titleName.Add("Gauge");
            unitName.Add(null);

            variables.Add(new AdiVarInfo("Weight", GetUnitName("Nom pipe weight"), AdiVariable.VariableType.VT_DOUBLE));
            formatStyle.Add(contentStyle[3]);
            titleName.Add("");
            unitName.Add(null);

            variables.Add(new AdiVarInfo("Top Connection", null, AdiVariable.VariableType.VT_DOUBLE));
            formatStyle.Add(contentStyle[0]);
            titleName.Add("");
            unitName.Add(null);

            variables.Add(new AdiVarInfo("Length", GetUnitName("Length"), AdiVariable.VariableType.VT_DOUBLE));
            formatStyle.Add(contentStyle[3]);
            titleName.Add("");
            unitName.Add(null);

            variables.Add(new AdiVarInfo("Depth", GetUnitName("Depth"), AdiVariable.VariableType.VT_DOUBLE));
            formatStyle.Add(contentStyle[3]);
            titleName.Add("Total");
            unitName.Add(null);

            variables.Add(new AdiVarInfo("Position", GetUnitName("Depth"), AdiVariable.VariableType.VT_DOUBLE));
            formatStyle.Add(contentStyle[3]);
            titleName.Add("Location");
            unitName.Add(null);

            rowIndex++;

            WriteExcelTable(sheetWellInfo, ref rowIndex, 0, null, record, m_sDescription, true, true, variables, titleName, unitName, formatStyle);
        }
        private void ExportCommonParameters(XLSheet sheet, ref int rowIndex, string description)
        {
            List<Parameter> parameters = new List<Parameter>();
            //Operation Parameters
            sheet[rowIndex, 0].Value = "Operation Parameters";
            sheet[rowIndex, 0].Style = titleStyle2;
            rowIndex++;
            parameters.Add(new Parameter("Inclination(" + GetUnitName("Hole angle") + "):",
                        "Inclination", AdiVariable.VariableType.VT_DOUBLE));
            parameters.Add(new Parameter("DLS(" + GetUnitName("Dogleg severity") + "):",
                        "DogLeg Severity", AdiVariable.VariableType.VT_DOUBLE));
            parameters.Add(new Parameter("Mud Wt.(" + GetUnitName("Mud density") + "):",
                        "Mud Weight", AdiVariable.VariableType.VT_DOUBLE));
            parameters.Add(new Parameter("Form.Index:", "Formation Index", AdiVariable.VariableType.VT_DOUBLE));
            List<BagDataInformation> bagdatas = new List<BagDataInformation>();
            FillBagData(bagdatas, parameters, "MaxBHA Geometry", description, false, ref rowIndex, 0, 2, 4, 6);
            foreach (BagDataInformation bg in bagdatas)
            {
                //bg.FormatString = "0.0#";
                bg.Style = leftStyle[5];
            }
            WriteExcelBagData(sheet, bagdatas);

            //Hole Geometry
            rowIndex++;
            sheet[rowIndex, 0].Value = "Hole Geometry";
            sheet[rowIndex, 0].Style = titleStyle2;
            rowIndex++;
            bagdatas.Clear();
            int count = 0;
            for (int i = 1; i <= 5; i++)
            {
                count = bagdatas.Count;
                parameters.Clear();
                parameters.Add(new Parameter("Hole Depth " + i + "(" + GetUnitName("Depth") + "):",
                    "Hole Depth" + i, AdiVariable.VariableType.VT_DOUBLE, "Depth"));
                parameters.Add(new Parameter("Hole Size " + i + "(" + GetUnitName("Bit diameter") + "):",
                    "Hole Diameter" + i, AdiVariable.VariableType.VT_DOUBLE));
                parameters.Add(new Parameter("WOB " + i + "(" + GetUnitName("Hook weights") + "):",
                    "Hole MudWeight" + i, AdiVariable.VariableType.VT_DOUBLE));
                FillBagData(bagdatas, parameters, "MaxBHA Geometry", description, false, ref rowIndex, 0, 2, 4);

                if (count == bagdatas.Count)
                {
                    break;
                }
            }

            foreach (BagDataInformation bg in bagdatas)
            {
                //bg.FormatString = "0.00";
                bg.Style = leftStyle[5];
            }
            WriteExcelBagData(sheet, bagdatas);

            //Tool Information
            rowIndex++;
            sheet[rowIndex, 0].Value = "Tool Information";
            sheet[rowIndex, 0].Style = titleStyle2;
            rowIndex++;
            bagdatas.Clear();
            parameters.Clear();
            parameters.Add(new Parameter("Tool Type Desc:", "Tool Type Desc"));
            FillBagData(bagdatas, parameters, "MaxBHA Geometry", description, true, ref rowIndex, 0, 2);
            WriteExcelBagData(sheet, bagdatas);
        }
        private void ExportSurvey(XLSheet sheetCalculationl, string description)
        {
            #region ** Excel Print Setup **
            sheetCalculationl.PrintSettings.PaperKind = System.Drawing.Printing.PaperKind.A4;
            sheetCalculationl.PrintSettings.MarginLeft = 0.85;
            sheetCalculationl.PrintSettings.MarginRight = 0.8;
            sheetCalculationl.PrintSettings.MarginTop = 0.55;
            sheetCalculationl.PrintSettings.MarginBottom = 0.55;
            sheetCalculationl.PrintSettings.Landscape = true;
            sheetCalculationl.PrintSettings.FitPagesAcross = 1;

            sheetCalculationl.PrintSettings.Header = "&L&B  Survey Correction from MaxBHA&R&BPowered by INSITE    ";
            sheetCalculationl.PrintSettings.Footer = "&L&B  Halliburton Sperry Drilling&R&BPage &P    ";
            #endregion

            int rowIndex;
            //set title of sheet
            rowIndex = 0;
            sheetCalculationl[rowIndex, 0].Value = "Survey Correction of MaxBHA";
            sheetCalculationl.MergedCells.Add(new XLCellRange(0, 0, 0, 11));
            sheetCalculationl[rowIndex, 0].Style = titleStyle;

            //set column width
            int[] widthArray = new int[] { 130, 130, 130, 100, 130, 120, 100, 100, 100, 100, 100, 100 };
            SetExcelColumnWidth(sheetCalculationl, widthArray);

            //exporty bag data
            rowIndex = 2;
            //Operation parameters, Hole Geometry, Tool information
            ExportCommonParameters(sheetCalculationl, ref rowIndex, description);

            ExportSurveyResults(sheetCalculationl, "MaxBHA Survey", description, ref rowIndex);

            if (rbDualSurvey.Checked)
            {
                rowIndex++;

                ExportSurveyResults(sheetCalculationl, "MaxBHA Survey 2", description, ref rowIndex);
            }
        }

        private void ExportSurveyResults(XLSheet sheetCalculationl, string record, string description, ref int rowIndex)
        {
            //Parameters
            rowIndex++;
            sheetCalculationl[rowIndex, 0].Value = "Parameters";
            sheetCalculationl[rowIndex, 0].Style = titleStyle2;
            rowIndex++;
            List<Parameter> parameters = new List<Parameter>();
            List<BagDataInformation> bagdatas = new List<BagDataInformation>();
            parameters.Add(new Parameter("Survey Desc In:", "Survey Desc"));
            parameters.Add(new Parameter("Survey Desc Out:", "Survey Desc Out"));
            parameters.Add(new Parameter("Start Depth(" + GetUnitName("Depth") + "):",
                "Start Depth", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            parameters.Add(new Parameter("End Depth(" + GetUnitName("Depth") + "):",
                "End Depth", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            parameters.Add(new Parameter("Svy to Bit(" + GetUnitName("Depth") + "):",
                "Svy to Bit", AdiVariable.VariableType.VT_DOUBLE, "Depth"));
            FillBagData(bagdatas, parameters, record, description, false, ref rowIndex, 0, 2, 4);
            foreach (BagDataInformation bg in bagdatas)
            {
                if (bg.Para.SavedName == "Start Depth" ||
                    bg.Para.SavedName == "End Depth" ||
                    bg.Para.SavedName == "Svy to Bit")
                {
                    //bg.FormatString = "0.0";
                    bg.Style = leftStyle[3];
                }
            }
            WriteExcelBagData(sheetCalculationl, bagdatas);

            //Result
            rowIndex++;
            sheetCalculationl[rowIndex, 0].Value = "Result";
            sheetCalculationl[rowIndex, 0].Style = titleStyle2;
            //export record data
            List<AdiVarInfo> variables = new List<AdiVarInfo>();
            List<string> titleName = new List<string>();
            List<string> unitName = new List<string>();
            List<XLStyle> formatStyle = new List<XLStyle>();

            variables.Add(new AdiVarInfo("Depth", GetUnitName("Depth"), AdiVariable.VariableType.VT_DOUBLE));
            titleName.Add("");
            unitName.Add("");
            formatStyle.Add(contentStyle[3]);
            variables.Add(new AdiVarInfo("Inclination", GetUnitName("Hole angle"), AdiVariable.VariableType.VT_DOUBLE));
            titleName.Add("");
            unitName.Add("");
            formatStyle.Add(contentStyle[3]);
            variables.Add(new AdiVarInfo("Azimuth", GetUnitName("Hole angle"), AdiVariable.VariableType.VT_DOUBLE));
            titleName.Add("");
            unitName.Add("");
            formatStyle.Add(contentStyle[3]);
            variables.Add(new AdiVarInfo("Corrected Inc", GetUnitName("Hole angle"), AdiVariable.VariableType.VT_DOUBLE));
            titleName.Add("Corrected Inclination");
            unitName.Add("");
            formatStyle.Add(null);
            variables.Add(new AdiVarInfo("Delta Inc", GetUnitName("Hole angle"), AdiVariable.VariableType.VT_DOUBLE));
            titleName.Add("Delta Inclination");
            unitName.Add("");
            formatStyle.Add(null);

            if (IsGeoPilot)
            {
                variables.Add(new AdiVarInfo("Parameter 1", "", AdiVariable.VariableType.VT_STRING));
                titleName.Add("GP Deflection");
                unitName.Add(GetUnitName("Percent"));
                formatStyle.Add(null);
                variables.Add(new AdiVarInfo("Parameter 2", "", AdiVariable.VariableType.VT_STRING));
                titleName.Add("GP Toolface");
                unitName.Add(GetUnitName("Percent"));
                formatStyle.Add(null);
            }
            else if (IsMotor || IsRotary || IsEZPilot)
            {
                variables.Add(new AdiVarInfo("Parameter 6", "", AdiVariable.VariableType.VT_STRING));
                titleName.Add("Toolface");
                unitName.Add(GetUnitName("Percent"));
                formatStyle.Add(null);
            }
            variables.Add(new AdiVarInfo("Parameter 3", "", AdiVariable.VariableType.VT_STRING));
            titleName.Add("DLS");
            unitName.Add(GetUnitName("Dogleg severity"));
            formatStyle.Add(null);

            rowIndex++;

            WriteExcelTable(sheetCalculationl, ref rowIndex, 0, null, record, description, true, true, variables, titleName, unitName, formatStyle);
        
        }

        private void FillBagData(List<BagDataInformation> bagdatas, List<Parameter> parameters,
                                string record, string description, bool isToolPara,
                                ref int rowIndex, int colIndex)
        {
            parameters = ReadParametersFromInSite(record, parameters, description, isToolPara);
            foreach (Parameter para in parameters)
            {
                bagdatas.Add(new BagDataInformation(para, rowIndex, colIndex, null));
                rowIndex++;
            }
        }

        private void FillBagData(List<BagDataInformation> bagdatas, List<Parameter> parameters,
                                string record, string description, bool isToolPara,
                                ref int rowIndex, int col0, int col1)
        {
            parameters = ReadParametersFromInSite(record, parameters, description, isToolPara);
            int colIndex = col0;
            foreach (Parameter para in parameters)
            {
                bagdatas.Add(new BagDataInformation(para, rowIndex, colIndex, null));
                if (colIndex == col0)
                {
                    colIndex = col1;
                }
                else
                {
                    colIndex = col0;
                    rowIndex++;
                }
            }
            if (colIndex != col0)
            {
                rowIndex++;
            }
        }

        private void FillBagData(List<BagDataInformation> bagdatas, List<Parameter> parameters,
                                string record, string description, bool isToolPara,
                                ref int rowIndex, int col0, int col1, int col2)
        {
            parameters = ReadParametersFromInSite(record, parameters, description, isToolPara);
            int colIndex = col0;
            foreach (Parameter para in parameters)
            {
                bagdatas.Add(new BagDataInformation(para, rowIndex, colIndex, null));
                if (colIndex == col0)
                {
                    colIndex = col1;
                }
                else if (colIndex == col1)
                {
                    colIndex = col2;
                }
                else
                {
                    colIndex = col0;
                    rowIndex++;
                }
            }
            if (colIndex != col0)
            {
                rowIndex++;
            }
        }

        private void FillBagData(List<BagDataInformation> bagdatas, List<Parameter> parameters,
                               string record, string description, bool isToolPara,
                               ref int rowIndex, int col0, int col1, int col2, int col3)
        {
            parameters = ReadParametersFromInSite(record, parameters, description, isToolPara);
            int colIndex = col0;
            foreach (Parameter para in parameters)
            {
                bagdatas.Add(new BagDataInformation(para, rowIndex, colIndex, null));
                if (colIndex == col0)
                {
                    colIndex = col1;
                }
                else if (colIndex == col1)
                {
                    colIndex = col2;
                }
                else if (colIndex == col2)
                {
                    colIndex = col3;
                }
                else
                {
                    colIndex = col0;
                    rowIndex++;
                }
            }
            if (colIndex != col0)
            {
                rowIndex++;
            }
        }
        #endregion
    }
}
