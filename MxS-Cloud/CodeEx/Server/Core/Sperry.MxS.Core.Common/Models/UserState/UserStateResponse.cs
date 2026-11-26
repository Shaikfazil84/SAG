using System;
using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Models.UserState
{
    /// <summary>
    /// Response model for getting complete user state (global + all wells)
    /// </summary>
    public class UserStateResponse
    {
        public string Email { get; set; }
        public string GlobalSettings { get; set; }
        public List<WellStateInfo> WellSettings { get; set; }
        public DateTime LastUpdated { get; set; }

        public UserStateResponse()
        {
            WellSettings = new List<WellStateInfo>();
        }
    }

    public class WellStateInfo
    {
        public Guid WellId { get; set; }
        public string Settings { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    /// <summary>
    /// Response model for getting list of wells with saved states for dropdown
    /// </summary>
    public class WellStateListItem
    {
        public Guid WellId { get; set; }
        public string WellName { get; set; }
        public DateTime LastUpdated { get; set; }
    }
}
