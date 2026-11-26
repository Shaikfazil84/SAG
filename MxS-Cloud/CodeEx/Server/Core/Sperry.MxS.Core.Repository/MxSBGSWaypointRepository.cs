using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models;

namespace Sperry.MxS.Core.Repository
{
    public class MxSBGSWaypointRepository : IMxSBGSWaypointRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private const int RETRY_COUNT = 3;

        public MxSBGSWaypointRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSBGSWaypointRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public List<BGSWaypoint> GetAllBGSWaypoint()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<BGSWaypoint> result = context.BGSWaypoint.ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting bgsWaypoint");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public List<BGSWaypoint> GetBGSWaypoint(Guid bgsWaypointSummaryId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<BGSWaypoint> getData = context.BGSWaypoint
                                                   .Where(x => x.Summary_Id == bgsWaypointSummaryId)
                                                   .ToList();
                        return getData;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting bgsWaypointId");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool AddBgsWaypointsSummary(BGSWaypointsSummary bgsWaypointsSummary)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Add(bgsWaypointsSummary);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting add bgsWaypointSummary"); ;
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public List<BGSWaypointsSummary> GetAllBGSWaypointSummary()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<BGSWaypointsSummary> data = context.BGSWaypointsSummary
                                                        .Include(a => a.Waypoints)
                                                        .ToList();
                        return data;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetAllBGSWaypointSummary");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
    }
}
