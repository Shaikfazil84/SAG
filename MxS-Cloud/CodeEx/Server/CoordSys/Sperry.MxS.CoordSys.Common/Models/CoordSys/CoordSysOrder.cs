using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.CoordSys.Common.Models.CoordSys
{
    public class CoordSysOrder
    {
        public object Customer { get; set; }
        public string CoordSystemString { get; set; }

        public CoordSysOrder(object customer, string coordSystemString)
        {
            Customer = customer;
            CoordSystemString = coordSystemString;
        }
    }
}
