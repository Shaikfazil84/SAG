using System;

namespace Sperry.MxS.Core.Common.Models.UserState
{
    /// <summary>
    /// Request model for saving user state
    /// </summary>
    public class SaveUserStateRequest
    {
        public string Email { get; set; }
        
        /// <summary>
        /// Optional - If provided, saves well-specific state; otherwise, saves global state
        /// </summary>
        public Guid? WellId { get; set; }
        
        /// <summary>
        /// JSON string containing the settings to save
        /// </summary>
        public string Settings { get; set; }
    }
}
