using System;
using System.Collections.Generic;


namespace Sperry.Witsml.Service.CustomDataModels
{
    public class ChannelDataItem
    {
        public string ChannelName { get; set; }

        public double Index { get; set; }

        public DateTime IndexDateTime { get; set; }

        public string Uom { get; set; }

        public string Description { get; set; }

        public IList<long> Indexes { get; set; }

        public long ChannelId { get; set; }
        public object Value { get; set; }

        public IList<DataAttribute> ValueAttributes { get; set; }
    }
}
