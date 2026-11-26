using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.UserState;

namespace Sperry.MxS.Core.Repository
{
    public class MxSUserStateRepository : IMxSUserStateRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;

        public MxSUserStateRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSUserStateRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public UserStateResponse GetUserState(string email)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var userState = context.UserState
                            .AsNoTracking()
                            .FirstOrDefault(u => u.Email == email);

                        if (userState == null)
                        {
                            return null;
                        }

                        var wellStates = context.WellState
                            .AsNoTracking()
                            .Where(w => w.UserStateId == userState.Id)
                            .ToList();

                        var response = new UserStateResponse
                        {
                            Email = userState.Email,
                            GlobalSettings = userState.StateJson ?? "{}",
                            LastUpdated = userState.LastUpdated,
                            WellSettings = wellStates.Select(w => new WellStateInfo
                            {
                                WellId = w.WellId,
                                Settings = w.StateJson,
                                LastUpdated = w.LastUpdated
                            }).ToList()
                        };

                        return response;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error getting user state for {email}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }

            return null;
        }

        public UserState GetGlobalState(string email)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var userState = context.UserState
                            .AsNoTracking()
                            .FirstOrDefault(u => u.Email == email);

                        return userState;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error getting global state for {email}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }

            return null;
        }

        public WellState GetWellState(string email, Guid wellId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var userState = context.UserState
                            .AsNoTracking()
                            .FirstOrDefault(u => u.Email == email);

                        if (userState == null)
                        {
                            return null;
                        }

                        var wellState = context.WellState
                            .AsNoTracking()
                            .FirstOrDefault(w => w.UserStateId == userState.Id && w.WellId == wellId);

                        return wellState;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error getting well state for {email}, wellId: {wellId}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }

            return null;
        }

        public List<WellState> GetAllWellStates(string email)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var userState = context.UserState
                            .AsNoTracking()
                            .FirstOrDefault(u => u.Email == email);

                        if (userState == null)
                        {
                            return new List<WellState>();
                        }

                        var wellStates = context.WellState
                            .AsNoTracking()
                            .Where(w => w.UserStateId == userState.Id)
                            .ToList();

                        return wellStates;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error getting all well states for {email}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }

            return new List<WellState>();
        }

        public bool SaveGlobalState(string email, string settings)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var userState = context.UserState
                            .FirstOrDefault(u => u.Email == email);

                        if (userState == null)
                        {
                            // Create new UserState
                            userState = new UserState
                            {
                                Email = email,
                                StateJson = settings,
                                CreatedDate = DateTime.UtcNow,
                                LastUpdated = DateTime.UtcNow
                            };
                            context.UserState.Add(userState);
                        }
                        else
                        {
                            // Update existing
                            userState.StateJson = settings;
                            userState.LastUpdated = DateTime.UtcNow;
                            context.UserState.Update(userState);
                        }

                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error saving global state for {email}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }

            return false;
        }

        public bool SaveWellState(string email, Guid wellId, string settings)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        // Ensure UserState exists first
                        var userState = context.UserState
                            .FirstOrDefault(u => u.Email == email);

                        if (userState == null)
                        {
                            // Create parent UserState first
                            userState = new UserState
                            {
                                Email = email,
                                StateJson = "{}",
                                CreatedDate = DateTime.UtcNow,
                                LastUpdated = DateTime.UtcNow
                            };
                            context.UserState.Add(userState);
                            context.SaveChanges();
                        }

                        // Now save WellState
                        var wellState = context.WellState
                            .FirstOrDefault(w => w.UserStateId == userState.Id && w.WellId == wellId);

                        if (wellState == null)
                        {
                            // Create new WellState
                            wellState = new WellState
                            {
                                UserStateId = userState.Id,
                                WellId = wellId,
                                StateJson = settings,
                                CreatedDate = DateTime.UtcNow,
                                LastUpdated = DateTime.UtcNow
                            };
                            context.WellState.Add(wellState);
                        }
                        else
                        {
                            // Update existing
                            wellState.StateJson = settings;
                            wellState.LastUpdated = DateTime.UtcNow;
                            context.WellState.Update(wellState);
                        }

                        // Update parent LastUpdated
                        userState.LastUpdated = DateTime.UtcNow;
                        context.UserState.Update(userState);

                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error saving well state for {email}, wellId: {wellId}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }

            return false;
        }

        public bool DeleteUserState(string email)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var userState = context.UserState
                            .FirstOrDefault(u => u.Email == email);

                        if (userState == null)
                        {
                            return false;
                        }

                        // CASCADE delete will automatically remove all WellStates
                        context.UserState.Remove(userState);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error deleting user state for {email}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }

            return false;
        }

        public bool DeleteWellState(string email, Guid wellId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var userState = context.UserState
                            .FirstOrDefault(u => u.Email == email);

                        if (userState == null)
                        {
                            return false;
                        }

                        var wellState = context.WellState
                            .FirstOrDefault(w => w.UserStateId == userState.Id && w.WellId == wellId);

                        if (wellState == null)
                        {
                            return false;
                        }

                        context.WellState.Remove(wellState);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error deleting well state for {email}, wellId: {wellId}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }

            return false;
        }

        public bool CleanupUserStateIfOld(string email, int daysOld)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        DateTime cutoffDate = DateTime.UtcNow.AddDays(-daysOld);

                        var userState = context.UserState
                            .FirstOrDefault(u => u.Email == email && u.LastUpdated < cutoffDate);

                        if (userState == null)
                        {
                            // User doesn't exist OR data is not old enough
                            _logger.LogInformation($"No cleanup needed for {email} - either no state exists or data is within {daysOld} days threshold");
                            return false;
                        }

                        // CASCADE delete will automatically remove all WellStates
                        context.UserState.Remove(userState);
                        int rowsAffected = context.SaveChanges();

                        if (rowsAffected > 0)
                        {
                            _logger.LogInformation($"Cleaned up user state for {email} (last updated: {userState.LastUpdated}, older than {daysOld} days)");
                            return true;
                        }

                        return false;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error cleaning up user state for {email}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }

            return false;
        }

        public List<WellStateListItem> GetWellsWithState(string email)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        var userState = context.UserState
                            .AsNoTracking()
                            .FirstOrDefault(u => u.Email == email);

                        if (userState == null)
                        {
                            return new List<WellStateListItem>();
                        }

                        var wellsWithState = (from ws in context.WellState
                                             join w in context.Well on ws.WellId equals w.Id
                                             where ws.UserStateId == userState.Id
                                             select new WellStateListItem
                                             {
                                                 WellId = ws.WellId,
                                                 WellName = w.Name,
                                                 LastUpdated = ws.LastUpdated
                                             })
                                             .OrderBy(x => x.WellName)
                                             .ToList();

                        return wellsWithState;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, $"Error getting wells with state for {email}");
                }
            }

            if (exception != null)
            {
                throw exception;
            }

            return new List<WellStateListItem>();
        }
    }
}
