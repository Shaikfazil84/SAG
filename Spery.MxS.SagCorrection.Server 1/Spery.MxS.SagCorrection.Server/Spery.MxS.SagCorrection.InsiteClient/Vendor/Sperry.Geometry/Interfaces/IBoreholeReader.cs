using Sperry.Geometry.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Geometry.Interfaces
{
    public interface IBoreholeReader
    {
        BoreHoleData GetBoreHole(string well, int run, string description);
    }
}
