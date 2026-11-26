using Antlr.Runtime;
using MaxSurvey.Client.Infrastructure;
using MaxSurvey.Core.Common.Constants;
using MaxSurvey.Core.Common.Enums;
using MaxSurvey.Core.Infrastructure;
using MaxSurvey.Core.Infrastructure.Configuration;
using MaxSurvey.Core.Infrastructure.Helpers;
using MaxSurvey.Core.Infrastructure.Interfaces.Services;
using MaxSurvey.Core.Infrastructure.Models.Template;
using MaxSurvey.Core.Infrastructure.Results;
using MaxSurvey.Core.Infrastructure.Security;
using RestSharp;
using Sperry.TempMgr.App.Interfaces.Services;
using Sperry.TempMgr.App.LocalStore;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.TempMgr.App.Services
{
    [PartCreationPolicy(CreationPolicy.Shared)]
    [Export("TempMaxOffLine", typeof(ITempMaxSurApiService))]
    public class TempOfflineMaxSurApiService : ITempMaxSurApiService
    {

        [Import]
        //public Lazy<IMxLogger> Logger { get; set; }
        public Lazy<ITemplateLogger> Logger { get; set; }

        private readonly ILocalRepositoryHelper _helper;
        public IAuthenticationResult Token { get; set; }

        [ImportingConstructor]
        public TempOfflineMaxSurApiService()
        {
            _helper = new LocalRepositoryHelper();
            Token = new AuthenticationResult();
           // Token.LoggedInUser = GetLoggedInUser();
            Global.SetCurrentUser(Token.LoggedInUser);
            MaxSurveyConstants.UserName = Global.User?.EmailId;
        }

        //private IUser GetLoggedInUser()
        //{
        //    IUser user = new User();
        //    try
        //    {
        //        user.NetworkId = AuthenticationHelper.RemoveDomainFromNetworkId(Environment.UserName);
        //        user.Email = user.NetworkId;
        //        user.FirstName = user.NetworkId;
        //        user.Type = UserType.Internal;
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.Value.Error(ex.Message);
        //    }
        //    return user;
        //}

        public ResultObject DeleteExportImportTemplate(Guid id)
        {
            return new ResultObject() { Success = true };
        }

        public ResultObject<ExportImportTemplateInformation> GetExportImportTemplate(Guid id)
        {
            return new ResultObject<ExportImportTemplateInformation>() { Success = true };
        }

        public ResultObject<List<TemplateDisplayInformation>> GetExportImportTemplateDisplayInformation(TemplateType templateType)
        {
            return new ResultObject<List<TemplateDisplayInformation>>() { Success = true };
        }

        public ResultObject SaveExportImportTemplate(ExportImportTemplateInformation templateConfiguration)
        {
            return new ResultObject() { Success = true };
        }

        public ResultObject<List<TemplateWellInformation>> GetTemplateWellInformation(TemplateType templateType)
        {
            Console.WriteLine("TempOfflineMaxSurApiService::GetTemplateWellInformation::" + templateType);
            return new ResultObject<List<TemplateWellInformation>> { Success = true, Data = new List<TemplateWellInformation>() };
        }

        public ResultObject<string> GetVersion()
        {
            return new ResultObject<string> { Success = true };
        }

        public void UpdateClientConnectionSettings(ApiServerSettings apiServerSettings)
        {

        }

        public ResultObject<User> GetLoggedInUser()
        {
            return new ResultObject<User>() { Success = true }; 
        }
    }
}
