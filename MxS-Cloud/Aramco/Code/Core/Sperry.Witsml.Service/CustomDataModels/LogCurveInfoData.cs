using System;


namespace Sperry.Witsml.Service.CustomDataModels
{
    public class LogCurveInfoData
    {
        public string Uid { get; set; }
        
        public string LogName { get; set; }
        
        public string Uri { get; set; }
        
        public string MaxDateTimeIndex { get; set; }
        
        public string MinDateTimeIndex { get; set; }
        
        public ShortNameStructData MnemAlias { get; set; }
        
        public string Unit { get; set; }
        
        public short? ColumnIndex { get; set; }
        
        public ShortNameStructData Mnemonic { get; set; }
        
        public string CurveDescription { get; set; }
        
        public GenericMeasure MinIndex { get; set; }
        
        public GenericMeasure MaxIndex { get; set; }
    }
}