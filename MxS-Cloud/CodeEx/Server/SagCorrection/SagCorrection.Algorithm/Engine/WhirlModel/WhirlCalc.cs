using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;
using System.Globalization;

namespace GenericBHAModel
{
    internal class WhirlCalc
    {
        public const string InputFileName = "inputs.txt";
        public const string OutputFileName1 = "WhirlOutput1.txt";
        public const string OutputFileName2 = "WhirlOutput2.txt";

        public string inputs = "";
        public string output1 = "";
        public string output2 = "";

        public string whirlDir;
        public double tangentDist;
        public double Rpm;

        [DllImport("Whirl.dll", EntryPoint = "Whirl", SetLastError = true, CharSet = CharSet.Unicode, ExactSpelling = true,
             CallingConvention = CallingConvention.StdCall)]
        public static extern int Whirl(byte[] inputFile, byte[] outputFile1, byte[] outputFile2);

        public WhirlCalc()
        {
            whirlDir = GetWhirlDirectory();
            Rpm = 500;							//Default
        }

        public bool CalcWhirlSinglePoint()
        {
            try
            {
                CalcWhirlCriticalRPMs();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool CalcWhirlSensitivity()
        {
            try
            {
                CalcWhirlCriticalRPMs();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void DeleteWhirlFiles()
        {
            try
            {
                if (Directory.Exists(whirlDir))
                    Directory.Delete(whirlDir, true);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void StringToByte(string inputString, ref byte[] byteArray)
        {
            int numChars = inputString.Length;

            if (numChars > 100)
                numChars = 100;

            for (int i = 0; i < numChars; i++)
            {
                byteArray[i] = Convert.ToByte(inputString[i], CultureInfo.InvariantCulture);
            }
        }

        public static string GetWhirlDirectory()
        {
            return Path.GetTempPath() + @"Whirl";
        }
        public static bool GetRegistryDirectory(string key, ref string DirName)
        {
            bool res = false;

            try
            {
                RegistryKey regKey = Registry.LocalMachine;
                regKey = regKey.OpenSubKey("Software\\IDAS");

                if (regKey != null)
                {
                    object obj = regKey.GetValue(key);
                    if (obj != null)
                    {
                        DirName = obj.ToString();
                        res = true;
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return res;
        }

        public void CalcWhirlCriticalRPMs()
        {
            inputs = "";
            output1 = "";
            output2 = "";

            string strInput = whirlDir + @"\" + WhirlCalc.InputFileName;

            byte[] inputFile = new byte[100];
            byte[] outputFile1 = new byte[100];
            byte[] outputFile2 = new byte[100];

            try
            {
                StringToByte(strInput, ref inputFile);
                if (File.Exists(strInput))
                {
                    strInput = whirlDir + @"\" + WhirlCalc.OutputFileName1;
                    StringToByte(strInput, ref outputFile1);

                    strInput = whirlDir + @"\" + WhirlCalc.OutputFileName2;
                    StringToByte(strInput, ref outputFile2);

                    WhirlCalc.Whirl(inputFile, outputFile1, outputFile2);
                }
                else
                {
                    throw new Exception(string.Format("Could NOT Calculate Critical RPMs \n {0} does not exist!", strInput));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<CriticalRpm> GetRpmData()
        {
            WhirlDataReader parse = new WhirlDataReader(whirlDir);

            List<CriticalRpm> list = parse.Read(out output1, out output2);

            return list;
        }
    }
}
