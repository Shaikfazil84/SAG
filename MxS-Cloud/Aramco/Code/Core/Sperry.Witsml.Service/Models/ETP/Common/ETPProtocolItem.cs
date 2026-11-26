using System;

namespace Sperry.Witsml.Service.Models.ETP
{
   
    public class ETPProtocolItem 
    {
        public ETPProtocolItem(Enum protocol, string role, bool isEnabled = true)
        {
            Protocol = Convert.ToInt32(protocol);
            Name = protocol.ToString();
            Role = role;
            IsEnabled = isEnabled;
        }

        public int Protocol { get; set; }

        public string Name { get; set; }

        public string Role { get; set; }

        public bool IsEnabled { get; set; }

        public string DisplayName => $"{Protocol}: {Name} - {Role}";
    }
}
