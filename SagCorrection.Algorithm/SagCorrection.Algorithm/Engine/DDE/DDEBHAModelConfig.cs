using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using Newtonsoft.Json;namespace GenericBHAModel.DDE
{
    public class DDEBHAModelConfig
    {
        public DDEBHAModelConfig()
        {
            Version = "2";
        }
        public const int Profile_Sample_Size = 5000;
        public string Version { get; set; }
        public double[] L { get; set; }
        public double[] OD { get; set; }
        public double[] ID { get; set; }
        public double[] E { get; set; }
        public double[] W { get; set; }
        public double[] Pos { get; set; }
        public double[] StabPos { get; set; }

        public double SCE { get; set; }
        public double G1 { get; set; } // Percentage of WOB loss
        public double Actuator { get; set; } //[N]
        public double ActuatorPos { get; set; } //[N]
        public double Theta { get; set; } //[rad]

        public double[] HoleSectionLength { get; set; }
        public double[] HoleSectionOvergauge { get; set; }
        public double[] HoleSectionSize { get; set; }
        public double[] HoleSectionWOB { get; set; }

        public double ToolFaceAngle { get; set; }

        public double[] DLS { get; set; }         // build rate, turn rate

        public double MudWeight { get; set; }

        public double ToolType { get; set; }    //1:Motor, 2: Regulus

        public double BitLocalOvergauge { get; set; }
        public string DDEMode { get; set; } = "2";
        public void GetCollarAtDepth(double depth, out double od, out double id)
        {
            od = id = 0;

            if (depth > Pos.Last())
            {
                od = OD.Last();
                id = ID.Last();
            }
            else
            {
                var pos = Pos.First(d => depth < d);
                var idx = Array.IndexOf(Pos, pos);//Pos.First(d => d == pos);

                od = OD[idx];
                id = ID[idx];
            }
        }

        public static void Serialize(string fileName, DDEBHAModelConfig config)
        {
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                JsonSerializer ser = new JsonSerializer();
                ser.Serialize(writer, config);
            }
        }

        public static DDEBHAModelConfig DeSerialize(string fileName)
        {
            DDEBHAModelConfig config = null;
            using (StreamReader reader = new StreamReader(fileName))
            {
                JsonSerializer ser = new JsonSerializer();
                config = (DDEBHAModelConfig)ser.Deserialize(reader, typeof(DDEBHAModelConfig));
            }

            return config;
        }

        public double BoreholeTolerance {  get; set; }
        public double CutoffDistance { get; set; }
    }
}
