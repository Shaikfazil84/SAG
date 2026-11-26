using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Template;

namespace Sperry.MxS.Core.Repository
{
    public class MxSBGSHypercubeRepository : IMxSBGSHypercubeRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;

        public MxSBGSHypercubeRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSBGSHypercubeRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public HypercubeWebsiteInfo GetHypercubeWebSite(Guid hypercubeId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        HypercubeWebsiteInfo info = context.HypercubeWebsiteInfo
                                                   .FirstOrDefault(website => website.Id.Equals(hypercubeId));
                        return info;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting HypercubeWebsite");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<HypercubeWebsiteInfo> GetAllHypercubeWebSites()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<HypercubeWebsiteInfo> infos = context.HypercubeWebsiteInfo.ToList();
                        return infos;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting HypercubeWebsites");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool AddHypercubeWebSite(HypercubeWebsiteInfo hypercubeWebsite)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        HypercubeWebsiteInfo? hypercubeWebsiteInfo = context.HypercubeWebsiteInfo.Where(hypercubeId => hypercubeId.Id.Equals(hypercubeWebsite.Id)).FirstOrDefault();
                        if (hypercubeWebsiteInfo == null)
                        {
                            context.HypercubeWebsiteInfo.Add(hypercubeWebsite);
                        }
                        else
                        {
                            context.HypercubeWebsiteInfo.Update(hypercubeWebsite);
                        }
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting AddHypercubeWebSite");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool DeleteHypercubeWebSite(HypercubeWebsiteInfo hypercubeWebsite)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Remove(hypercubeWebsite);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting AddHypercubeWebSite");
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
