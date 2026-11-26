using System;
using System.Collections.Generic;
using System.Text;

namespace Sperry.Survey.QC.Common.Models
{
    public class QCErrorSummaryInfo
    {
        public List<QCErrorInfo> ErrorSummary { get; set; } = new List<QCErrorInfo>();

        public List<DataMissingErrorInfo> DataMissingErrors { get; set; } = new List<DataMissingErrorInfo>();

        public Dictionary<string, List<QCErrorInfo>> ErrorSummaryPerServiceProvider { get; set; } = new Dictionary<string, List<QCErrorInfo>>();

        public List<SurveyApprovalSummaryInfo> SurveyApprovalSummaryPerServiceProvider { get; set; } = new List<SurveyApprovalSummaryInfo>();

        public Dictionary<string, List<DataMissingErrorInfo>> DataMissingErrorsPerServiceProvider{ get; set; } = new Dictionary<string, List<DataMissingErrorInfo>>();
    }

    public class SurveyApprovalSummaryInfo
    {
        public string ServiceProvider { get; set; } = string.Empty;
        public int TotalSurveys { get; set; }
        public int AutoApprovedSurveys { get; set; }
        public int GyroSurveys { get; set; }
    }

}
