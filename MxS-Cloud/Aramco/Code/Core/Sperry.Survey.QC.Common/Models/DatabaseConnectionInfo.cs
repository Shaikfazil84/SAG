using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public  class DatabaseConnectionInfo
    {
        public string ConnectionString { get; set; }

        public string DatabasePath {  get; set; }

        public string AttachDbFilename { get; set; }

        public bool IsSimulation { get; set; }
    }
}
