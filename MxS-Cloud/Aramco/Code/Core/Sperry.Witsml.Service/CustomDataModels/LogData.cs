using System.Collections.Generic;


namespace Sperry.Witsml.Service.CustomDataModels
{
    public class LogData
    {
        public string MnemonicList { get; set; }
        
        public string UnitList { get; set; }
        
        public List<string> Data { get; set; }
        
        public List<ChannelDataItem> DataItems { get; set; }
    }
}