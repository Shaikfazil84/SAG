using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GenericBHAModel.Tests
{
    public class TestBase
    {
        private const string _assemblyName = "GenericBHAModelTests";

        protected Dictionary<string, Result> results;

        public TestBase()
        {
            results = LoadResults();
        }

        public TestContext TestContext { get; set; }

        public ComplexModel LoadDrillstring(string bhaName)
        {
            var assembly = Assembly.GetExecutingAssembly();

            foreach (string file in assembly.GetManifestResourceNames())
            {
                if (Path.GetFileNameWithoutExtension(file).EndsWith(bhaName))
                {
                    using (Stream stream = assembly.GetManifestResourceStream(file))
                    {
                        return LoadBhaFile(assembly.GetManifestResourceStream(file));
                    }
                }
            }

            return null;
        }

        public Dictionary<string, ComplexModel> LoadDrillstrings()
        {
            return LoadDrillstrings(null);
        }

        public Dictionary<string, ComplexModel> LoadDrillstrings(List<string> bhaFilter)
        {
            Dictionary<string, ComplexModel> map = new Dictionary<string, ComplexModel>();

            var assembly = Assembly.GetExecutingAssembly();
            string filter = _assemblyName + ".BhaFiles.";

            foreach (string file in assembly.GetManifestResourceNames())
            {
                if (file.StartsWith(filter))
                {
                    string fileName = file.Substring(filter.Length);

                    if (bhaFilter == null || fileName.ContainsAny(bhaFilter))
                    {
                        using (Stream stream = assembly.GetManifestResourceStream(file))
                        {
                            map.Add(Path.GetFileNameWithoutExtension(fileName), LoadBhaFile(stream));
                        }
                    }
                }
            }

            return map;
        }

        public string FormatTestName(string calcFunc, string bhaName)
        {
            return calcFunc + "_" + bhaName;
        }

        public void SaveResults(Result res, string fileName)
        {
            using (TextWriter w = new StreamWriter(fileName))
            {
                XmlSerializer ser = new XmlSerializer(typeof(Result));
                ser.Serialize(w, res);
            }
        }

        private ComplexModel LoadBhaFile(Stream stream)
        {
            ComplexModel bm = InitBhaModel();

            bm.Reset();
            bm.SaveBHAConfig();

            if (stream != null)
            {
                using (BinaryReader br = new BinaryReader(stream))
                {
                    if (br != null)
                    {
                        string version = br.ReadString();
                        bool loop = true;
                        int index = 1;
                        while (loop)
                        {
                            if (br.ReadString().Equals("Collar"))
                            {
                                bool en = br.ReadBoolean();
                                DrillCollar dc = new DrillCollar();
                                dc.bitDistance = br.ReadDouble();		// distance from bit
                                dc.OD = br.ReadDouble();	// OD					
                                dc.ID = br.ReadDouble();	// ID					
                                dc.Density = br.ReadDouble();					// Density
                                dc.material = br.ReadString();
                                dc.StiffFactor = 1;
                                if (version.ToUpper() == "VERSION:2")
                                {
                                    dc.E_B_Stress = br.ReadDouble(); // endurance bending stress -- add by xiaobin song 
                                }
                                else
                                {
                                    if (dc.material.ToUpper() == "STEEL")
                                    {
                                        dc.E_B_Stress = 5760037;
                                    }
                                    else
                                    {
                                        dc.E_B_Stress = 4320028;
                                    }
                                }

                                if (en)
                                    bm.AddBHAItem(dc);

                                index++;
                            }
                            else
                            {
                                loop = false;
                            }
                        }

                        bm.SaveBHAConfig();

                        loop = true;
                        index = 1;
                        while (loop)
                        {
                            if (br.ReadString().Equals("Stabilizer"))
                            {
                                if (br.ReadBoolean())
                                {
                                    Stabilizer stb = new Stabilizer();
                                    stb.bitDistance = br.ReadDouble();
                                    if (stb.bitDistance == 0)
                                        stb = bm.GetStablizer(0);
                                    stb.gauge = br.ReadDouble();
                                    stb.numBlade = br.ReadInt32();
                                    string type = br.ReadString();
                                    if (type == "HI PAD")
                                    {
                                        stb.stbType = StbType.STAB_HSide;
                                    }
                                    else if (type == "LO PAD")
                                    {
                                        stb.stbType = StbType.STAB_LSide;
                                    }
                                    else if (type == "HI BRG")
                                    {
                                        stb.stbType = StbType.STAB_HSide;
                                        stb.bearing = true;
                                    }
                                    else if (type == "LO BRG")
                                    {
                                        stb.stbType = StbType.STAB_LSide;
                                        stb.bearing = true;
                                    }
                                    else
                                    {
                                        stb.stbType = StbType.STAB_Stabilizer;
                                    }
                                    if (stb.bitDistance != 0)
                                        bm.AddBHAItem(stb);
                                }
                                index++;
                            }
                            else
                            {
                                loop = false;
                            }
                        }

                        loop = true;
                        index = 1;

                        while (loop)
                        {
                            if (br.ReadString().Equals("Bend"))
                            {
                                if (br.ReadBoolean())
                                {
                                    Bend bend = new Bend();
                                    bend.bitDistance = br.ReadDouble();	// distance from bit
                                    bend.angle = Math.Abs(br.ReadDouble());
                                    bm.AddBend(bend.bitDistance, bend.angle);
                                }
                                index++;
                            }
                            else
                            {
                                loop = false;
                            }
                        }

                        bm.SaveBHAConfig();

                        double singleWOB = br.ReadDouble();
                        bm.MudWeight = br.ReadDouble();
                        double singleHoleSize = br.ReadDouble();

                        bm.Inclination = br.ReadDouble();
                        bm.DoglegSeverity = br.ReadDouble();
                        if (bm.DoglegSeverity == Constants.Invalid) bm.DoglegSeverity = 0;
                        bm.FormationIndex = br.ReadDouble();

                        int mode = br.ReadInt32();
                        bool rot = false;
                        if (mode == 0)	//Motor
                        {
                            rot = br.ReadBoolean();
                            bm.Toolface = br.ReadDouble();
                        }
                        else if (mode == 2)	//EZ-Pilot
                        {
                            RSTToolParam rstToolParam = new RSTToolParam();
                            rstToolParam.camSize = br.ReadDouble();
                            rstToolParam.gauge = br.ReadDouble();
                            rstToolParam.HPadDisToBtm = br.ReadDouble();
                            rstToolParam.optCam = br.ReadDouble();
                            rstToolParam.Rhous_Maj = br.ReadDouble();
                            rstToolParam.LwallToBtm = br.ReadDouble();
                            rstToolParam.CONV_LIMIT = br.ReadDouble();
                            rstToolParam.LengthChange = br.ReadDouble();
                            rstToolParam.bToolfaceHS = br.ReadBoolean();
                        }
                        else			//Geo-Pilot
                        {
                            bm.GeoPilot.Deflection = br.ReadDouble();
                            bm.Toolface = br.ReadDouble();
                        }
                        bool singleHole = br.ReadBoolean();
                        if (!singleHole)
                        {
                            int numHole = br.ReadInt32();
                            bm.HoleSizes = new List<HoleConfigData>();
                            for (int i = 0; i < numHole; i++)
                            {
                                HoleConfigData holeData = new HoleConfigData();
                                holeData.distance = br.ReadDouble();
                                holeData.gauge = br.ReadDouble();
                                holeData.wob = br.ReadDouble();
                                bm.HoleSizes.Add(holeData);
                            }
                        }
                        else
                        {
                            bm.HoleSizes = new List<HoleConfigData>();
                            HoleConfigData data = new HoleConfigData();
                            data.distance = 0;
                            data.gauge = singleHoleSize;
                            data.wob = singleWOB;
                            bm.HoleSizes.Add(data);
                        }
                    }
                }
            }

            return bm;
        }

        private Dictionary<string, Result> LoadResults()
        {
            Dictionary<string, Result> map = new Dictionary<string, Result>();

            var assembly = Assembly.GetExecutingAssembly();
            string filter = _assemblyName + ".ResultFiles.";

            foreach (string file in assembly.GetManifestResourceNames())
            {
                if (file.StartsWith(filter))
                {
                    string fileName = file.Substring(filter.Length);

                    using (Stream stream = assembly.GetManifestResourceStream(file))
                    {
                        XmlSerializer ser = new XmlSerializer(typeof(Result));
                        Result res = ser.Deserialize(stream) as Result;
                        map.Add(Path.GetFileNameWithoutExtension(fileName), res);
                    }
                }
            }

            return map;
        }

        private ComplexModel InitBhaModel()
        {
            ComplexModel bm = new ComplexModel();

            bm.UsePseudoStab = true;
            bm.UseWholeBHA = true;

            return bm;
        }
    }
}
