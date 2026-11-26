using System.Data;
using System.Data.Common;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Security;
using Sperry.MxS.Core.Common.Models.Results;

namespace Sperry.MxS.Core.Repository
{
    public class MxSAdminUserRepository : IMxSAdminUserRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly MxSArchiveDBConnectionInfo _mxSArchiveDBConnectionInfo;
        private const int RETRY_COUNT = 3;
        public MxSAdminUserRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo, MxSArchiveDBConnectionInfo mxSArchiveDBConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSAdminUserRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
            _mxSArchiveDBConnectionInfo = mxSArchiveDBConnectionInfo;
        }
        public List<AdminUser> GetAllAdminUsers()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<AdminUser> adminUserInformation = context.AdminUser.ToList();
                        return adminUserInformation;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting All AdminUsers");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public bool AddAdminUser(AdminUser adminUser)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                       AdminUser user = context.AdminUser.FirstOrDefault(s => s.Id == adminUser.Id);
                        if(user == null)
                        {
                            context.AdminUser.Add(adminUser);
                        }
                        else
                        {
                            context.AdminUser.Update(adminUser);
                        }                        
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Adding AdminUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        public bool RemoveAdminUser(AdminUser adminUser, ref bool isAdmin)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        AdminUser? user = context.AdminUser.FirstOrDefault(a => a.Id == adminUser.Id);
                        if (user != null)
                        {
                            if (user.IsDeletable)
                            {
                                context.AdminUser.Remove(adminUser);
                                int rowsAffected = context.SaveChanges();
                                return rowsAffected > 0;
                            }
                        }
                        else
                        {
                            isAdmin = false;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Removing AdminUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        public List<AdminUser> GetAdminUser(string emailid)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<AdminUser> result = context.AdminUser
                                                .Where(user => user.EmailId.Equals(emailid.ToLower()))
                                                .ToList();
                        return result;
                    }

                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting AdminUser");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public DataTable ExecuteSQLQuery(string sqlQuery, string databaseSource, ref ResultObject<DataTable> result)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    // Query based on selection: main or archive
                    if (databaseSource == "archive")
                    {
                        // Query archive database
                        MxSDatabaseConnectionInfo archiveConnectionInfo = new MxSDatabaseConnectionInfo
                        {
                            ConnectionString = _mxSArchiveDBConnectionInfo.ConnectionString
                        };
                        
                        DataTable archiveDbResult = ExecuteQueryOnDatabase(archiveConnectionInfo, sqlQuery);
                        _logger.LogInformation($"ExecuteSQLQuery: Retrieved {archiveDbResult?.Rows.Count ?? 0} rows from archive database");
                        return archiveDbResult;
                    }
                    else
                    {
                        // Query main database (default)
                        DataTable mainDbResult = ExecuteQueryOnDatabase(_mxSDatabaseConnectionInfo, sqlQuery);
                        _logger.LogInformation($"ExecuteSQLQuery: Retrieved {mainDbResult?.Rows.Count ?? 0} rows from main database");
                        return mainDbResult;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Executing SQL Query");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        
        private DataTable ExecuteQueryOnDatabase(MxSDatabaseConnectionInfo connectionInfo, string sqlQuery)
        {
            using (MxSDBContext context = new MxSDBContext(connectionInfo))
            {
                DbProviderFactory? dbFactory = DbProviderFactories.GetFactory(context.Database.GetDbConnection());
                DbCommand? command = dbFactory.CreateCommand();
                command.Connection = context.Database.GetDbConnection();
                command.CommandType = CommandType.Text;
                command.CommandText = sqlQuery;
                using (DbDataAdapter adapter = dbFactory.CreateDataAdapter())
                {
                    adapter.SelectCommand = command;
                    DataTable resultTable = new DataTable();
                    adapter.Fill(resultTable);
                    return resultTable;
                }
            }
        }
    }
}
