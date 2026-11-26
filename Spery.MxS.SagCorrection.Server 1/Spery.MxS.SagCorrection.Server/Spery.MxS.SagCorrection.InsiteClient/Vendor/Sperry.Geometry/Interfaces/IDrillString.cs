using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenericBHAModel;
using Sperry.Geometry.Models;

namespace Sperry.Geometry.Interfaces
{
    public interface IDrillString
    {
        DrillStringData StringData { get; set; }

        BHAToolType ToolStringType { get; }

        double MotorPositon { get; set; }
    }
}
