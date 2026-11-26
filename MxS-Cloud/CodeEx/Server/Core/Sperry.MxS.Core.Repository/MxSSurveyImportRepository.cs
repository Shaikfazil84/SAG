using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.Template;

namespace Sperry.MxS.Core.Repository
{
    public class MxSSurveyImportRepository : IMxSSurveyImportRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private const int RETRY_COUNT = 3;

        public MxSSurveyImportRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo)
        {
            _logger = loggerFactory.CreateLogger<MxSSurveyImportRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
        }

        public ExportImportTemplateInformation GetImportTemplateI(Guid id)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        ExportImportTemplateInformation getData = context.ExportImportTemplateInformation.FirstOrDefault(x => x.Id == id);
                        return getData;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetImportTemplateI");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<ExportImportTemplateInformation> GetAllImportTemplateI()
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<ExportImportTemplateInformation> result = context.ExportImportTemplateInformation.ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetAllImportTemplateI");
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
