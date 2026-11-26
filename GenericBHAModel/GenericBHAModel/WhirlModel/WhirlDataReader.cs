using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace GenericBHAModel
{
    internal class WhirlDataReader : IDisposable
    {
        private Hashtable m_nodeTable = new Hashtable();
        public List<CriticalRpm> m_varryRPM = new List<CriticalRpm>();
        private string m_directory;

        public WhirlDataReader(string whirlDirectory)
        {
            m_directory = whirlDirectory;
        }

        public void Dispose()
        {
            m_varryRPM.Clear();
            m_nodeTable.Clear();
        }

        public List<CriticalRpm> Read(out string output1, out string output2)
        {
            output1 = ReadOutOne();
            output2 = ReadOutTwo();

            foreach (CriticalRpm nRpm in m_varryRPM)
            {
                //	Console.WriteLine("{0:D}   freq : {1:F}",nRpm.m_Item,nRpm.Frequency);
                foreach (WhirlNode n1 in nRpm.Nodes)
                {
                    if (m_nodeTable.ContainsKey(n1.NodeIndex))
                    {
                        WhirlNode tmp = m_nodeTable[n1.NodeIndex] as WhirlNode;
                        n1.Depth = tmp.Depth;
                        n1.HasStabilizer = tmp.HasStabilizer;
                        n1.Clearance = tmp.Clearance;
                    }
                }
            }

            List<CriticalRpm> list = new List<CriticalRpm>();
            foreach (CriticalRpm rpm in m_varryRPM)
                list.Add(rpm);

            return list;
        }

        private string ReadOutTwo()
        {
            StringBuilder sb = new StringBuilder();
            List<string> datalines = new List<string>();
            try
            {
                ProcessFile("WhirlOutput2.txt", datalines);
                foreach (string line in datalines)
                    sb.AppendLine(line);

                int start = -1;
                bool bfound1 = false;
                bool bfound2 = false;

                for (int i = 0; i < datalines.Count; i++)
                {
                    string data = datalines[i] as string;

                    if (bfound1 == false)
                    {
                        if (data.IndexOf("node") > -1)
                            bfound1 = true;
                    }
                    else
                    {
                        if (data.IndexOf("#") > -1)
                        {
                            bfound2 = true;
                            start = i + 1;
                            break;
                        }
                        else
                        {
                            bfound1 = false;
                        }
                    }
                }

                //////////////
                if (bfound1 && bfound2)
                {
                    List<WhirlNode> nodes = new List<WhirlNode>();
                    ExtractDataNodesFile2(start, datalines, nodes);

                    m_nodeTable.Clear();
                    foreach (WhirlNode n1 in nodes)
                    {
                        m_nodeTable.Add(n1.NodeIndex, n1);
                    }
                }
            }
            catch (Exception)
            {

            }
            finally
            {
                datalines.Clear();
            }

            return sb.ToString();
        }

        private bool ExtractDataNodesFile2(int start, List<string> datalines, List<WhirlNode> vDispl)
        {
            bool status = false;

            for (int i = start; i < datalines.Count; i++)
            {
                bool bIsData = false;
                WhirlNode node = new WhirlNode();

                string data = datalines[i] as string;
                data = data.Trim();
                start++;
                if (data.IndexOf("natural") > -1) break;

                if (data.Length > 0)
                {
                    List<string> split = new List<string>();
                    ParseLineToStrings(data, split);
                    for (int x = 0; x < split.Count; x++)
                    {
                        try
                        {

                            switch (x)
                            {
                                case 0:
                                    node.NodeIndex = GetValue<int>(split[x]);
                                    bIsData = true;
                                    break;
                                case 2:
                                    node.Depth = GetValue<double>(split[x]);
                                    break;
                                case 3:
                                    node.Clearance = GetValue<double>(split[x]);
                                    break;

                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                            bIsData = false;
                        }
                    }//	end for x

                    if (bIsData == true)
                    {
                        if (data.IndexOf("s") > -1)
                            node.HasStabilizer = true;
                        vDispl.Add(node);
                    }
                }
            }//

            return status;
        }

        private T GetValue<T>(string val)
        {
            var value = default(T);

            if (typeof(T) == typeof(double))
            {
                double doubleVal;

                if (!double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out doubleVal))
                {
                    throw new ArgumentException(val);
                }
                value = (T)Convert.ChangeType(doubleVal, typeof(T));
            }
            else if (typeof(T) == typeof(int))
            {
                int intVal;
                if (!int.TryParse(val, out intVal))
                {
                    throw new ArgumentException(val);
                }
                value = (T)Convert.ChangeType(intVal, typeof(T));
            }
            else
            {
                throw new ArgumentException(val);
            }

            return value;

        }
        private string ReadOutOne()
        {
            m_varryRPM = new List<CriticalRpm>();

            StringBuilder sb = new StringBuilder();
            List<string> datalines = new List<string>();
            try
            {
                ProcessFile("WhirlOutput1.txt", datalines);
                foreach (string line in datalines)
                    sb.AppendLine(line);

                //Find start if node data
                int start = -1;
                for (int i = 0; i < datalines.Count; i++)
                {
                    string data = datalines[i] as string;

                    if (data.IndexOf("Input file for WHIRL") > -1)
                    {
                        start = i;
                        break;
                    }
                }

                if (start > -1)  // node data found continue
                {
                    CriticalRpm rpmPrevious = null;

                    start++;
                    int item = 1;
                    do
                    {
                        bool bRetreiveData = false;

                        CriticalRpm rpm = new CriticalRpm();


                        for (int i = start; i < datalines.Count; i++)
                        {
                            string data = datalines[i] as string;
                            data = data.Trim();

                            if (FindStartIndex(i, item, data, rpm, ref start) == true)
                            {
                                bRetreiveData = true;
                                break;
                            }

                        }
                        if (bRetreiveData)
                        {
                            start++;
                            rpm.Nodes = new List<WhirlNode>();

                            // Read node columns
                            if (ExtractDataNodesFile1(ref start, datalines, rpm.Nodes) == false)
                                break;
                            else
                            {
                                if (rpmPrevious != null)
                                {
                                    if ((rpmPrevious.Item == rpm.Item - 1) &&
                                       (Math.Abs(rpmPrevious.Frequency - rpm.Frequency) < 0.00001))
                                    {
                                        m_varryRPM.Add(rpm);
                                    }
                                }
                            }

                        }
                        rpmPrevious = rpm;
                        item++;
                    } while (start < datalines.Count - 1);
                }
            }
            catch (Exception)
            {
            }
            finally
            {
                datalines.Clear();
            }

            return sb.ToString();
        }

        private bool FindStartIndex(int i, int item, string data, CriticalRpm rpm, ref int start)
        {
            bool status = false;

            data = data.Trim();
            int Apos = data.IndexOf(item.ToString());
            if (Apos > -1)
            {
                int Bpos = data.IndexOf(" ", Apos);


                string Line1 = data.Substring(Apos, (Bpos - Apos));
                int d1 = int.Parse(Line1);
                if (item == d1)
                {
                    rpm.Item = d1;

                    int NextIndex = Apos + (Bpos - Apos);
                    string Line2 = data.Substring(NextIndex).Trim();
                    rpm.Frequency = double.Parse(Line2, CultureInfo.InvariantCulture);

                    start = i;
                    status = true;
                }
            }
            return status;
        }

        private bool ExtractDataNodesFile1(ref int start, List<string> datalines, List<WhirlNode> vDispl)
        {

            bool status = false;
            bool bfoundData = false;

            int inc = 0;

            for (int i = start; i < datalines.Count; i++)
            {

                WhirlNode node = new WhirlNode();

                string data = datalines[i] as string;
                data = data.Trim();
                start++;

                if (data.Length > 0)
                {
                    bfoundData = true;
                    node.NodeIndex = inc + 1;
                    inc++;

                    status = true;
                    List<string> split = new List<string>();
                    ParseLineToStrings(data, split);
                    for (int x = 0; x < split.Count; x++)
                    {
                        try
                        {
                            double Dvalue = double.Parse(split[x] as string, CultureInfo.InvariantCulture);

                            switch (x)
                            {
                                case 0:
                                    node.XDisplacement = Dvalue;
                                    break;
                                case 1:
                                    node.YDisplacement = Dvalue;
                                    break;
                            }

                        }
                        catch (Exception ex)
                        {
                            status = false;
                            Console.WriteLine(ex.Message);
                        }
                    }
                    vDispl.Add(node);
                }
                else
                {
                    if (bfoundData) break;
                }
            }//
            return status;
        }

        private bool ProcessFile(string FileName, List<string> datalines)
        {
            string szTemplate = "";
            bool status = false;
            try
            {
                string fileName = m_directory + @"\" + FileName;
                FileStream fs = new FileStream(fileName, FileMode.Open);

                StreamReader txtReader = new StreamReader(fs);

                while ((szTemplate = txtReader.ReadLine()) != null)
                {
                    datalines.Add(szTemplate);
                }

                txtReader.Close();
                fs.Close();
                status = true;
            }
            catch (Exception ex)
            {
                status = false;
                //	Globals.AddMessage("Failed to Created  " + FileName);	
                Console.WriteLine("Globals.ReadXMLTemplate - " + ex.ToString());
            }
            return status;
        }


        private void ParseLineToStrings(string data, List<string> split)
        {
            int position = 0;

            char[] sect = data.ToCharArray();

            do
            {
                int first = -1;
                int second = -1;

                for (int j = position; j < sect.Length; j++)
                {
                    byte hex = (byte)sect[j];
                    if (hex == 0x20)
                        continue;
                    else
                    {
                        first = j;
                        break;
                    }
                }
                if (first > -1)
                {
                    for (int j = first + 1; j < sect.Length; j++)
                    {
                        byte hex = (byte)sect[j];
                        if (hex == 0x20)
                        {
                            second = j - 1;
                            break;
                        }
                        else
                        {
                            continue;
                        }
                    }
                    if (second == -1) second = sect.Length - 1;
                    if (second > -1)
                    {
                        try
                        {
                            split.Add(data.Substring(first, (second - first) + 1).Trim());

                            position = second + 1;

                        }
                        catch (Exception ex)
                        {
                            //	status = false;
                            Console.WriteLine(ex.Message);
                            break;

                        }

                    }
                }
            } while (position < sect.Length);
        }
    }
}
