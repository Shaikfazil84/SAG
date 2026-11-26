using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32;
using System.Globalization;
using System.Net.Http;
using Newtonsoft.Json;
using GenericBHAModel.DDE;

namespace GenericBHAModel
{
    internal class WhirlCalcScma
    {
        private HttpClient _dde;

        public double TangentDist { get; set; }
        public double RpmLimit { get; set; }

        public WhirlCalcScma(HttpClient client)
        {
            RpmLimit = 500;							//Default
            _dde = client;
        }

        
        public bool CalcWhirlCriticalRPMs(ScmaGeometry geometry)
        {
            bool st = true;

            try
            {
                var modelStr = JsonConvert.SerializeObject(geometry);
                var response = _dde.PostAsync("api/ddemodel/scma", new StringContent(
                                modelStr, Encoding.UTF8,
                               "application/json")).Result;

                if (response.IsSuccessStatusCode)
                {
                    var s = response.Content.ReadAsStringAsync().Result;
                    //res = JsonConvert.DeserializeObject<DDEBHAModelResult>(s);
                    CriticalRpms = JsonHandler.Deserialize<List<double[]>>(s);
                }
                else
                {
                    st = false;
                }
            }
            catch (Exception ex)
            {
                st = false;
                Console.WriteLine(ex.Message);
            }

            return st;
        }

        public List<double> GetModeShape(int mode)
        {
            return CallWebApi<List<double>>(_dde, @"api/ddemodel/modeshape", mode);
        }

        private T CallWebApi<T>(HttpClient client, string uri, object parameter)
        {
            var st = default(T);
            try
            {
                var modelStr = Newtonsoft.Json.JsonConvert.SerializeObject(parameter);
                var response = client.PostAsync(uri, new StringContent(
                                modelStr, Encoding.UTF8,
                               "application/json")).Result;

                if (response.IsSuccessStatusCode)
                {
                    st = Newtonsoft.Json.JsonConvert.DeserializeObject<T>(response.Content.ReadAsStringAsync().Result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return st;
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
