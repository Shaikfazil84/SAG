using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenericBHAModel;
using Sperry.Geometry.Interfaces;

namespace Sperry.Geometry.Models
{
    public class EZPilotString : IDrillString
    {
        public RSTToolParam EzPilotParam { get; set; }

        public EZPilotModel.Type EPModel { get; set; }

        public DrillStringData StringData { get; set; }
        public BHAToolType ToolStringType { get { return BHAToolType.EZPilot; } }
        public double MotorPositon { get; set; }
    }
}
