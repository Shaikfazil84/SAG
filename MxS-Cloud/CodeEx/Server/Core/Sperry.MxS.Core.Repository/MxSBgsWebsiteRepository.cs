using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models;
using DocumentFormat.OpenXml.Office2010.Excel;
using Sperry.MxS.Core.Common.Helpers;
using Microsoft.AspNetCore.Http;

namespace Sperry.MxS.Core.Repository
{
    public class MxSBgsWebsiteRepository : IMxSBgsWebsiteRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const int RETRY_COUNT = 3;
        private const string ActiveWebsiteStatus = MxSObservatoryConstant.ActiveWebsiteStatus;
        public MxSBgsWebsiteRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo, IHttpContextAccessor httpContextAccessor)
        {
            _logger = loggerFactory.CreateLogger<MxSBgsWebsiteRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid AddBgsWebsiteInfo(BGSWebsiteInfo website)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        BGSWebsiteInfo? info = context.BgsWebsiteInfo.FirstOrDefault(x => x.Id == website.Id);
                        if (info == null)
                        {
                            website.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                            context.BgsWebsiteInfo.Add(website);
                        }
                        else
                        {
                            website.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor));
                            context.BgsWebsiteInfo.Update(website);
                        }
                        context.SaveChanges();
                        return website.Id;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical("Error on adding BgsWebsiteInfo");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return Guid.Empty;
        }

        public bool DeleteWebsiteInfo(Guid id)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    BGSWebsiteInfo? activeWebsite = GetBgsWebsiteInfo(id);
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (activeWebsite != null)
                        {
                            context.BgsWebsiteInfo.Remove(activeWebsite);
                            int rowsAffected = context.SaveChanges();
                            return rowsAffected > 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical("Error on DeleteBackupServer");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public List<BGSWebsiteInfo> GetAllBgsWebsiteInfo()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<BGSWebsiteInfo> bgsWebsiteInfo = context.BgsWebsiteInfo.ToList();
                        return bgsWebsiteInfo;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical("Error on getting BgsWebsiteInfo");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public BGSWebsiteInfo? GetBgsWebsiteInfo(Guid id)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.BgsWebsiteInfo.FirstOrDefault(x => x.Id == id);
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical("Error on getting BgsWebsiteInfo");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool AddBgsWebSiteInfo(BGSWebsiteInfo activeWebsite)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        BGSWebsiteInfo? info = context.BgsWebsiteInfo.FirstOrDefault(x => x.Id == activeWebsite.Id);
                        if (info == null)
                        {
                            activeWebsite.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                            context.BgsWebsiteInfo.Add(activeWebsite);
                        }
                        else
                        {
                            activeWebsite.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor));
                            context.BgsWebsiteInfo.Update(activeWebsite);
                        }
                        int rowsAffectd = context.SaveChanges();
                        return rowsAffectd > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical("Error on adding BgsWebsiteInfo");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
    }
}
