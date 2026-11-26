using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Models
{
    public  class SignalRResult
    {
        public bool IsConnected {  get; set; }
        public string ConnectedUrl { get; set; }
    }
}
