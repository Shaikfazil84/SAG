using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenericBHAModel;
using Sperry.Geometry.Interfaces;

namespace Sperry.Geometry.Models
{
    public class GeoPilotString : IDrillString
    {
        public string GeoPilotGUID { get; set; }
        public double GeoPilotPosition { get; set; }
        public bool IsEDLOrHybrid { get; set; }
        //public bool IsRegulus { get; set; }
        public DrillStringData StringData { get; set; }

        public BHAToolType ToolStringType { get { return BHAToolType.GeoPilot; } }
        public double MotorPositon { get; set; }
    }
}
