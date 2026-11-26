using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Enums;
using System.Security.Permissions;
using DocumentFormat.OpenXml.Drawing;

namespace Sperry.MxS.Core.Repository
{
    public class MxSResourceGroupRepository : IMxSResourceGroupRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;
        public MxSResourceGroupRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSResourceGroupRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public List<ResourceGroup> GetResourcesByWell(Guid wellId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {

                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<ResourceGroup> resource = context.ResourceGroup
                                                       .Where(well => well.WellId.Equals(wellId))
                                                       .Include(item => item.AppUser)
                                                       .ToList();
                        return resource;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Getting Resources of well {wellId}");
                }

            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<ResourceGroup> GetResourcesAppUser(Guid wellId, Guid userId, MxSSecurityPermission permission)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<ResourceGroup> result = context.ResourceGroup
                                                      .Where(id => (id.WellId.Equals(wellId) && (id.AppUserId == userId)) && id.Permission == permission)
                                                      .ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Getting Resources of well {wellId}");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<ResourceGroup> GetResourcesByUser(Guid appUserId)
        {
            Exception exception = null;

            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<ResourceGroup> result = context.ResourceGroup
                                                     .Where(resource => resource.AppUserId.Equals(appUserId))
                                                     .ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetResourcesByUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool DeleteResource(ResourceGroup resourcegroup)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Remove(resourcegroup);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Getting Resources of well ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool AddResource(ResourceGroup resourcegroup)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        ResourceGroup resourceGroup = context.ResourceGroup.FirstOrDefault(rg => rg.Id.Equals(resourcegroup.Id));
                        if (resourceGroup == null)
                        {
                            context.Add(resourcegroup);
                            int rowsAffected = context.SaveChanges();
                            return rowsAffected > 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Getting Add Resources of well ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public List<ResourceGroup> GetResourceGroup(Guid wellId, MxSSecurityPermission permission)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<ResourceGroup> resource = context.ResourceGroup
                                                       .Where(well => well.WellId.Equals(wellId) && well.Permission.Equals(permission)).ToList();
                        return resource;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error on Getting Resources of well {wellId}");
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
