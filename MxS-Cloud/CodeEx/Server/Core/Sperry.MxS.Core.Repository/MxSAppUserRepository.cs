using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Security;

namespace Sperry.MxS.Core.Repository
{
    public class MxSAppUserRepository : IMxSAppUserRepository
    {
        private readonly int RETRY_COUNT = 3;
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;

        public MxSAppUserRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSAppUserRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }
        public AppUser GetAppUser(MxSUser user)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.AppUser.FirstOrDefault(x => (x.NetworkId != null && x.Email != null)
                                                                && (x.Email.ToLower().Equals(user.Email.ToLower()) || x.NetworkId.ToLower().Equals(user.NetworkId.ToLower())));
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting AppUser ");
                }

            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public bool AddAppUser(AppUser appUser)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Add(appUser);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on adding AppUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        public List<AppUser> GetAppUser(MxSUserType userType)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.AppUser.Where(appUser => appUser.UserType.Equals(userType)).ToList();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting AppUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public List<AppUser> GetAll3MWDUsers()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        // Get users from AppUser table with UserType.External
                        List<AppUser> appUsers = context.AppUser
                                                .Where(user => user.UserType.Equals(MxSUserType.External))
                                                .ToList();
                        
                        // Get users from MxSAuthUser table with AuthRole.MWD
                        List<MxSAuthUser> mxsAuthUsers = context.MxSAuthUser
                                                .Where(user => user.AuthRole == MxSAuthRole.MWD && user.IsActive)
                                                .ToList();
                        
                        // Track new users to add
                        List<AppUser> newUsers = new List<AppUser>();
                        
                        // Convert MxSAuthUser to AppUser and add to result
                        foreach (var authUser in mxsAuthUsers)
                        {
                            // Check if this user is not already in the appUsers list (by email or networkId)
                            bool exists = appUsers.Any(au => 
                                (au.Email != null && authUser.EmailId != null && au.Email.ToLower() == authUser.EmailId.ToLower()) ||
                                (au.NetworkId != null && authUser.NetworkId != null && au.NetworkId.ToLower() == authUser.NetworkId.ToLower()));
                            
                            if (!exists)
                            {
                                string firstName = null;
                                string lastName = null;
                                
                                // Determine which field to use for name extraction (NetworkId preferred, EmailId as fallback)
                                string nameSource = !string.IsNullOrWhiteSpace(authUser.NetworkId) 
                                    ? authUser.NetworkId 
                                    : authUser.EmailId?.Split('@')[0];
                                
                                // Parse name from the source
                                if (!string.IsNullOrWhiteSpace(nameSource))
                                {
                                    var nameParts = nameSource.Split(new[] { '.', '_', '-' }, StringSplitOptions.RemoveEmptyEntries);
                                    if (nameParts.Length > 0)
                                    {
                                        firstName = nameParts[0];
                                        if (nameParts.Length > 1)
                                        {
                                            lastName = string.Join(" ", nameParts.Skip(1));
                                        }
                                    }
                                    else
                                    {
                                        firstName = nameSource;
                                    }
                                }
                                
                                var newAppUser = new AppUser
                                {
                                    NetworkId = authUser.NetworkId,
                                    Email = authUser.EmailId,
                                    FirstName = firstName,
                                    LastName = lastName,
                                    IsActive = authUser.IsActive,
                                    UserType = MxSUserType.External,
                                    Status = MxSResourceStatus.Active,
                                    LastLoginDate = DateTime.Now
                                };
                                
                                // Set audit fields using the UpdateUser method from DataModelBase
                                newAppUser.UpdateUser(authUser.CreatedBy ?? "System", isUpdateCreater: true);
                                
                                // Add to temporary list
                                newUsers.Add(newAppUser);
                            }
                        }
                        
                        // Try to save new users to database if any exist
                        if (newUsers.Any())
                        {
                            try
                            {
                                foreach (var newUser in newUsers)
                                {
                                    context.AppUser.Add(newUser);
                                }
                                context.SaveChanges();
                                
                                // Only add to result list after successful save
                                appUsers.AddRange(newUsers);
                            }
                            catch (Exception ex)
                            {
                                // Log the error but don't throw - we still want to return existing users
                                _logger.LogCritical(ex, "Error saving new MWD users to AppUser table. Returning existing users only.");
                            }
                        }
                        
                        return appUsers;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetAll3MWDUsers");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public List<AppUser> GetAppUserDetails(bool isActive)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<AppUser> result = context.AppUser
                                                .Where(user => user.IsActive.Equals(isActive) && user.UserType == MxSUserType.External)
                                                .ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetAppUserDetails");
                }   
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public AppUser GetAppUser(Guid userId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        AppUser? result = context.AppUser.FirstOrDefault(user => user.Id.Equals(userId));
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting AppUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public bool UpdateUsersStatus(Guid userId, bool isActive)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        AppUser? user = context.AppUser.FirstOrDefault(user => user.Id.Equals(userId));
                        if (user != null)
                        {
                            user.IsActive = isActive;
                            context.AppUser.Update(user);
                            int rowsAffected = context.SaveChanges();
                            bool result = rowsAffected > 0 ? true : false;
                            return result;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting AppUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        public List<AppUser>? GetAllWellsMappedFor3MWDUser(Guid userId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<AppUser> result = context.AppUser
                                               .Where(user => user.UserType.Equals(MxSUserType.External))
                                               .ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetAll3MWDUsers");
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
