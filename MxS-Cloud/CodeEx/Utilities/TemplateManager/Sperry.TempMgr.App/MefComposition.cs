using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.Composition.Hosting;

namespace Sperry.TempMgr.App
{
    public static class MefComposition
    {
        public static CompositionContainer Container { get; set; }
    }
}