using System;
using Energistics.Etp.Common.Datatypes.ChannelData;

namespace Sperry.Witsml.Service.Models.ETP
{

    public class ChannelMetadata: ICloneable
    {
        public ChannelMetadata(IChannelMetadataRecord record)
        {
            Record = record;
        }

        public IChannelMetadataRecord Record { get; }

        private bool _receiveChangeNotification = true;

        public bool ReceiveChangeNotification
        {
            get { return _receiveChangeNotification; }
            set
            {
                if (_receiveChangeNotification == value) return;
                _receiveChangeNotification = value;
            }
        }

        public object Clone()
        {
            return new ChannelMetadata(this.Record)
            {
                ReceiveChangeNotification = this.ReceiveChangeNotification
            };
        }
    }
}
