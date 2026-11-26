using System.Data;
using System.Data.Common;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Enums;

namespace Sperry.MxS.Core.Repository
{
    public class MxsMxSAuthUserRepository : IMxsMxSAuthUserRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private const int RETRY_COUNT = 3;
        
        public MxsMxSAuthUserRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxsMxSAuthUserRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }
        
        public List<MxSAuthUser> GetAllMxSAuthUsers()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<MxSAuthUser> mxsAuthUsers = context.MxSAuthUser.ToList();
                        return mxsAuthUsers;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting All MxSAuthUsers");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        
        public bool AddMxSAuthUser(MxSAuthUser mxsAuthUser)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        MxSAuthUser user = context.MxSAuthUser.FirstOrDefault(s => s.Id == mxsAuthUser.Id);
                        if(user == null)
                        {
                            context.MxSAuthUser.Add(mxsAuthUser);
                        }
                        else
                        {
                            context.MxSAuthUser.Update(mxsAuthUser);
                        }                        
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Adding MxSAuthUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        
        public bool RemoveMxSAuthUser(MxSAuthUser mxsAuthUser, ref bool isAuthUser)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        MxSAuthUser? user = context.MxSAuthUser.FirstOrDefault(a => a.Id == mxsAuthUser.Id);
                        if (user != null)
                        {
                            if (user.IsDeletable)
                            {
                                context.MxSAuthUser.Remove(mxsAuthUser);
                                int rowsAffected = context.SaveChanges();
                                return rowsAffected > 0;
                            }
                        }
                        else
                        {
                            isAuthUser = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Removing MxSAuthUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        
        public bool UpdateMxSAuthUser(MxSAuthUser mxsAuthUser)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.MxSAuthUser.Update(mxsAuthUser);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Updating MxSAuthUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        
        public List<MxSAuthUser> GetMxSAuthUser(string emailid)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<MxSAuthUser> result = context.MxSAuthUser
                                                .Where(user => user.EmailId.Equals(emailid.ToLower()))
                                                .ToList();
                        return result;
                    }

                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting MxSAuthUser by email");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        
        public List<MxSAuthUser> GetMxSAuthUsersByRole(MxSAuthRole role)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<MxSAuthUser> result = context.MxSAuthUser
                                                .Where(user => user.AuthRole == role && user.IsActive)
                                                .ToList();
                        return result;
                    }

                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting MxSAuthUser by role");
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