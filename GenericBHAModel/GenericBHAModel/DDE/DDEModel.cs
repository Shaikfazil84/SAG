using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace GenericBHAModel.DDE
{
    [Serializable]
    public class DDEModel : IModel, IDisposable
    {
        //const string baseUri = "http://localhost:52130/";

        private HttpClient _dde;// = new HttpClient() { BaseAddress = new Uri(baseUri) };

        //public HttpClient DDEClient

        public DDEBHAModelConfig ModelConfig { get; set; }

        public DDEBHAModelResult ModelResult { get; set; }

        public double RegulusPosition { get; set; }

        private ComplexModel _model { get; }

        public DDEModel()
        {
            ModelConfig = new DDEBHAModelConfig();
            ModelResult = new DDEBHAModelResult();

            //_dde = new HttpClient { BaseAddress = new Uri(baseUri) };

            _model = new ComplexModel();
        }

        public DDEModel(ComplexModel cm)
        {
            _dde = cm.MatClient;

            ModelConfig = new DDEBHAModelConfig();
            ModelResult = new DDEBHAModelResult();

            _model = cm;
        }

        public void LoadModelConfig(string file)
        {
            try
            {
                ModelConfig = DDEBHAModelConfig.DeSerialize(file);

                _model.GeneralModel.holeSizeConfig.Clear();
                _model.GeneralModel.holeSizeConfig.Add(
                    new HoleConfigData
                    {
                        distance = 0,
                        gauge = ModelConfig.HoleSectionSize[0],  //convert to feet
                        wob = ModelConfig.HoleSectionWOB[0] / 4.44822
                    });

                _model.Inclination = ModelConfig.Theta;
                _model.DoglegSeverity = ModelConfig.DLS[0];
                _model.MudWeight = ModelConfig.MudWeight * 7.48;
                _model.GeneralModel.CutoffDistance = ModelConfig.CutoffDistance;
                _model.Reset();
                _model.GetStablizer(0).gauge = ModelConfig.HoleSectionSize[0];

                double pos = 0;
                for (int i = 0; i < ModelConfig.L.Length; i++)
                {
                    _model.AddDrillCollar(pos, ModelConfig.OD[i], ModelConfig.ID[i], ModelConfig.W[i], "Steel", 5760000);

                    if (ModelConfig.StabPos.Contains(i + 1))
                    {
                        _model.AddStablizer(pos + ModelConfig.L[i] / 2, ModelConfig.OD[i], 3, StbType.STAB_Stabilizer);
                    }
                    pos += ModelConfig.L[i];

                    if (i == ModelConfig.L.Length - 1) //Last Collar
                    {
                        _model.AddDrillCollar(pos, ModelConfig.OD[i], ModelConfig.ID[i], ModelConfig.W[i], "Steel", ModelConfig.E[i]);
                    }
                }

                _model.GeneralModel.UpdateBHAItemIndex();
            }
            catch
            {
                Console.WriteLine("Error");
            }
        }

        public double BHALength { get { return ModelResult.WellboreTangent; } }

        public double GetSlope(double d)
        {
            return GetProfile(d, ChartType.E_SLOPE);
        }

        public double GetDeflection(double d)
        {
            return GetProfile(d, ChartType.E_DISP);
        }

        public double GetProfile(double d, ChartType type)
        {
            double s = double.NaN;

            try
            {
                var l = BHALength;
                var bufferSize = ModelResult.Deflection.Length;
                if (l <= 0 || bufferSize <= 0) return double.NaN;

                var index = (int)(d * bufferSize / l);

                if (index >= 0 && index < bufferSize)
                {
                    if (type == ChartType.E_DISP)
                        s = ModelResult.Deflection[index];
                    else if (type == ChartType.E_SLOPE)
                        s = ModelResult.Slope[index] * UnitConv.CONV_RD;
                    else if (type == ChartType.E_MOMENT)
                        s = ModelResult.BendingMoment[index];
                    else if (type == ChartType.E_SHEAR)
                        s = ModelResult.ShearForce[index];
                }
            }
            catch { }

            return s;
        }

        public void GetBHAProfileArray(out double[,] prof)
        {
            prof = null;
            var l = BHALength;
            if (l <= 0) return;

            //int num = ModelResult.Deflection.Length;//(int)Math.Ceiling(l / _model.DepthStep);
            int num = (int)Math.Ceiling(l / _model.DepthStep);
            prof = new double[4, num];


            for (int i = 0; i < num; i ++)
            {
                double d = i * _model.DepthStep;
                var defl = ModelResult.Deflection[(int)(d * ModelResult.Deflection.Length / l)];
                var dc = _model.GetDrillCollarAt(d);

                prof[0, i] = defl + dc.OD / 2;
                prof[1, i] = defl - dc.OD / 2;
                prof[2, i] = defl + dc.ID / 2;
                prof[3, i] = defl - dc.ID / 2;
            }
        }

        public void GetOptionalProfileArray(ChartType type, out double[] prof)
        {
            //var index = 0;
            //var ddeFactor = 1.0;

            //if (type == ChartType.E_DISP) index = 0;
            //else if (type == ChartType.E_SLOPE) index = 1;
            //else if (type == ChartType.E_MOMENT) { index = 2; ddeFactor = 12000.0; }
            //else if (type == ChartType.E_SHEAR) { index = 3; ddeFactor = 1000.0; }

            prof = null;
            var l = BHALength;
            if (l <= 0) return;

            int num = (int)Math.Ceiling(l / _model.DepthStep);
            //int num = ModelResult.Deflection.Length;
            prof = new double[num];
            
            for (int i = 0; i < num; i++)
            {
                double d = i * _model.DepthStep;
                int index = (int)(d * ModelResult.Deflection.Length / l);

                if (type == ChartType.E_DISP)
                {
                    prof[i] = ModelResult.Deflection[index];
                }
                else if (type == ChartType.E_SLOPE)
                {
                    prof[i] = ModelResult.Slope[index];
                }
                else if (type == ChartType.E_MOMENT)
                {
                    prof[i] = ModelResult.BendingMoment[index];
                    //ddeFactor = 12000.0;
                }
                else if (type == ChartType.E_SHEAR)
                {
                    prof[i] = ModelResult.ShearForce[index];
                    //index = 3;
                    //ddeFactor = 1000.0;
                }

                //prof[i] = ModelResult.Eff[index][i] * ddeFactor;
            }
        }

        //public override double GetHoleSize(double distance)
        //{
        //    return ModelConfig.HoleSize;
        //}

        public CalculationResult CalculateForce()
        {
            var st = CalculationResult.Success;

            try
            {
                _model.UpdateDDEModelConfigFromBHAModel(ModelConfig);
                //UpdateDDEModelConfigFromBHAModel();
                //var modelStr = JsonHandler.Serialize(m.ModelConfig);
                var modelStr = JsonConvert.SerializeObject(ModelConfig);
         //       _dde.Timeout = TimeSpan.FromMinutes(5);
#if DEBUG
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmssfff");
                string fileName = $"C:\\Temp\\DDEInput_{timestamp}.json";
                System.IO.File.WriteAllText(fileName, modelStr);
#endif
                var response = _dde.PostAsync("api/ddemodel/force", new StringContent(
                                modelStr, Encoding.UTF8,
                               "application/json")).Result;

                DDEBHAModelResult result = null;
                if (response.IsSuccessStatusCode)//
                {
                    var s = response.Content.ReadAsStringAsync().Result;
                    //res = JsonConvert.DeserializeObject<DDEBHAModelResult>(s);
                    result = JsonHandler.Deserialize<DDEBHAModelResult>(s);

                    ModelResult = result;
                    _model.GeneralModel.BitAngle = result.BitAngle;
                    _model.WellboreTangentDistance = result.WellboreTangent;

                    UpdateDDEModelResult(result);
                }
                else
                {
                    st = CalculationResult.Error;
                }
            }
            catch (Exception ex)
            {
                st = CalculationResult.Error;
                Console.WriteLine(ex.Message);
            }

            return st;
        }

        private void UpdateDDEModelResult(DDEBHAModelResult result)
        {
            var stabilizers = new List<Stabilizer>();
            for (int i = 0; i < _model.NumStab; i++)
            {
                stabilizers.Add(_model.GetStablizer(i));
            }
            var stbArray = stabilizers.ToArray();
            stbArray[0].force = result.BitForce;

            var pseudoStbs = new List<DDECollar>();
            foreach (var sec in result.Sections)
            {
                if (!sec.IsStabilizer) continue;

                double t = sec.Length < 2.0 ? 2.0 : sec.Length;
                //var stab = Array.Find(stbArray, s => s.bitDistance >= sec.Position - 0.5 && s.bitDistance <= sec.Position + sec.Length + 0.5);
                var stab = Array.Find(stbArray, s => Math.Abs(s.bitDistance - sec.Position - sec.Length / 2) < t && Math.Abs(s.gauge - sec.OD) < 0.1);
                //var stab = Array.Find(stbArray, s => Math.Abs(s.bitDistance - sec.Position - sec.Length / 2) < t);
                if (stab != null)
                {
                    stab.force = sec.Force;
                }
                else
                {
                    pseudoStbs.Add(sec);
                }
                
            }

            pseudoStbs.ForEach(s =>
            {
                _model.AddStablizer(s.Position + s.Length, s.OD, 1, StbType.STAB_Pseudo, false, true, s.Force);
            });

            _model.GeneralModel.UpdateBHAItemIndex();
        }

        public CalculationResult CalculateEqRate()
        {
            var st = CalculationResult.Success;

            try
            {
                 _model.UpdateDDEModelConfigFromBHAModel(ModelConfig);
                var modelStr = JsonConvert.SerializeObject(ModelConfig);
                var response = _dde.PostAsync("api/ddemodel/rate", new StringContent(
                                modelStr, Encoding.UTF8,
                               "application/json")).Result;

                DDEBHAModelResult result = null;
                if (response.IsSuccessStatusCode)
                {
                    var s = response.Content.ReadAsStringAsync().Result;
                    //res = JsonConvert.DeserializeObject<DDEBHAModelResult>(s);
                    result = JsonHandler.Deserialize<DDEBHAModelResult>(s);

                    ModelResult = result;
                    _model.GeneralModel.BitAngle = result.BitAngle;
                    _model.DoglegSeverity = result.EquilibriumRate;
                    this._model.BuildRate = _model.GeneralModel.BuildRate = result.EquilibriumRate;
                    _model.WellboreTangentDistance = result.WellboreTangent;

                    UpdateDDEModelResult(result);
                }
                else
                {
                    st = CalculationResult.Error;
                }

            }
            catch (Exception ex)
            {
                st = CalculationResult.Error;
                Console.WriteLine(ex.Message);
            }

            return st;
        }

        public void Dispose()
        {
            //_dde.Dispose();
        }

        //public CalculationResult CalculateForce()
        //{
        //    throw new NotImplementedException();
        //}

        //public CalculationResult CalculateEqRate()
        //{
        //    throw new NotImplementedException();
        //}

        public CalculationResult CalculateFormIndex()
        {
            throw new NotImplementedException();
        }
    }
}
