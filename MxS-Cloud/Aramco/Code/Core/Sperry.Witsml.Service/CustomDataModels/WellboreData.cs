

namespace Sperry.Witsml.Service.CustomDataModels
{
    public class WellboreData
    {
        public string Uid { get; set; }
        
        public string UidWell { get; set; }
        
        public string Name { get; set; }
        
        public MeasuredDepthCoord MD { get; set; }
        
        public string Uri { get; set; }
        
        public int? LogCount { get; set; }
        
        public int? TrajectoryCount { get; set; }
    }
}
