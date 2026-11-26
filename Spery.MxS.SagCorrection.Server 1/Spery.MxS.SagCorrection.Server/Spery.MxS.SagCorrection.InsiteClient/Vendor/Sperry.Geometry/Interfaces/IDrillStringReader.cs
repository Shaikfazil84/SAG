using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sperry.Geometry.Models;

namespace Sperry.Geometry.Interfaces
{
    public interface IDrillStringReader
    {
        IDrillString GetDrillStrings(string well, int run, string description);
       
    }
}
