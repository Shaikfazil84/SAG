using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Lightweight well/run identifiers used by the External User IFS submit flow.
    /// Resolved server-side from WellId + RunId to avoid the heavy GetThirdPartyIfsResult load.
    /// </summary>
    public class IfsWellRunInfo
    {
        public MxSUnitSystemEnum UnitSystem { get; set; }

        public string InsiteWellId { get; set; }

        public string RunNumber { get; set; }

        public string SerialNumber { get; set; }
    }
}
