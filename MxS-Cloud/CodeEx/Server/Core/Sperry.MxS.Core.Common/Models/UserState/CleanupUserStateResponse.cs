namespace Sperry.MxS.Core.Common.Models.UserState
{
    /// <summary>
    /// Response model for cleanup user state operation from DataProvider
    /// </summary>
    public class CleanupUserStateResponse
    {
        public string Message { get; set; }
        public string Email { get; set; }
        public int DaysOld { get; set; }
        public bool Deleted { get; set; }
        public bool Success { get; set; }
    }
}
