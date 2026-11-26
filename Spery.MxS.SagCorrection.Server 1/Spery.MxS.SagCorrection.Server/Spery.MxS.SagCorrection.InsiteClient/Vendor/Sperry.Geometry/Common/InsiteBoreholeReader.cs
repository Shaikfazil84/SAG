using GenericBHAModel;
using Halliburton.INSITE.ClassAdi;
using Sperry.Geometry.Interfaces;
using Sperry.Geometry.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Geometry.Common
{
    public class InsiteBoreholeReader: IBoreholeReader
    {
        public AdiDB DB { get; set; }
        BoreHoleData _output=new BoreHoleData();
        public InsiteBoreholeReader()
        {
        }


        public BoreHoleData GetBoreHole(string well, int run, string description)
        {
            try
            {
                var reader = new GeometryReader();
                _output.HoleData.Clear();
                string szError = "";
                double totalLength = 0;
                if (reader.Open(DB, EnumGeometryReader.geoBorehole, well, run, description, ref szError))
                {
                    List< BHComponent > comps = new List<BHComponent>();
                    foreach (BHComponent dsComp in reader)
                    {
                        comps.Add(dsComp);
                    }

                    comps.Reverse();

                    foreach (BHComponent dsComp in comps)
                    {
                        
                        if (dsComp.Category == "Riser")
                        {
                            continue;
                        }
                        HoleConfigData holeConfig = new HoleConfigData();
                        var obj = dsComp.Parameters["Length"]?.Base;
                        if (obj != null) holeConfig.Length = Convert.ToDouble(obj);
                         obj = dsComp.Parameters["ID"]?.Base;
                        if (obj != null) holeConfig.gauge = Convert.ToDouble(obj);
                       
                        holeConfig.distance = Convert.ToDouble(totalLength);
                        totalLength += holeConfig.Length;
                        if (dsComp.Category == "Open Hole")
                        {
                            holeConfig.wob = 500;
                            holeConfig.overgauge = 0.001;
                        }
                        _output.HoleData.Add(holeConfig);
                        // holeConfig.overgauge = 
                    }
                }
                else
                {
                    Console.WriteLine(szError);
                    return null;
                }

            }
            catch
            {
                throw new Exception("Fail to load borehole");
            }
            return _output;
        }
    }
}
