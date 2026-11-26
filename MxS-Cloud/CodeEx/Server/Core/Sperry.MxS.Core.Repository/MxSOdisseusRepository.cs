using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Odisseus;

namespace Sperry.MxS.Core.Repository
{
    public class MxSOdisseusRepository : IMxSOdisseusRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private const int RETRY_COUNT = 3;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public MxSOdisseusRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo,IHttpContextAccessor httpContextAccessor)
        {
            _logger = loggerFactory.CreateLogger<MxSOdisseusRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
            _httpContextAccessor = httpContextAccessor;
        }
        public OdisseusToolCodeData DownloadToolCode(Guid fileId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        OdisseusToolCodeData result = context.OdisseusToolCodeData
                                                      .FirstOrDefault(x => x.Id.Equals(fileId));
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting DownloadToolCode ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public OdisseusToolCode GetToolCodeMetaData(Guid fileId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        OdisseusToolCode? result = context.OdisseusToolCode
                                                   .FirstOrDefault(x => x.Id.Equals(fileId));
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting ToolCodeMetaData ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<OdisseusToolCode> GetAllToolCodeFiles()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<OdisseusToolCode> GetToolCodeFiles = context.OdisseusToolCode.ToList();
                        return GetToolCodeFiles;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting ToolCodeFiles ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<OdisseusToolCodeParams> GetAllToolCodeParamsById(Guid toolCodeId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<OdisseusToolCodeParams> result = context.OdisseusToolCodeParams
                                                              .Where(x => x.FileId == toolCodeId)
                                                              .ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting ToolCodeParamsById ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<OdisseusToolCodeParams> GetToolCodeParams(List<Guid> toolCodeIds)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<OdisseusToolCodeParams> result = context.OdisseusToolCodeParams.Where(x => toolCodeIds.Contains(x.FileId)).ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting ToolCodeParamsById ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<Guid> GetMissingToolCodeParamsIds(List<Guid> toolCodeIds)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<Guid> existingParamsIds = context.OdisseusToolCodeParams.Select(t => t.Id).ToList();

                        List<Guid> missingToolCodeIds = toolCodeIds.Except(existingParamsIds).ToList();
                        return missingToolCodeIds;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting tool code params id's");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<OdisseusToolCodeSection> GetAllOdisseusToolCodeSection()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<OdisseusToolCodeSection> ToolCodeSection = context.OdisseusToolCodeSection.ToList();
                        return ToolCodeSection;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting OdisseusToolCodeSection ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public OdisseusToolCode GetOdisseusToolCode(Guid fileId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        OdisseusToolCode? result = context.OdisseusToolCode
                                                  .FirstOrDefault(x => x.Id.Equals(fileId));
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting OdisseusToolCode ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<OdisseusToolCodeParams> GetAllOdisseusToolCodeParams(Guid fileId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<OdisseusToolCodeParams> result = context.OdisseusToolCodeParams.Where(i => i.FileId == fileId).ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting OdisseusToolCodeParams ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public OdisseusToolCodeData GetOdisseusToolCodeData(Guid fileId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        OdisseusToolCodeData? result = context.OdisseusToolCodeData
                                                       .FirstOrDefault(x => x.Id.Equals(fileId));
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting ToolCodeData ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool AddOdisseusToolCode(OdisseusToolCode odisseusToolCode, ref string message)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    OdisseusToolCode toolCode = GetOdisseusToolCode(odisseusToolCode.Id);
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (toolCode == null)
                        {
                            odisseusToolCode.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                            context.OdisseusToolCode.Add(odisseusToolCode);
                            int rowsAffected = context.SaveChanges();
                            return rowsAffected > 0;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on adding OdisseusToolCode ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool DeletetoolCodeFile(OdisseusToolCode toolCodeFile)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Remove(toolCodeFile);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting DeletetoolCodeFile ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool DeletetoolCodeFileData(OdisseusToolCodeData toolCodeFileData)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Remove(toolCodeFileData);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting DeletetoolCodeFileData ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        public bool SaveOdisseus(OdisseusToolCodeData odisseusToolCodeData)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Add(odisseusToolCodeData);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting Save OdisseusToolCodeData ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool SaveOdisseusToolCodeParams(OdisseusToolCodeParams odisseusToolCodeParams)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.Add(odisseusToolCodeParams);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting SaveOdisseusToolCodeParams ");
                }
            }
            //if (exception != null)
            //{
            //    throw exception;
            //}
            return false;
        }
    }
}
