using MaxSurvey.Agent.Common.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.Collections.Generic;

namespace MaxSurvey.Agent.Common.Models.Ifs
{
    /// <summary>
    /// Maps to WebApp's IfsProcessRequest - sent to Ifs/ProcessIfs endpoint.
    /// </summary>
    public class IfsProcessRequest
    {
        public IfsProcessInputs Inputs { get; set; }
        public IfsWellInfo WellInfo { get; set; }
        public IfsLimitConfig LimitConfig { get; set; }
        public bool StoreInputData { get; set; } = true;

        [JsonConverter(typeof(StringEnumConverter))]
        public MxSIfsInputMode InputMode { get; set; } = MxSIfsInputMode.Replace;
    }

    /// <summary>
    /// Realtime IFS row request - sends a single new CI row to the server.
    /// Maps to WebApp's IfsRealtimeRowRequest.
    /// </summary>
    public class IfsRealtimeRowRequest
    {
        public IfsWellInfo WellInfo { get; set; }
        public IfsLimitConfig LimitConfig { get; set; }
        public double Depth { get; set; }
        public double Inc { get; set; }
        public double? Az { get; set; }
        public System.DateTime? DateTime { get; set; }
        public bool StoreInputData { get; set; } = true;
    }

    public class IfsProcessInputs
    {
        public List<IfsCiReading> CiData { get; set; }
    }

    public class IfsCiReading
    {
        public double Depth { get; set; }
        public double Inc { get; set; }
        public double? Az { get; set; }
        public System.DateTime? DateTime { get; set; }
    }

    public class IfsWellInfo
    {
        public string InsiteWellId { get; set; }
        public string RunNumber { get; set; }
        public string SerialNumber { get; set; }
        public string RecordName { get; set; }
        public string Description { get; set; }
    }

    public class IfsLimitConfig
    {
        public double IncDiffLimit { get; set; }
        public double DepthIncrement { get; set; }
        public int MinNMeas { get; set; }
        public double StartDepth { get; set; }
        public bool TieMWD { get; set; } = true;
        public bool UseAngDiffFilter { get; set; }
    }

    public class IfsRecordInfo
    {
        public string RecordName { get; set; }
        public string Description { get; set; }
    }

    /// <summary>
    /// Maps to WebApp's IfsCalculationResponse - returned from Ifs/ProcessIfs.
    /// </summary>
    public class IfsCalculationResponse
    {
        public IfsResultsOutput Results { get; set; }
    }

    public class IfsResultsOutput
    {
        public bool TieMWD { get; set; }
        public List<IfsFinalSurveyRow> FinalSurvey { get; set; }
        public List<IfsMwdReferenceRow> MwdReferenceSurvey { get; set; }
    }

    public class IfsFinalSurveyRow
    {
        public double Depth { get; set; }
        public double IncFinal { get; set; }
        public double? AzFinal { get; set; }
        public double? North { get; set; }
        public double? East { get; set; }
        public double? TVD { get; set; }
        public double? DL { get; set; }
        public bool IsMwdStation { get; set; }
    }

    public class IfsMwdReferenceRow
    {
        public double Depth { get; set; }
        public double Inc { get; set; }
        public double Az { get; set; }
        public double? North { get; set; }
        public double? East { get; set; }
        public double? TVD { get; set; }
        public double? DL { get; set; }
    }

    /// <summary>
    /// Response model for GET Ifs/GetIfsResultsByWell.
    /// Maps to WebApp's IfsResultsResponse.
    /// </summary>
    public class IfsResultsReceiveResponse
    {
        public IfsResultsData Results { get; set; }
        public IfsSessionInfo Configuration { get; set; }
    }

    public class IfsResultsData
    {
        public List<IfsFinalSurveyRow> FinalSurvey { get; set; }

        [JsonProperty("MwdSurvey")]
        public List<IfsMwdReferenceRow> MwdReferenceSurvey { get; set; }
    }

    public class IfsSessionInfo
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        public string WellId { get; set; }
        public string RunId { get; set; }
        public string Description { get; set; }
        public string InsiteWellId { get; set; }
        public string RunNumber { get; set; }

        // IFS Config parameters (synced back to InSite IFSConfig BagData record)
        public double IncDiffLimit { get; set; }
        public double DepthIncrement { get; set; }
        public int MinNMeas { get; set; }
        public double StartDepth { get; set; }
        public bool TieMWD { get; set; } = true;
        public bool UseAngDiffFilter { get; set; }

        // Timestamp of when this session was last processed/calculated on the server.
        // Used by the Agent to detect whether results have changed since last receive.
        public System.DateTime? LastProcessedAt { get; set; }

        // Gates sync-back to InSite: Agent skips writing when session is not approved or is stale.
        public bool IsApproved { get; set; }
        public bool IsStale { get; set; }
    }
}
