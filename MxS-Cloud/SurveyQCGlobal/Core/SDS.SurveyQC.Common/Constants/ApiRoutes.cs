namespace SDS.SurveyQC.Common.Constants;

/// <summary>
/// API route constants for the SurveyQC application
/// </summary>
public static class ApiRoutes
{
    /// <summary>
    /// Base route template for API controllers
    /// </summary>
    public const string BaseRoute = "api/v{version:apiVersion}/[controller]";

    /// <summary>
    /// Health check routes
    /// </summary>
    public static class Health
    {
        /// <summary>
        /// Health check endpoint
        /// </summary>
        public const string Healthz = "/healthz";

        /// <summary>
        /// Readiness check endpoint
        /// </summary>
        public const string Readyz = "/readyz";
    }

    /// <summary>
    /// SurveyQC Processor controller routes
    /// </summary>
    public static class SurveyQCProcessor
    {
        /// <summary>
        /// Represents the base route for the survey qc processor controller API version 1.
        /// </summary>
        public const string ControllerRoute = "api/v1/survey-qc-processor";

        /// <summary>
        /// Process SurveyQC data packet endpoint
        /// </summary>
        public const string Process = "process";
    }

    /// <summary>
    /// Data Provider controller routes
    /// </summary>
    public static class DataProvider
    {
        /// <summary>
        /// Get active server endpoint
        /// </summary>
        public const string ActiveServer = "active-server";

        /// <summary>
        /// Get database well list endpoint
        /// </summary>
        public const string WellList = "well-list";

        /// <summary>
        /// Get active well identifier endpoint
        /// </summary>
        public const string ActiveWell = "active-well";

        /// <summary>
        /// Get well information endpoint
        /// </summary>
        public const string WellInformation = "well-information";

        /// <summary>
        /// Get description list endpoint
        /// </summary>
        public const string DescriptionList = "description-list";

        /// <summary>
        /// Get variable list endpoint
        /// </summary>
        public const string VariableList = "variable-list";

        /// <summary>
        /// Get monitor configuration endpoint
        /// </summary>
        public const string MonitorConfiguration = "monitor-configuration";

        /// <summary>
        /// Get record list endpoint
        /// </summary>
        public const string RecordList = "record-list";

        /// <summary>
        /// Get SurveyQC result endpoint
        /// </summary>
        public const string SurveyQCResult = "SurveyQC-result";
    }

    /// <summary>
    /// Job Manager controller routes
    /// </summary>
    public static class JobManager
    {
        /// <summary>
        /// Start monitoring endpoint
        /// </summary>
        public const string StartMonitoring = "start-monitoring";

        /// <summary>
        /// Stop monitoring endpoint
        /// </summary>
        public const string StopMonitoring = "stop-monitoring";

        /// <summary>
        /// Get monitoring status endpoint
        /// </summary>
        public const string MonitoringStatus = "monitoring-status";
    }

    /// <summary>
    /// Service version controller routes
    /// </summary>
    public static class ServiceVersion
    {
        // GetServiceVersionController uses HttpGet without a route template
    }

    /// <summary>
    /// Error handling routes
    /// </summary>
    public static class Error
    {
        /// <summary>
        /// Error handler endpoint
        /// </summary>
        public const string Handler = "/error";
    }

    /// <summary>
    /// Swagger documentation routes
    /// </summary>
    public static class Swagger
    {
        /// <summary>
        /// Swagger UI route prefix
        /// </summary>
        public const string RoutePrefix = "swagger";
    }
}
