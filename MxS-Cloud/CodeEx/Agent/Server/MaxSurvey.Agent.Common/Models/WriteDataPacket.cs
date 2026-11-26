using MaxSurvey.Agent.Common.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    public class WriteDataPacket : DataPacket
    {
        public int RowPosition { get; set; }

        public WriteOptionEnum WriteOption { get; set; }
    }
}
