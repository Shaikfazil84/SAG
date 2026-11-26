using MaxSurvey.Agent.Common.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    public class DataPacket
    {
        public string ServerName { get; set; }

        public string WellID { get; set; }

        public string Key { get; set; }

        public Dictionary<string, object> DataRow { get; set; }

        public DateTime? RowDataTime
        {
            get
            {
                if (DataRow.ContainsKey(MxSConstants.DateTimeVarName))
                {
                    return Convert.ToDateTime(DataRow[MxSConstants.DateTimeVarName]);
                }
                else
                {
                    return null;
                }
            }
            set
            { }
        }
    }
}
