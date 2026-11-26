using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GenericBHAModel
{
    public class CriticalRpm
    {
        /// <summary>
        /// The critical RPM frequency. (rev per min)
        /// </summary>
        public double Frequency { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int Item { get; set; }
        /// <summary>
        /// A list of the whirl nodes.
        /// </summary>
        public List<WhirlNode> Nodes { get; set; }

        public CriticalRpm()
        {
            Frequency = -999.25;
            Item = -1;
            Nodes = new List<WhirlNode>();
        }


        /// <summary>
        /// Returns a deep copy of the CriticalRpm.
        /// </summary>
        /// <returns></returns>
        public CriticalRpm Clone()
        {
            CriticalRpm c = new CriticalRpm();
            c.Frequency = Frequency;
            c.Item = Item;
            foreach (WhirlNode n in Nodes)
                c.Nodes.Add(n.Clone());

            return c;
        }
    }
}
