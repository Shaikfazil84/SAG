using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models.Comms
{
    public class MxSDatabaseConnectionInfo
    {
        public string ConnectionString { get; set; }

        public string AttachDbFilename { get; set; }

        public string DatabasePath { get; set; }
    }
}
