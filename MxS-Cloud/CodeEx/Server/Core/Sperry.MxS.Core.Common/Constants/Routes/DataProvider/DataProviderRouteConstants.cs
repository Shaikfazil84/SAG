using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes.DataProvider
{
    public static class DataProviderRouteConstants
    {
        public const string BaseUrl = "api/v1";

        public const string GetHypercubeWebSites = "BgsHyperCubeService/GetHypercubeWebSites";

        public const string GetBgsDataForSurveys = "BgsHyperCubeService/GetBgsDataForSurveys";

        public const string GetHyperCubePoint = "BgsHyperCubeService/GetHyperCubePoint";

        public const string AddHypercubeWebSite = "BgsHyperCubeService/AddHypercubeWebSite";

        public const string DeleteHypercubeWebSite = "BgsHyperCubeService/DeleteHypercubeWebSite";

        public const string GetAllAdminUsers = "User/GetAllAdminUsers";

        public const string RemoveAdminUser = "User/RemoveAdminUser";

        public const string AddAdminUser = "User/AddAdminUser";

        public const string RegisterUser = "User/RegisterUser";

        public const string UpdateUsersStatus = "User/UpdateUsersStatus";

        public const string GetUsersByActiveStatus = "User/GetUsersByActiveStatus";

        public const string GetWellMappedFor3MWDUser = "User/GetWellMappedFor3MWDUser";

        public const string GetAll3MWDUsers = "User/GetAll3MWDUsers";

        public const string GetWell = "Well/GetWell";

        public const string GetWellInfo = "Well/GetWellInfo";

        public const string GetWellsBasicInfos = "Well/GetWellsBasicInfos";

        public const string GetWellWithInsiteId = "Well/GetWellWithInsiteId";

        public const string GetWells = "Well/GetWells";

        public const string DeleteWell = "Well/DeleteWell";

        public const string ForceDeleteWell = "Well/ForceDeleteWell";

        public const string ArchiveWell = "Well/ArchiveWell";

        public const string UnArchiveWell = "Well/UnArchiveWell";

        public const string SaveWell = "Well/SaveWell";

        public const string SaveWellInfo = "wells/SaveWellInfo";

        public const string SaveWellFromTransfer = "wells/SaveWellFromTransfer";

        public const string CanSaveWell = "wells/CanSaveWell";

        public const string UploadWell = "Well/UploadWell";

        public const string UpdateWell = "Well/UpdateWell";

        public const string UnlockWell = "Well/UnlockWell";

        public const string LockWell = "Well/LockWell";

        public const string CopyWell = "Well/CopyWell";

        public const string SubmitSurveys = "Well/SubmitSurveys";

        public const string AssociateWellFor3MwdUser = "Well/AssociateWellFor3MwdUser";

        public const string DeleteWellAssociationFor3MWDUser = "Well/DeleteWellAssociationFor3MWDUser";

        public const string ActivateLinkToInsiteWell = "Well/ActivateLinkToInsiteWell";

        public const string EditWell = "Well/EditWell";

        public const string GetThirdPartyWell = "ThirdPartyWell/GetThirdPartyWell";

        public const string GetThirdPartyAllWells = "ThirdPartyWell/GetThirdPartyAllWells";

        public const string GetThirdPartyIfsResult = "ThirdPartyWell/GetThirdPartyIfsResult";

        public const string AddToolCode = "OdisseusToolCode/AddToolCode";

        public const string DownloadToolCode = "OdisseusToolCode/DownloadToolCode";

        public const string DeleteToolCode = "OdisseusToolCode/DeleteToolCode";

        public const string GetAllToolCodeParamsById = "OdisseusToolCode/GetAllToolCodeParamsById";

        public const string GetToolCodeParams = "OdisseusToolCode/GetToolCodeParams";

        public const string GetMissingToolCodeParamsIds = "OdisseusToolCode/GetMissingToolCodeParamsIds";

        public const string GetToolCodeMetaData = "OdisseusToolCode/GetToolCodeMetaData";

        public const string UploadToolCode = "OdisseusToolCode/UploadToolCode";

        public const string GetAllToolCodeFiles = "OdisseusToolCode/GetAllToolCodeFiles";

        public const string GetASAGlobalMandatoryRules = "ASAService/GetASAGlobalMandatoryRules";

        public const string AddASAGlobalRule = "ASAService/AddASAGlobalRule";

        public const string GetASAGlobalRules = "ASAService/GetASAGlobalRules";

        public const string ResetASASession = "ASAService/ResetASASession";

        public const string GetASAPreConditonRules = "ASAService/GetASAPreConditonRules";

        public const string GetASAGlobalRule = "ASAService/GetASAGlobalRule";

        public const string GetASAGlobalRulesWithId = "ASAService/GetASAGlobalRulesWithId";

        public const string DeleteASAGlobalPreConditionRule = "ASAService/DeleteASAGlobalPreConditionRule";

        public const string DeleteASAGlobalRule = "ASAService/DeleteASAGlobalRule";

        public const string AddASAGlobalPreConditionRule = "ASAService/AddASAGlobalPreConditionRule";

        public const string GetASAPreConditonRule = "ASAService/GetASAPreConditonRule";

        public const string GetObservatoryReadingDate = "ObservatoryRequest/GetObservatoryReadingDate";

        public const string GetObservatoryStations = "ObservatoryRequest/GetObservatoryStations";

        public const string DeleteObservatoryReadings = "ObservatoryRequest/DeleteObservatoryReadings";

        public const string GetBgsObservatoryReadings = "ObservatoryRequest/GetBgsObservatoryReadings";

        public const string GetFutureObservatoryReadings = "ObservatoryRequest/GetFutureObservatoryReadings";

        public const string GetBgsObservatoryStationWithoutReadings = "ObservatoryRequest/GetBgsObservatoryStationWithoutReadings";

        public const string GetBgsStartAndEndObservatoryReadingDate = "ObservatoryRequest/GetBgsStartAndEndObservatoryReadingDate";

        public const string GenernateBillingReport = "BillingReportRequest/GenernateBillingReport";

        public const string GetBgsWaypoints = "BGSWaypointRequest/GetBgsWaypoints";

        public const string AddBgsWaypointsSummary = "BGSWaypointRequest/AddBgsWaypointsSummary";

        public const string GetBgsWaypointsSummaries = "BGSWaypointRequest/GetBgsWaypointsSummaries";

        public const string DeleteExportImportTemplate = "ExportImportTemplate/DeleteExportImportTemplate";

        public const string GetExportImportTemplate = "ExportImportTemplate/GetExportImportTemplate";

        public const string GetExportImportTemplateFromUI = "ExportImportTemplate/GetExportImportTemplateFromUI";

        public const string GetExportImportTemplateDisplayInformation = "ExportImportTemplate/GetExportImportTemplateDisplayInformation";

        public const string GetTemplateWellInformation = "ExportImportTemplate/GetTemplateWellInformation";

        public const string SaveExportImportTemplate = "ExportImportTemplate/SaveExportImportTemplate";

        public const string SaveExportImportTemplateFromUI = "ExportImportTemplate/SaveExportImportTemplateFromUI";

        public const string SaveExportImportTemplateFromJson = "ExportImportTemplate/SaveExportImportTemplateFromJson";

        public const string GetAllBgsWebsiteInfo = "BgsWebsite/GetAllBgsWebsiteInfo";

        public const string GetBgsWebsiteInfo = "BgsWebsite/GetBgsWebsiteInfo";

        public const string DeleteWebsiteInfo = "BgsWebsite/DeleteWebsiteInfo";

        public const string AddBgsWebsiteInfo = "BgsWebsite/AddBgsWebsiteInfo";

        public const string BroadcastWellChangeinfo = "ObservatoryNotification/BroadcastWellChangeinfo";

        public const string AddBackupServer = "ServerConfiguration/AddBackupServer";

        public const string GetBackupServers = "ServerConfiguration/GetBackupServers";

        public const string DeleteBackupServer = "ServerConfiguration/DeleteBackupServer";

        public const string UpdateObservatoryGap = "ObservatoryRequest/UpdateObservatoryGap";

        public const string ExecuteSQLQuery = "ExecuteQuery/ExecuteSQLQuery";

        public const string GetObservatoryStationsWithState = "ObservatoryRequest/GetObservatoryStationsWithState";

        public const string IsAdmin = "User/IsAdmin";

        public const string GetAllMxSAuthUsers = "User/GetAllMxSAuthUsers";

        public const string RemoveMxSAuthUser = "User/RemoveMxSAuthUser";

        public const string AddMxSAuthUser = "User/AddMxSAuthUser";

        public const string UpdateMxSAuthUser = "User/UpdateMxSAuthUser";

        public const string IsMxSAuthUser = "User/IsMxSAuthUser";

        public const string GetMxSAuthUsersByRole = "User/GetMxSAuthUsersByRole";

        public const string GetWellCount = "Well/GetWellCount";

        public const string GetActiveWellCount = "Well/GetActiveWellCount";

        public const string BroadcastWellChange = "ObservatoryNotificationService/BroadcastWellChange";

        public const string GetMasterTemplates = "CustomerReport/GetMasterTemplates";

        public const string GetSubReportTemplates = "CustomerReport/GetSubReportTemplates";

        public const string AddTemplate = "CustomerReport/AddTemplate";

        public const string UploadTemplate = "CustomerReport/UploadTemplate";

        public const string UploadData = "CustomerReport/UploadData";

        public const string UploadCustomerImages = "CustomerReport/UploadCustomerImages";

        public const string DeleteTemplate = "CustomerReport/DeleteTemplate";

        public const string GetCustomerReport = "CustomerReport/GetCustomerReport";

        public const string DownloadReport = "CustomerReport/DownloadReport";

        public const string DownloadTemplate = "CustomerReport/DownloadTemplate";

        public const string GetReportTemplate = "CustomerReport/GetReportTemplate";

        public const string DownloadMetaData = "CustomerReport/DownloadMetaData";

        public const string GetImage = "CustomerReport/GetImage";

        public const string GetChartsForTemplates = "CustomerReport/GetChartsForTemplates";

        public const string DeleteImages = "CustomerReport/DeleteImages";

        public const string GetImagesForTemplates = "CustomerReport/GetImagesForTemplates";

        public const string GenerateFromMasterTemplate = "CustomerReport/GenerateFromMasterTemplate";

        public const string GetCulterForReport = "CustomerReport/GetCulterForReport";

        public const string GenerateFromSubReportTemplates = "CustomerReport/GenerateFromSubReportTemplates";

        public const string GetSurveysWaitingToBeProcessed = "Well/GetSurveysWaitingToBeProcessed";

        public const string SaveSurveysWaitingToBeProcessed = "Well/SaveSurveysWaitingToBeProcessed";

        public const string GetAllCustomerImages = "CustomerReport/GetAllCustomerImages";

        public const string SaveCustomerReportData = "CustomerReport/SaveCustomerReportData";

        public const string SaveCustomerReport = "CustomerReport/SaveCustomerReport";

        public const string AddMagneticModel = "CoordSys/AddMagneticModel";

        public const string GetMagneticModels = "CoordSys/GetMagneticModels";

        public const string GetMagneticModelsInfo = "CoordSys/GetMagneticModelsInfo";

        public const string SaveWellForUndo = "WellBackup/SaveWellForUndo";

        public const string GetAllWellBackups = "WellBackup/GetAllWellBackups";

        public const string WellDetailsBackup = "WellBackup/WellDetailsBackup";

        public const string SaveBackupWellToMain = "WellBackup/SaveBackupWellToMain";

        // User State Management Routes
        public const string GetUserState = "UserState/GetUserState";
        public const string GetWellState = "UserState/GetWellState";
        public const string GetWellsWithState = "UserState/GetWellsWithState";
        public const string SaveUserState = "UserState/SaveUserState";
        public const string DeleteUserState = "UserState/DeleteUserState";
        public const string DeleteWellState = "UserState/DeleteWellState";
        public const string CleanupOldStates = "UserState/CleanupOldStates";

        // IFS Routes
        public const string UploadIfsExcel = "Ifs/UploadIfsExcel";
        public const string GetIfsInputsForCalculation = "Ifs/GetIfsInputsForCalculation";
        public const string SaveIfsResults = "Ifs/SaveIfsResults";
        public const string GetIfsResults = "Ifs/GetIfsResults";
        public const string GetIfsSessionsByWell = "Ifs/GetIfsSessionsByWell";
        public const string GetIfsStatusByWells = "Ifs/GetIfsStatusByWells";
        public const string CreateIfsSession = "Ifs/CreateIfsSession";
        public const string GetIfsSessionConfig = "Ifs/GetIfsSessionConfig";
        public const string GetIfsWellRunInfo = "Ifs/GetIfsWellRunInfo";
        public const string StoreIfsRealtimeRow = "Ifs/StoreIfsRealtimeRow";
        public const string UpdateIfsSessionConfig = "Ifs/UpdateIfsSessionConfig";
        public const string GetIfsResultsByWell = "Ifs/GetIfsResultsByWell";
        public const string SetIfsInputEnabled = "Ifs/SetIfsInputEnabled";
        public const string DeleteIfsInput = "Ifs/DeleteIfsInput";
        public const string ApproveIfsSession = "Ifs/ApproveIfsSession";

        // Sag Correction Routes
        public const string SaveSagInputs = "Sag/SaveSagInputs";

        // Webhook config
        public const string GetWebhookProviderByCode = "Webhook/GetProviderByCode";
        public const string GetWebhookProviderById = "Webhook/GetProviderById";
        public const string GetAllWebhookProviders = "Webhook/GetAllProviders";
        public const string SaveWebhookProvider = "Webhook/SaveProvider";
        public const string DeleteWebhookProvider = "Webhook/DeleteProvider";
        public const string GetWebhookWellMapping = "Webhook/GetWellMapping";
        public const string GetWebhookWellMappingsByProvider = "Webhook/GetWellMappingsByProvider";
        public const string SaveWebhookWellMapping = "Webhook/SaveWellMapping";
        public const string SetWebhookWellMappingWellbore = "Webhook/SetWellMappingWellbore";
        public const string DeleteWebhookWellMapping = "Webhook/DeleteWellMapping";
        public const string GetWebhookEventByExternalId = "Webhook/GetEventByExternalId";
        public const string SaveWebhookEvent = "Webhook/SaveEvent";
        public const string UpdateWebhookEventStatus = "Webhook/UpdateEventStatus";
        public const string GetWebhookEventsByWell = "Webhook/GetEventsByWell";
        public const string GetWebhookEventsByProvider = "Webhook/GetEventsByProvider";
        public const string GetWebhookEventBySurveyId = "Webhook/GetEventBySurveyId";
    }
}
