using System.Collections.Generic;
using Sperry.Witsml.Service.Enums;

namespace Sperry.Witsml.Service.CustomDataModels
{
    public class Log
    {
        public string UidWell { get; set; }
        
        public string UidWellbore { get; set; }
        
        public string Uid { get; set; }
        
        public string Uri { get; set; }
        
        public string StartDateTimeIndex { get; set; }
        
        public string EndDateTimeIndex { get; set; }
        
        public string NameWell { get; set; }
        
        public string NameWellbore { get; set; }
        
        public string Name { get; set; }
        
        public List<LogCurveInfoData> LogCurveInfo { get; set; }
        
        public LogIndexTypeEnum? IndexType { get; set; }
        
        public LogIndexDirectionEnum? Direction { get; set; }
        
        public CommonData CommonData { get; set; }
        
        public GenericMeasure StartIndex { get; set; }
        
        public GenericMeasure EndIndex { get; set; }
        
        public List<LogData> LogData { get; set; }
        
        public int? LogCurveCount { get; set; }

        public WellBoreLog ToWellBoreLog()
        {
            return new WellBoreLog()
            {
                Name = Name,
                Uid = Uid,
                UidWell = UidWell,
                UidWellbore = UidWellbore,
                ObjectGrowing = ObjectGrowing
            };
        }
        public bool ObjectGrowing { get; set; }
    }
}