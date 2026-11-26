using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Sperry.TempMgr.App;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Model;
using System.DirectoryServices.AccountManagement;
using Sperry.TempMgr.App.Logging;
using MaxSurvey.Client.Infrastructure;
using MaxSurvey.Client.Infrastructure.Utilities;
using MaxSurvey.Core.Infrastructure.Helpers;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Models;
using MaxSurvey.Core.Infrastructure.Models.ASA;
using MaxSurvey.Core.Infrastructure.Models.CustomerReport;
using MaxSurvey.Core.Infrastructure.Models.Report;
using MaxSurvey.Core.Infrastructure.ObsoleteResponses;
using MaxSurvey.Core.Infrastructure.Requests;
using MaxSurvey.Core.Infrastructure.Results;
using MaxSurvey.Core.Infrastructure.Security;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Core.Infrastructure.Models.Security;
using MaxSurvey.Core.Infrastructure.Configuration;
using MaxSurvey.Core.Infrastructure.Models.Admin;
using MaxSurvey.Core.Infrastructure.Models.Odisseus;
using Sperry.TempMgr.App.Interfaces.Services;
using Sperry.TempMgr.App.LocalStore;


namespace Sperry.TempMgr.App.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export("TempOffLine", typeof(IMaxSurveyApiService))]
    public class OffLineMaxSurveyApiService : IMaxSurveyApiService
    {

        [Import]
        //public Lazy<IMxLogger> Logger { get; set; }
        public Lazy<ITemplateLogger> Logger { get; set; }

        private readonly ILocalRepositoryHelper _helper;

        [ImportingConstructor]
        public OffLineMaxSurveyApiService()
        {
            _helper = new LocalRepositoryHelper();
            Token = new AuthenticationResult();
            Token.LoggedInUser = GetLoggedInUser();
            Global.SetCurrentUser(Token.LoggedInUser);
            MaxSurveyConstants.UserName = Global.User?.EmailId;
        }

        private IUser GetLoggedInUser()
        {
            IUser user = new User();
            try
            {
                user.NetworkId = AuthenticationHelper.RemoveDomainFromNetworkId(Environment.UserName);
                user.Email = user.NetworkId;
                user.FirstName = user.NetworkId;
                user.Type = UserType.Internal;
            }
            catch (Exception ex)
            {
                Logger.Value.Error(ex.Message);
            }
            return user;
        }
        public ResultObject<Well> GetWell( Guid id )
        {
            var well = _helper.ReadWellFromFile(id);
            return new ResultObject<Well>(well);
        }


        public ResultObject<Well> GetWellWithInsiteId( string insiteWellId )
        {
            return new ResultObject<Well> {Success = false};
        }


        public ResultObject SaveWell( Well well)
        {
            var result = new ResultObject();
            bool isWellModified = well.HasChanged();
            if (well.State == State.Added || isWellModified)
            {
                AssignId(well);
                RemoveDeletedItems(well);
                well.ResetState();
                if (well.State == State.Added)
                    well.CreatedTime = well.LastEditedTime = DateTime.UtcNow;
                _helper.PersistWellToLocalFile(well);
            }
            return result;
        }

        public ResultObject ArchiveWell(Guid wellId)
        {
            return new ResultObject();
        }

        public ResultObject UnArchiveWell(Guid wellId)
        {
            return new ResultObject();
        }

        private void RemoveDeletedItems(DataModelBase item)
        {
            foreach (var property in item.GetType().GetProperties())
            {
                if (!property.PropertyType.IsGenericType) continue;
                var collection = property.GetValue(item) as IEnumerable;
                if (collection == null) continue;
                try
                {

                    if (collection is IStateList)
                    {
                        ((IStateList)collection).Purge();                      
                    }
                    else
                    {
                        var method = property.PropertyType.GetMethod("RemoveAll", new Type[] { typeof(Predicate<DataModelBase>) });
                        if (method != null)
                        {
                            method.Invoke(collection, new object[] { new Predicate<DataModelBase>(x => x.State == State.Deleted) });
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logger.Value.Error(ex.Message);
                }
                foreach (var child in collection.OfType<DataModelBase>())
                {
                    RemoveDeletedItems(child);
                }
            }
        }


        public ResultObject<Well> CopyWell( Guid id )
        {
            var well = _helper.ReadWellFromFile(id);
            well.Name = BuildNameForCopiedWell(well.Name);
            well.Locked = false;
            well.LockedBy = string.Empty;
            AssignId(well, true);
            AssignSolution(well);
            RemoveDeletedItems(well);
            well.ResetState();
            _helper.PersistWellToLocalFile(well);
            well.Locked = true;
            well.LockedBy = Global.User.EmailId;
            return new ResultObject<Well>(well);
        }

        private void AssignSolution(Well well)
        {
            if (well.Runs != null)
            {
                foreach (var run in well.Runs)
                {
                    run.UpdateSolutions(run.GetAllRawSurveys());
                }
            }
        }


        public ResultObject DeleteWell( Guid id )
        {
            _helper.DeleteLocalWell(id.ToString());
            return new ResultObject {Success = true};
        }


        public ResultObject UnlockWell( Guid id )
        {
            return new ResultObject {Success = true};
        }


        public ResultObject LockWell( Guid id )
        {
            return new ResultObject {Success = true};
        }


        public ResultObject<List<Well>> GetWellSummaries( WellSearchRequest searchRequest )
        {
            var summaries = _helper.ReadAllWellSummaries() ?? new List<Well>();
            if (searchRequest == null)
            {
                return new ResultObject<List<Well>>(summaries);
            }
            else
            {
                var wells = !string.IsNullOrEmpty(searchRequest.Roc.ToString()) ? summaries.FindAll(item => (searchRequest == null || item.ROC.ToString() == searchRequest.Roc)) : summaries;
                wells = !string.IsNullOrEmpty(searchRequest.WellName) ? wells.FindAll(item => item.Name.Contains(searchRequest.WellName)) : wells;
                return new ResultObject<List<Well>>(wells);
            }
        }


        public ResultObject<string> GetVersion()
        {
            return new ResultObject<string>("0.0.0.0");
        }


        public ResultObject<List<BGSWaypointsSummary>> GetBgsWaypointsSummaries()
        {
            var persist = new JSONLocalDataPersist(new LocalFileHelper());
            var waypoints = persist.LoadLocalOBSWhenExist<List<BGSWaypointsSummary>>(Global.BgsWaypointsSummariesFileName);
            return new ResultObject<List<BGSWaypointsSummary>>(waypoints);
        }


        public ResultObject<BGSWaypointsSummary> AddBgsWaypointsSummary( BGSWaypointsSummary bgsWaypointsSummary )
        {
            return new ResultObject<BGSWaypointsSummary> {Success = false};
        }


        public ResultObject<List<BGSWaypoint>> GetBgsWaypoints( Guid bgsWaypointSummaryToken )
        {
            return new ResultObject<List<BGSWaypoint>> {Success = false};
        }


        public ResultObject<List<ObservatoryStation>> GetObservatoryStations()
        {
            var persist = new JSONLocalDataPersist(new LocalFileHelper());
            return new ResultObject<List<ObservatoryStation>>(persist.LoadLocalOBSWhenExist<List<ObservatoryStation>>(Global.ObservatoryStationsFileName));
        }


        public ResultObject<DateTime?> GetBgsFirstObservatoryReadingDate( Guid stationId )
        {
            return new ResultObject<DateTime?> {Success = false};
        }


        public ResultObject<ObservatoryStation> GetBgsObservatoryStationWithoutReadings( Guid stationId )
        {
            var result = new ResultObject<ObservatoryStation>();
            var persist = new JSONLocalDataPersist(new LocalFileHelper());
            var obsStations = persist.LoadLocalOBSWhenExist<List<ObservatoryStation>>(Global.ObservatoryStationsFileName);
            if (obsStations != null)
            {
                result.Data = obsStations.FirstOrDefault(obsStation => obsStation.Id == stationId);
            }
            return result;
        }


        public ResultObject<List<ObservatoryReading>> GetBgsObservatoryReadings( Guid stationId, DateTime startTime, DateTime endTime )
        {
            return new ResultObject<List<ObservatoryReading>> {Success = false};
        }


        public ResultObject<List<RangingDetermination>> GetRangingDeterminations()
        {
            var result = new ResultObject<List<RangingDetermination>>();
            result.Data = new List<RangingDetermination>();
            try
            {
                foreach (var well in GetWellSummaries(null).Data)
                {
                    var rangingDetermination = well.RangingDeterminations;
                    if (rangingDetermination != null && rangingDetermination.Any())
                    {
                        foreach (var determination in rangingDetermination)
                        {
                            determination.ResetState();
                        }
                        result.Data.AddRange(rangingDetermination.ToList());
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Value.Error(ex.Message);
                var errorMsg = $"exception getting rangingDeterminations";
                result.AddMessageWithException(errorMsg, ex);
            }
            return result;
        }


        public ResultObject<Guid> UploadCustomerImages( CustomerImages customerImage )
        {
            return new ResultObject<Guid> {Success = false};
        }


        public ResultObject<Guid> UploadTemplate( CustomerReportTemplateData customerImage )
        {
            return new ResultObject<Guid> {Success = false};
        }

        public CustomerReportResult<CustomerReport> GenerateFromMasterTemplate(Guid templateId, Guid wellId, ReportParameters reportParameters)
        {
            return new CustomerReportResult<CustomerReport> {Success = false};
        }

        public CustomerReportResult<CustomerReport> GenerateFromSubReportTemplate(IEnumerable<CustomerReportTemplate> subreportTemplates, Guid wellId, ReportParameters reportParameters)
        {
            return new CustomerReportResult<CustomerReport> {Success = false};
        }


        public ResultObject<List<CustomerReportTemplate>> GetMasterTemplates()
        {
            return new ResultObject<List<CustomerReportTemplate>> {Success = false};
        }


        public ResultObject<List<CustomerReportTemplate>> GetSubReportTemplates( List<Guid> templateIds, Guid wellId )
        {
            return new ResultObject<List<CustomerReportTemplate>> {Success = false};
        }


        public ResultObject<List<CustomerReportTemplate>> GetSubReportTemplates()
        {
            return new ResultObject<List<CustomerReportTemplate>> {Success = false};
        }


        public ResultObject<CustomerReport> GetCustomerReport( Guid wellId )
        {
            return new ResultObject<CustomerReport> {Success = false};
        }


        public ResultObject<Guid> AddTemplate( CustomerReportTemplate customerReportTemplate )
        {
            return new ResultObject<Guid> {Success = false};
        }


        public ResultObject<IEnumerable<BillingReport>> GenernateBillingReport( DateTime startDate, DateTime endDate, bool isDefinitive = false )
        {
            return new ResultObject<IEnumerable<BillingReport>> {Success = false};
        }


        public ResultObject<SubmitSurveysResponse> SubmitSurveys( SurveysSubmission submission )
        {
            return new ResultObject<SubmitSurveysResponse> {Success = false};
        }


        public ResultObject<CorrectedSurveyResponse> RetrieveCorrectedSurvey( string insiteWellId, DateTime universalTime )
        {
            return new ResultObject<CorrectedSurveyResponse> {Success = false};
        }


        public ResultObject<List<AsaGlobalRule>> GetAsaGlobalRules()
        {
            return new ResultObject<List<AsaGlobalRule>> {Success = false};
        }

        public ResultObject<CustomerReportTemplateData> DownloadMetaData(Guid id)
        {
            return new ResultObject<CustomerReportTemplateData> { Success = false };
        }

        public ResultObject<List<MaxSurveyRule>> GetAsaGlobalMandatoryRules()
        {
            return new ResultObject<List<MaxSurveyRule>>() { Success = false };
        }

        public ResultObject<Guid> AddAsaGlobalRule(AsaGlobalRule globalRule)
        {
            return new ResultObject<Guid> {Success = false};
        }


        public ResultObject DeleteAsaGlobalRule( Guid id )
        {
            return new ResultObject {Success = false};
        }


        public ResultObject<CustomerReportData> DownloadCustomerReport( Guid wellId )
        {
            return new ResultObject<CustomerReportData> {Success = false};
        }


        public ResultObject DeleteImages( Guid wellid )
        {
            return new ResultObject {Success = false};
        }


        public ResultObject DeleteTemplate( Guid templateId )
        {
            return new ResultObject {Success = false};
        }


        public ResultObject<CustomerReportTemplateData> DownloadTemplate( Guid templateId )
        {
            return new ResultObject<CustomerReportTemplateData> {Success = false};
        }


        //public IUser User { get; set; }
        ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> IMaxSurveyApiService.GetChartsForTemplates(List<Guid> enumerable)
        {
            return new ResultObject<Dictionary<Guid, Dictionary<string, CustomerReportChartInfo>>> { Success = false };
        }

        public ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>> GetImagesForTemplates(Guid wellId, IEnumerable<Guid> templates)
        {
            return new ResultObject<Dictionary<Guid, IEnumerable<CustomerImages>>> { Success = false };
        }

        public ResultObject<CustomerImages> GetImage(Guid wellId, string imageName)
        {
            return new ResultObject<CustomerImages> { Success = false };
        }

        public ResultObject BroadcastWellChange(Guid wellId, List<Guid> correctedSurveyIds)
        {
            return new ResultObject<CustomerImages> { Success = false };
        }

        public ResultObject<string> VerifyTestConnection(BgsWebsiteInfo info)
        {
            return new ResultObject<string> { Success = true };
        }

        public ResultObject<List<ApiServerSettings>> GetBackupServerSettings()
        {
            return new ResultObject<List<ApiServerSettings>>() { Success = true }; 
        }

        public ResultObject<List<Well>> GetWellsBasicInfos(List<Guid> wellIds)
        {
            throw new NotImplementedException();
        }

        public IAuthenticationResult Token { get; set; }

        private string BuildNameForCopiedWell(string originalName)
        {
            const string wellNameFormatterWithoutNumber = @"{0} - Copy";
            const string wellNameFormatter = @"{0} - Copy ({1})";
            string wellName = string.Format(wellNameFormatterWithoutNumber, originalName);
            var names = GetWellNames();
            if (names.Count == 0)
            {
                return wellName;
            }
            int count = 0;
            while (names.Contains(wellName))
            {
                count++;
                wellName = string.Format(wellNameFormatter, originalName, count);
            }
            return wellName;
        }


        private List<string> GetWellNames()
        {
            var wells = GetWellSummaries(null).Data;
            return (from item in wells select item.Name).ToList();
        }


        private void AssignId( DataModelBase item, bool overwrite = false, Guid? id = null )
        {
            if ((item.Id == Guid.Empty && item.State != State.Deleted) || overwrite)
            {
                item.Id = id ?? Guid.NewGuid();
            }

            if (item.Id != Guid.Empty && item.State == State.Deleted)
            {
                item.Id = Guid.Empty;
            }

            foreach (var property in item.GetType().GetProperties())
            {
                if (!property.PropertyType.IsGenericType)
                {
                    continue;
                }
                var collection = property.GetValue(item) as IEnumerable;
                if (collection == null)
                {
                    continue;
                }
                foreach (var child in collection.OfType<DataModelBase>())
                {
                    AssignId(child, overwrite, id);
                }
            }
        }

        public ResultObject<DateTime?> GetAtomicTime()
        {
            return new ResultObject<DateTime?>() { Success = false };
        }

        public ResultObject<bool> ResetASASession(ASAReset resetData)
        {
            return new ResultObject<bool>() { Success = false };
        }

        public ResultObject SaveExportImportTemplate(ExportImportTemplateInformation templateConfiguration)
        {
            return new ResultObject() { Success = true };
        }

        public ResultObject<List<TemplateDisplayInformation>> GetExportImportTemplateDisplayInformation(TemplateType templateType)
        {
            return new ResultObject<List<TemplateDisplayInformation>>() { Success = true };
        }

        public ResultObject DeleteExportImportTemplate(Guid id)
        {
            return new ResultObject() { Success = true };
        }

        public ResultObject<ExportImportTemplateInformation> GetExportImportTemplate(Guid id)
        {
            return new ResultObject<ExportImportTemplateInformation>() { Success = true };
        }

        ResultObject<User> IMaxSurveyApiService.GetLoggedInUser()
        {
            return new ResultObject<User> { Success = true, Data = (User)GetLoggedInUser() };
        }

        public ResultObject<List<TemplateWellInformation>> GetTemplateWellInformation(TemplateType templateType)
        {
            Console.WriteLine("OffLineMaxSurveyApiService::GetTemplateWellInformation::" + templateType);
            return new ResultObject<List<TemplateWellInformation>> { Success = true, Data = new List<TemplateWellInformation>() };
        }

        public ResultObject AssociateWellFor3MWDUser(Guid wellId, List<Guid> userIds)
        {
            return new ResultObject() { Success = true };
        }

        public ResultObject<List<AppUser>> GetAll3MWDUsers()
        {
            return new ResultObject<List<AppUser>>() { Success = true };
        }

        public ResultObject<Guid> GetWellMappedFor3MWDUser(Guid userId)
        {
            return new ResultObject<Guid>() { Success = true };
        }


        public ResultObject<List<AsaGlobalPreConditionRule>> GetPreCondtionRules()
        {
            return new ResultObject<List<AsaGlobalPreConditionRule>> { Success = true };
        }

        public ResultObject<Guid> AddAsaGlobalPreConditionRule(AsaGlobalPreConditionRule globalPreConditonRule)
        {
            return new ResultObject<Guid>() { Success = true };
        }

        public ResultObject DeleteAsaGlobalPreConditionRule(Guid id)
        {
            return new ResultObject() { Success = true };
        }

        public ResultObject<LinkInsiteWellResponse> ActivateLinkToInsiteWell(LinkInsiteWellRequest request)
        {
            return new ResultObject<LinkInsiteWellResponse> { Success = true };
        }

        public ResultObject DeleteWellAssociationFor3MWDUser(Guid wellId, List<Guid> userId)
        {
            return new ResultObject() { Success = true };
        }


        public ResultObject<bool> Ping()
        {
            return new ResultObject<bool>() { Success = false };
        }

        public ResultObject<List<AppUser>> GetAppUsersMappedForWell(Guid wellId)
        {
            return new ResultObject<List<AppUser>> { Success = true };
        }

        public ResultObject<List<AppUser>> GetUsersByActiveStatus(bool isActive, Guid wellId)
        {
            return new ResultObject<List<AppUser>> { Success = true };
        }

        public ResultObject<bool> UpdateUsersStatus(List<Guid> userIds, bool isActive)
        {
            return new ResultObject<bool> { Success = true };

        }

        public ResultObject<bool> IsAdmin()
        {
            return new ResultObject<bool> { Success = true };
        }

        public ResultObject<bool> AddAdminUser(AdminUser adminUser)
        {
            return new ResultObject<bool> { Success = true };
        }

        public ResultObject<bool> RemoveAdminUser(AdminUser adminUser)
        {
            return new ResultObject<bool> { Success = true };
        }

        public ResultObject<List<AdminUser>> GetAllAdminUsers()
        {
            return new ResultObject<List<AdminUser>> { Success = true };
        }

        public ResultObject<List<BgsWebsiteInfo>> GetAllBgsWebsiteInfo()
        {
            return new ResultObject<List<BgsWebsiteInfo>> { Success = true };
        }

        public ResultObject<Guid> AddBgsWebsiteInfo(BgsWebsiteInfo websiteInfo, string username = null)
        {
            return new ResultObject<Guid> { Success = true };
        }

        public ResultObject DeleteBgsWebsiteInfo(Guid id)
        {
            return new ResultObject<Guid> { Success = true };
        }

        public ResultObject UpdateObservatoryGap(ObservatoryUpdateInformation updateInformation)
        {
            return new ResultObject{ Success = true };
        }

        public ResultObject ForceDeleteWell(Guid id)
        {
            return new ResultObject { Success = true };
        }

        public ResultObject<System.Data.DataTable> ExecuteQuery(string query)
        {
            return new ResultObject<System.Data.DataTable> { Success = true };
        }

        public ResultObject<ServerMetaData> GetWellStatus()
        {
            return new ResultObject<ServerMetaData> { Success = true };
        }

        public ResultObject<CpuHealthStat> GetCpuHealthMonitor()
        {
            return new ResultObject<CpuHealthStat> { Success = true };
        }

        public ResultObject<DiskHealthStat> GetDriveSpaceMonitor()
        {
            return new ResultObject<DiskHealthStat> { Success = true };
        }

        public ResultObject<bool> SwitchBgsWebsite()
        {
            return new ResultObject<bool>{ Success = false };
        }

        public ResultObject<BgsDataPoint> GetHyperCubePoint(string hyperCubeId, BgsDataPoint requestedBgsDataPoint)
        {
            return new ResultObject<BgsDataPoint> { Success = false };
        }

        public ResultObject<List<ResultObject<BgsDataPoint>>> GetBgsDataForSurveys(string hyperCubeId, IEnumerable<BgsDataPoint> surveys)
        {
            return new ResultObject<List<ResultObject<BgsDataPoint>>> { Success = false };
        }

        public ResultObject<List<ObservatoryReading>> GetFutureObservatoryReadings(Guid stationId)
        {
            return new ResultObject<List<ObservatoryReading>> { Success = false };
        }

        public ResultObject DeleteObservatoryReadings(List<Guid> readingIds)
        {
            return new ResultObject { Success = true };
        }

        public ResultObject<Guid> AddBackupServerSetting(ApiServerSettings apsiServerSettings)
        {
            return new ResultObject<Guid> { Success = true };
        }

        public ResultObject<List<HypercubeWebsiteInfo>> GetHypercubeWebSites(bool showActiveOnly)
        {
            return new ResultObject<List<HypercubeWebsiteInfo>> { Success = true };

        }

        public ResultObject AddHypercubeWebSite(HypercubeWebsiteInfo hypercubeWebsite)
        {
            return new ResultObject { Success = true };

        }

        public ResultObject DeleteHypercubeWebSite(Guid hyperCubeId)
        {
            return new ResultObject { Success = true };

        }

        public ResultObject<OdisseusToolCode> GetToolCodeMetaData(Guid fileId)
        {
            return new ResultObject<OdisseusToolCode> { Success = false };
        }

        public ResultObject<Guid> UploadToolCode(OdisseusToolCodeData file)
        {
            return new ResultObject<Guid> { Success = false };
        }
        public ResultObject<Guid> AddToolCode(OdisseusToolCode toolCodeFile, OdisseusToolCodeData file)
        {
            return new ResultObject<Guid> { Success = false };
        }
        public ResultObject DeleteToolCode(Guid fileId)
        {
            return new ResultObject { Success = false };
        }
        public ResultObject<OdisseusToolCodeData> DownloadToolCode(Guid fileId)
        {
            return new ResultObject<OdisseusToolCodeData> { Success = false };
        }

        public ResultObject<List<OdisseusToolCode>> GetAllToolCodeFiles()
        {
            var toolCodeFiles =  _helper.ReadAllToolCodeFiles();
            return new ResultObject<List<OdisseusToolCode>>(toolCodeFiles);
        }

        public ResultObject<List<OdisseusToolCodeParams>> GetAllToolCodeParamsById(Guid toolCodeFileId)
        {
            var toolCodeParams = _helper.GetAllToolCodeParamsByToolCodeId(toolCodeFileId);
            return new ResultObject<List<OdisseusToolCodeParams>>(toolCodeParams);
        }

        public ResultObject<BgsDataPoint> GetHyperCubePoint(BgsHyperCubeRequestHeader bgsHyperCubeRequestHeader)
        {
            return new ResultObject<BgsDataPoint> { Success = false };

        }

        public ResultObject<AuditLog> LogAuditData(Guid id)
        {
            throw new NotImplementedException();
        }

        public ResultObject<AuditLog> LogAuditData(DataModelBase entity, AuditType auditType = AuditType.Normal, string data = "")
        {
            throw new NotImplementedException();
        }

        public ResultObject<List<ApiServerSettings>> GetBackupServers()
        {
            return new ResultObject <List<ApiServerSettings>>{ Success = false };
        }

        public ResultObject<Guid> AddBackupServer(ApiServerSettings apiServerSettings)
        {
            return new ResultObject<Guid> { Success = false };
        }

        public ResultObject DeleteBackupServer(Guid id)
        {
            return new ResultObject { Success = false };
        }

        public ResultObject<BgsWebsiteInfo> GetBgsWebsiteInfo(Guid id)
        {
            return new ResultObject<BgsWebsiteInfo> { Success = false };
        }

        public ResultObject<AsaGlobalRule> GetAsaGlobalRule(Guid id)
        {
            return new ResultObject<AsaGlobalRule> { Success = false };
        }

        public ResultObject<AsaGlobalPreConditionRule> GetAsaPreConditonRule(Guid id)
        {
            return new ResultObject<AsaGlobalPreConditionRule> { Success = false };
        }

        public ResultObject<CustomerReportTemplate> GetReportTemplate(Guid templateId)
        {
            throw new NotImplementedException();
        }

        public ResultObject<Well> GetWellInfo(Guid wellId)
        {
            throw new NotImplementedException();
        }

        public ResultObject UpdateWell(WellUpdates wellUpdates)
        {
            throw new NotImplementedException();
        }

        public ResultObject SaveWellInfo(Well well)
        {
            throw new NotImplementedException();
        }
    }
}
