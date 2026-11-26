using System.Collections.Generic;


namespace Sperry.Witsml.Service.CustomDataModels
{
    public class LogListData
    {
        public LogListData()
        {
            Log = new List<Log>();
        }
        
        public List<Log> Log { get; set; }
        
        public double QueryTimeInMilliSecs { get; set; }
    }
}
