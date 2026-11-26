using Halliburton.User.Units.Models;
using SDS.SurveyQC.Common.Models;
using SDS.SurveyQC.Common.Models.Configuration;
using SDS.SurveyQC.Common.Models.Data;
using SDS.SurveyQC.Common.Models.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDS.SurveyQC.Common.Interfaces
{
    /// <summary>
    /// Interface for data provider operations
    /// </summary>
    public interface IDataProvider
    {
        /// <summary>
        /// Checks if the database connection can be established
        /// </summary>
        /// <returns>True if the connection was successfully; otherwise, false</returns>
        bool IsConnected(WellIdentifier? wellIdentifier);

        /// <summary>
        /// Gets the active server name
        /// </summary>
        /// <returns>The active server name</returns>
        string GetActiveServer();

        /// <summary>
        /// Gets the database well list for the specified server
        /// </summary>
        /// <param name="databaseServerInfo">The database server information</param>
        /// <returns>A list of wells from the database</returns>
        DatabaseWellList GetDatabaseWellList(DatabaseServerInfo databaseServerInfo);

        /// <summary>
        /// Gets the active well identifier for the specified server
        /// </summary>
        /// <param name="databaseServerInfo">The database server information</param>
        /// <returns>The active well identifier, or null if no connection could be established</returns>
        WellIdentifier? GetActiveWellIdentifier(DatabaseServerInfo databaseServerInfo);

        /// <summary>
        /// Gets well information for the specified well
        /// </summary>
        /// <param name="wellIdentifier">The well identifier</param>
        /// <returns>Detailed well information</returns>
        WellInformation GetWellInformation(WellIdentifier wellIdentifier);

        /// <summary>
        /// Gets a list of descriptions for the specified request
        /// </summary>
        /// <param name="descriptionListRequest">The description list request</param>
        /// <returns>A list of description strings</returns>
        List<string> GetDescriptionList(DescriptionListRequest descriptionListRequest);

        /// <summary>
        /// Gets a list of variables for the specified request
        /// </summary>
        /// <param name="variableListRequest">The variable list request</param>
        /// <returns>A list of variable name strings</returns>
        List<string> GetVariableList(VariableListRequest variableListRequest);

        /// <summary>
        /// Writes the SurveyQC configuration as private data to the well
        /// </summary>
        /// <param name="SurveyQCConfiguration">The SurveyQC configuration to write</param>
        /// <returns>True if the configuration was written successfully; otherwise, false</returns>
        bool WriteMonitorConfiguration(SurveyQCConfiguration? SurveyQCConfiguration);

        /// <summary>
        /// Reads the SurveyQC configuration from private data for the specified well
        /// </summary>
        /// <param name="wellIdentifier">The well identifier</param>
        /// <returns>The SurveyQC configuration if found; otherwise, null</returns>
        SurveyQCConfiguration? ReadMonitorConfiguration(WellIdentifier wellIdentifier);

        /// <summary>
        /// Gets a list of record names from the configured JSON file
        /// </summary>
        /// <returns>A list of record name strings</returns>
        List<string>? GetRecordList();

        /// <summary>
        /// Gets unit set information for the specified well
        /// </summary>
        /// <param name="wellIdentifier">The well identifier</param>
        /// <param name="unitTypeName">The unit type name passed by reference</param>
        /// <returns>A list of unit type information</returns>
        List<UnitTypeInfo> GetUnitsetInformation(WellIdentifier? wellIdentifier, ref string unitTypeName);

        /// <summary>
        /// Updates the current unit set for the specified well
        /// </summary>
        /// <param name="wellIdentifier">The well identifier</param>
        /// <returns>True if the unit set was updated successfully; otherwise, false</returns>
        bool UpdateCurrentUnitset(WellIdentifier? wellIdentifier);

        /// <summary>
        /// Gets survey data points for QC processing from the specified well.
        /// </summary>
        /// <param name="wellIdentifier">The well identifier.</param>
        /// <returns>A list of survey data points.</returns>
        List<SurveyDataPoint> GetSurveyData(WellIdentifier wellIdentifier);
    }
}
