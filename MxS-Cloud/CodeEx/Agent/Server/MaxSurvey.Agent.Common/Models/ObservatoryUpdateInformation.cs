using Newtonsoft.Json;
using MaxSurvey.Agent.Common.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Models
{
    [Serializable]
    public class ObservatoryUpdateInformation
    {
        public DateTime? EndDate { get; set; }
        
        public string Name { get; set; }
        
        public Guid ObservatoryId { get; set; }
        
        public DateTime? StartDate { get; set; }
        
        public Guid BgsWebsiteId { get; set; }
    }
}
