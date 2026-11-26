using System.Linq.Expressions;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Template;

namespace Sperry.MxS.Core.Repository
{
    public class MxSExportImportRepository : IMxSExportImportRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly int RETRY_COUNT = 3;
        public MxSExportImportRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSExportImportRepository>();
            this._mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }
        public List<ExportImportTemplateInformation> GetExportImportTemplateInformation(Expression<Func<ExportImportTemplateInformation, bool>> where)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<ExportImportTemplateInformation> templates = context.ExportImportTemplateInformation.Where(where).ToList();
                        return templates;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Getting ExportImportTemplateInformation");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }
        public bool SaveExportImportTemplateInformation(ExportImportTemplateInformation templateConfiguration)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        ExportImportTemplateInformation? existingtemplate = context.ExportImportTemplateInformation.Where(templateId => templateId.Id.Equals(templateConfiguration.Id)).FirstOrDefault();

                        if (existingtemplate == null)
                        {
                            context.ExportImportTemplateInformation.Add(templateConfiguration);
                        }
                        else
                        {
                            context.ExportImportTemplateInformation.Update(templateConfiguration);
                        }
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0 ? true : false;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Saving ExportImportTemplateInformation");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        public bool DeleteExportImportTemplate(ExportImportTemplateInformation template)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.ExportImportTemplateInformation.Remove(template);
                        int rowsAffected = context.SaveChanges();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Removing ExportImportTemplate");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }
        public ExportImportTemplateInformation GetExportImportTemplateInformation(Guid id)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        ExportImportTemplateInformation data = context.ExportImportTemplateInformation.FirstOrDefault(x => x.Id.Equals(id));
                        return data;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting TemplateInformation ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public string GetImportTemplateName(Guid importId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ExportImportTemplateInformation.Where(x => x.Id.Equals(importId)).Select(x => x.TemplateName).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting TemplateInformation ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public string GetExportTemplateName(Guid exportId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        return context.ExportImportTemplateInformation.Where(x => x.Id.Equals(exportId)).Select(x => x.TemplateName).FirstOrDefault();
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting TemplateInformation ");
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
