using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;
using System.Globalization;
using Newtonsoft.Json;
using GenericBHAModel.DDE;

namespace GenericBHAModel
{
    internal class WhirlCalcScma
    {
        public double TangentDist { get; set; }
        public double RpmLimit { get; set; }

        public WhirlCalcScma()
        {
            RpmLimit = 500;							//Default
        }

        // SCMA (whirl critical-RPM) analysis is a separate feature from sag correction and is not
        // wired to the in-process solver here; these return "no solution".
        public bool CalcWhirlCriticalRPMs(ScmaGeometry geometry)
        {
            CriticalRpms = null;
            return false;
        }

        public List<double> GetModeShape(int mode)
        {
            return null;
        }


        public List<double[]> CriticalRpms { get; private set; }


        public List<double[]> GetRpmData()
        {
            //Will change to use SCMA web API By Min

            return CriticalRpms;

            //Dummy example for now
            //var rpms = new List<double[]>();
            //rpms.Add(new double[] { 38, 117, 185, 250, 299, 386 });
            //rpms.Add(new double[] { 15, 111, 225, 345 });
            //rpms.Add(new double[] { 65, 170, 257, 398 });
            //return rpms;
        }
    }

    public class ScmaGeometry
    {
        public double[,] Geometry { get; set; }
        public double[,] Contacts { get; set; }
        public double RpmLimit { get; set; }

        public int CalculateMarssIndex(double motorPos)
        {
            int index = -1;
            if (Geometry != null && motorPos > 0)
            {
                var num = Geometry.GetLength(0);
                for (int i = 0; i < num - 1; i++)
                {
                    if (motorPos > Geometry[i + 1, 0])
                    {
                        index = i;
                        break;
                    }
                }
            }

            return index;
        }
    }

}
