using System;
using System.Collections.Generic;

namespace Sperry.MxS.Core.Common.Models.Ifs
{
    /// <summary>
    /// Request for the Internal User IFS submit flow. Carries the selected upload rows plus
    /// WellId + RunId so the backend resolves well/run details, converts units and builds the
    /// ProcessIfs payload server-side (mirrors the External User SubmitIfsSurveys flow).
    /// </summary>
    public class IfsSubmitUploadRowsRequest
    {
        public Guid? WellId { get; set; }

        public Guid? RunId { get; set; }

        public List<IfsUploadRow> Rows { get; set; } = new List<IfsUploadRow>();
    }
}
