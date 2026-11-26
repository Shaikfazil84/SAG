using System;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.CoordSys.Common.Models.Results;
using Halliburton.INSITE.ClassAdi;

namespace Sperry.MxS.QueryInsite.Server.Domain.Utilities
{
    /// <summary>
    /// Centralized error handling for Insite API operations
    /// Based on existing patterns in InsiteRunImporter.cs and QueryInsiteController.cs
    /// </summary>
    public static class InsiteApiErrorHandler
    {
        #region Error Categories

        /// <summary>
        /// Connection errors - server unreachable, network issues
        /// </summary>
        public static class ConnectionErrors
        {
            public const string ServerUnreachable = "Failed to connect to INSITE server. Please verify the server is accessible.";
            public const string InitializationFailed = "Failed to initialize INSITE ADI database connection.";
            public const string InvalidServer = "Invalid INSITE server address provided.";
            public const string Timeout = "Connection to INSITE server timed out.";
            public const string NoDefaultServer = "No default INSITE server configured. Please provide ipAddress parameter.";
        }

        /// <summary>
        /// Data validation errors
        /// </summary>
        public static class ValidationErrors
        {
            public const string MissingIpAddress = "INSITE server IP address is required.";
            public const string MissingWellName = "Well name is required.";
            public const string MissingWellId = "Well ID is required.";
            public const string MissingRunNumber = "Run number is required.";
            public const string InvalidRunNumber = "Invalid run number format.";
            public const string InvalidDescription = "Invalid survey description.";
            public const string InvalidToolType = "Invalid tool type specified.";
        }

        /// <summary>
        /// Data not found errors
        /// </summary>
        public static class NotFoundErrors
        {
            public const string WellNotFound = "Well '{0}' not found on INSITE server.";
            public const string RunNotFound = "Run '{0}' not found for well '{1}'.";
            public const string SurveysNotFound = "No surveys found for the specified criteria.";
            public const string DescriptionsNotFound = "No survey descriptions found for run '{0}'.";
            public const string NoWells = "No wells found or unable to connect to INSITE server at {0}";
            public const string TimeRangeNotFound = "Time range not found for run '{0}' in well '{1}'.";
        }

        /// <summary>
        /// ADI-specific errors (based on InsiteRunImporter.cs patterns)
        /// </summary>
        public static class AdiErrors
        {
            public const string UnitSetLoadFailed = "Failed to load English unit set from ADI database.";
            public const string DataSetOpenFailed = "Failed to open ADI dataset.";
            public const string BagDataReadFailed = "Failed to read bag data from ADI.";
            public const string VariableReadFailed = "Failed to read variable '{0}' from ADI.";
            public const string DatabaseNull = "ADI database connection is null.";
        }

        #endregion

        #region Error Handling Methods

        /// <summary>
        /// Handles ADI database connection errors
        /// Pattern from InsiteRunImporter.InitializeAdiDB
        /// </summary>
        public static IActionResult HandleConnectionError(ControllerBase controller,
            string ipAddress, Exception ex = null)
        {
            var errorMessage = ex != null
                ? $"{ConnectionErrors.ServerUnreachable}\nDetails: {ex.Message}"
                : ConnectionErrors.ServerUnreachable;

            var result = new ResultObject<object>
            {
                Success = false,
                Message = errorMessage
            };

            return controller.BadRequest(result);
        }

        /// <summary>
        /// Handles validation errors
        /// </summary>
        public static IActionResult HandleValidationError(ControllerBase controller, string message)
        {
            var result = new ResultObject<object>
            {
                Success = false,
                Message = message
            };

            return controller.BadRequest(result);
        }

        /// <summary>
        /// Handles not found scenarios
        /// Pattern from InsiteRunImporter.GetRun
        /// </summary>
        public static IActionResult HandleNotFound<T>(ControllerBase controller,
            string resourceType, string resourceName)
        {
            var result = new ResultObject<T>
            {
                Success = false,
                Message = $"{resourceType} '{resourceName}' not found",
                Data = default(T)
            };

            return controller.NotFound(result);
        }

        /// <summary>
        /// Handles ADI-specific errors with detailed logging
        /// Based on InsiteRunImporter error handling patterns
        /// </summary>
        public static IActionResult HandleAdiError(ControllerBase controller,
            string operation, Exception ex)
        {
            var errorMessage = $"ADI Error during {operation}: {ex.Message}";

            System.Diagnostics.Trace.WriteLine(errorMessage);

            var result = new ResultObject<object>
            {
                Success = false
            };
            result.AddMessageWithException($"Error during {operation}", ex);

            return controller.BadRequest(result);
        }

        /// <summary>
        /// Creates a safe error response with all details
        /// </summary>
        public static ResultObject<T> CreateErrorResult<T>(string message,
            Exception ex = null, T defaultValue = default(T))
        {
            var result = new ResultObject<T>
            {
                Success = false,
                Data = defaultValue
            };

            if (ex != null)
            {
                result.AddMessageWithException(message, ex);
            }
            else
            {
                result.Message = message;
            }

            return result;
        }

        #endregion

        #region Safe Execution Wrappers

        /// <summary>
        /// Safely executes an INSITE operation with comprehensive error handling
        /// </summary>
        public static IActionResult SafeExecute<T>(
            ControllerBase controller,
            Func<ResultObject<T>> operation,
            string operationName)
        {
            try
            {
                var result = operation();

                if (result.Success)
                {
                    return controller.Ok(result);
                }
                else
                {
                    return controller.BadRequest(result);
                }
            }
            catch (ArgumentNullException ex)
            {
                System.Diagnostics.Trace.WriteLine($"Null argument in {operationName}: {ex.Message}");
                return HandleValidationError(controller, $"Invalid input: {ex.ParamName} is required");
            }
            catch (InvalidOperationException ex)
            {
                System.Diagnostics.Trace.WriteLine($"Invalid operation in {operationName}: {ex.Message}");
                return HandleAdiError(controller, operationName, ex);
            }
            catch (TimeoutException ex)
            {
                System.Diagnostics.Trace.WriteLine($"Timeout in {operationName}: {ex.Message}");
                var result = CreateErrorResult<T>(ConnectionErrors.Timeout, ex);
                return controller.Ok(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.WriteLine($"Unexpected error in {operationName}: {ex.Message}");
                return HandleAdiError(controller, operationName, ex);
            }
        }

        /// <summary>
        /// Validates INSITE connection and returns error if invalid
        /// Pattern from InsiteRunImporter.InitializeAdiDB
        /// </summary>
        public static IActionResult ValidateInsiteConnection(
            ControllerBase controller,
            AdiDB db,
            string ipAddress)
        {
            if (db == null)
            {
                return HandleConnectionError(controller, ipAddress);
            }

            // Check unit set (from InsiteRunImporter pattern)
            if (db.UnitSetName.ToUpper() != "ENGLISH")
            {
                try
                {
                    db.LoadUnitSet("English");
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Trace.WriteLine($"Failed to load English unit set: {ex.Message}");
                    var result = CreateErrorResult<bool>(
                        AdiErrors.UnitSetLoadFailed, ex, false);
                    return controller.Ok(result);
                }
            }

            return null; // Connection valid
        }

        #endregion
    }
}
