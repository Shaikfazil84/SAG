using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Constants.Routes
{
    public static class AdminRouteConstants
    {
        public const string BaseRoute = RouteMapConstants.BaseRoute;
        public const string UploadToolCodeContents = "toolCodes/{fileid}";
        public const string GetASAPreConditonRules = "asa/asapreconditonrules";
        public const string AsaGlobalRule = "asa/globalrule/{id}";
        public const string GetAsaGlobalRulesWithId = "asa/globalrulesid";
        public const string ASAGlobalPreConditionRule = "asa/globalruleprecondition/{id}";
        public const string AddASAGlobalRule = "asa/addglobalrule";
        public const string AddASAGlobalPreConditionRule = "asa/addglobalruleprecondition";
        public const string ASAGlobalRule = "asa/globalrule/{id}";
        public const string GetBgsWebsites = "observatories/websites";
        public const string GetBgsWebsiteList = "observatories/websitelist";
        public const string AddBgsWebsite = "observatories/website";
        public const string DeleteBgsWebsite = "observatories/website/{id}";
        public const string TestBgsWebsiteForClient = "observatories/website/testClient";
        public const string TestBgsWebsite = "observatories/website/test";
        public const string BgsWebsite = "observatories/websites/{id}";
        public const string BackupServer = "Servers/{id}";
        public const string ServersRoot = "Servers";
        public const string UpdateObservatoryGap = "observatorystations/gap";
        public const string GetObservatoryStationsWithState = "observatorystations/{isActive}";
        public const string GetDriveSpaceMonitor = "ServerMonitor/GetDriveSpaceMonitor";
        public const string GetCpuHealthMonitor = "ServerMonitor/GetCpuHealthMonitor";
        public const string GetWellStatus = "ServerMonitor/GetWellStatus";
        public const string ExecuteQuery = "wells/ExecuteQuery";
        public const string GetWellList = "wells/WellList";
        public const string EditWell = "wells/EditWell";
        public const string DeleteWell_WellManagement = "wells/DeleteWell";
        public const string DeleteWellForcely = "wells/DeleteWell/{id}";
        public const string AddTemplate = "customerreport/template";
        public const string MasterTemplates = "customerreport/MasterTemplates";
        public const string UploadReportContents = "customerreport/{wellid}/{type}";
        public const string GetExpressionIsValid = "admin/GetExpressionIsValid";


        public const string DeleteTemplate = "customerreport/template/{id}";
        public const string GetMasterTemplates = "customerreport/mastertemplates";
        public const string GetSubReportTemplate = "customerreport/subreporttemplates";

        //TODO: Suhail - save well from admin
        public const string SaveWellInfo = "wells/SaveWellInfo";


    }
}