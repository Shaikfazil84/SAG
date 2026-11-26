using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GenericBHAModel
{
    public class WhirlNode
    {
        /// <summary>
        /// (ft)
        /// </summary>
        public double Depth;
        public double XDisplacement;
        /// <summary>
        /// (in)
        /// </summary>
        public double YDisplacement;
        public double Clearance;
        public bool HasStabilizer;
        public int NodeIndex;

        public WhirlNode()
        {
            Depth = 0;
            XDisplacement = 0;
            YDisplacement = 0;
            Clearance = 0;
            HasStabilizer = false;
            NodeIndex = -1;
        }

        /// <summary>
        /// Returns a deep copy of the WhirlNode.
        /// </summary>
        /// <returns></returns>
        public WhirlNode Clone()
        {
            WhirlNode n = new WhirlNode();
            n.Depth = Depth;
            n.XDisplacement = XDisplacement;
            n.YDisplacement = YDisplacement;
            n.Clearance = Clearance;
            n.HasStabilizer = HasStabilizer;
            n.NodeIndex = NodeIndex;
            
            return n;
        }
    }
}
