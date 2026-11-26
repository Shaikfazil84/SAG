using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.Geometry.Interfaces;
using GenericBHAModel;
using Sperry.Drilling;

namespace Sperry.Geometry.Models
{
    public class RegulusString : IDrillString
    {
        public string RegulusGUID { get; set; }
        public double RegulusPosition { get; set; }
        public double RestrictorSize { get; set; }
        public string SerialNumber { get; set; }
        public string DMVersion { get; set; }
        public string GMVersion { get; set; }
        public string DDSrVersion { get; set; }
        public string TurbineConfig { get; set; }
        public string TurbineStage { get; set; }
        public string CerebroOption { get; set; }
        
        public DrillStringData StringData { get; set; }
        public BHAToolType ToolStringType { get { return BHAToolType.Regulus; } }

        public double MotorPositon { get; set; }

        //public int GetRegulusPadIndex(List<BHABaseComponent> compList)
        //{
        //    int index = -1;
        //    for (int i = 0; i < compList.Count; i++)
        //    {
        //        var comp = compList[i];
        //        if (comp.ComponentType == BhaComponentBaseType.StabilizeCollar && comp.Position > RegulusPosition)
        //        {
        //            index = i + 1;
        //            break;
        //        }
        //    }

        //    return index;
        //}

        public int GetRegulusPadIndex()
        {
            var compList = StringData.GetDDEComponents();
            int index = -1;
            for (int i = 0; i < compList.Count; i++)
            {
                var comp = compList[i];
                if (comp.ComponentType == BhaComponentBaseType.StabilizeCollar && comp.Position > RegulusPosition)
                {
                    index = i + 1;
                    break;
                }
            }

            return index;
        }

        public void UpdateiCruisePad()
        {
            var padIndex = GetRegulusPadIndex();
            var od = StringData.ConvertComponents[padIndex].Param0 * 12;        //convert to inch
            var id = iCruiseUtility.CalculateRegulusPadId(RegulusGUID, od) / 12.0;
            StringData.ConvertComponents[padIndex - 1].ID = StringData.ConvertComponents[padIndex].ID = id;   
        }
    }
}
