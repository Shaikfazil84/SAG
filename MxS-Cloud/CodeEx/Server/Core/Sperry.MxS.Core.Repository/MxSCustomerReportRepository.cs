using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Models.Comms;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Results;
using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Helpers;

namespace Sperry.MxS.Core.Repository
{
    public class MxSCustomerReportRepository : IMxSCustomerReportRepository
    {
        private readonly ILogger _logger;
        private readonly MxSDatabaseConnectionInfo _mxSDatabaseConnectionInfo;
        private readonly IHttpContextAccessor _httpContextAccessor;


        public MxSCustomerReportRepository(ILoggerFactory loggerFactory, MxSDatabaseConnectionInfo mxSDatabaseConnectionInfo, IHttpContextAccessor httpContextAccessor)
        {
            _logger = loggerFactory.CreateLogger<MxSCustomerReportRepository>();
            _mxSDatabaseConnectionInfo = mxSDatabaseConnectionInfo;
            _httpContextAccessor = httpContextAccessor;
        }

        public const int RETRY_COUNT = 3;
        public CustomerReport GetCustomerReport(Guid wellId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        CustomerReport result = context.CustomerReport.Where(obj => obj.WellId == wellId).FirstOrDefault();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetCustomerReportId");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;

        }

        public CustomerReportTemplate GetReportTemplate(Guid templateId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        CustomerReportTemplate result = context.CustomerReportTemplate.Where(i => i.Id == templateId).FirstOrDefault();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting ReportTemplate");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public CustomerReportData DownloadReport(Guid wellId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        CustomerReportData result = context.CustomerReportData.Where(obj => obj.WellId == wellId).FirstOrDefault();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting DownloadCustomerReport");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public CustomerReportTemplateData DownloadTemplate(Guid templateId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        CustomerReportTemplateData result = context.CustomerReportTemplateData.Where(obj => obj.Id == templateId).FirstOrDefault();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting DownloadTemplate");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<CustomerImages> GetImageByIdAndImageName(Guid wellId, string imageName)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<CustomerImages> result = context.CustomerImage.Where(obj => obj.WellId == wellId && obj.FileName == imageName).ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetImageByIdAndImageName");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;

        }

        public CustomerReportTemplateData GetCustomerReportTemplateDataById(Guid id)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        CustomerReportTemplateData result = context.CustomerReportTemplateData.Where(obj => obj.Id == id).FirstOrDefault();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetCustomerReportTemplateDataById");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool DeleteImages(Guid wellId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<CustomerImages> customerImages = context.CustomerImage.Where(obj => obj.WellId == wellId).ToList();
                        foreach (CustomerImages customerImage in customerImages)
                        {
                            context.CustomerImage.Remove(customerImage);
                        }
                        int rowsAffected = context.SaveChanges();
                        bool result = rowsAffected > 0 ? true : false;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Deleting image");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;

        }

        public bool DeleteReportTemplate(CustomerReportTemplate template)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (template != null)
                        {
                            context.CustomerReportTemplate.Remove(template);
                            int rowsAffected = context.SaveChanges();
                            bool result = rowsAffected > 0 ? true : false;
                            return result;
                        }
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Deleting DeleteReportTemplate");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool DeleteTemplateData(CustomerReportTemplateData template)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (template != null)
                        {
                            context.CustomerReportTemplateData.Remove(template);
                            int rowsAffected = context.SaveChanges();
                            bool result = rowsAffected > 0 ? true : false;
                            return result; ;
                        }
                    }

                    return false;
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Deleting DeleteReportTemplateData");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;

        }

        public CustomerImages GetImages(Guid wellId, string ImageName)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        CustomerImages result = context.CustomerImage.Where(i => i.WellId == wellId && i.FileName == ImageName).FirstOrDefault();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetAllImage");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public bool SaveCustomerReportData(CustomerReportData reportData)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (reportData != null)
                        {
                            reportData.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                            CustomerReportData existingReportData = context.CustomerReportData.FirstOrDefault(i => i.Id == reportData.Id);
                            if (existingReportData != null)
                            {
                                context.CustomerReportData.Update(reportData);
                            }
                            else
                            {
                                context.CustomerReportData.Add(reportData);
                            }
                            int rowsAffected = context.SaveChanges();
                            bool result = rowsAffected > 0 ? true : false;
                            return result;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting SaveCustomerReport");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool SaveCustomerReport(CustomerReport reportData)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (reportData != null)
                        {
                            reportData.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                            CustomerReport existingReport = context.CustomerReport.FirstOrDefault(x => x.Id == reportData.Id);
                            if (existingReport != null)
                            {
                                context.CustomerReport.Update(reportData);
                            }
                            else
                            {
                                context.CustomerReport.Add(reportData);
                            }
                            int rowsAffected = context.SaveChanges();
                            bool result = rowsAffected > 0 ? true : false;
                            return result;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting SaveCustomerReport ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;

        }
        public bool SaveCustomerReportTemplate(CustomerReportTemplate reportData)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (reportData != null)
                        {
                            reportData.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                            context.CustomerReportTemplate.Add(reportData);
                            int rowsAffected = context.SaveChanges();
                            bool result = rowsAffected > 0 ? true : false;
                            return result;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting SaveCustomerReportTemplate ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool SaveCustomerReportTemplateData(CustomerReportTemplateData reportData)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (reportData != null)
                        {
                            reportData.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                            context.CustomerReportTemplateData.Add(reportData);
                            int rowsAffected = context.SaveChanges();
                            bool result = rowsAffected > 0 ? true : false;
                            return result;
                        }

                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting SaveCustomerReportTemplateData ");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;

        }

        public bool AddImage(CustomerImages image)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if(image != null)
                        {
                            image.UpdateBaseProperties(RequestInfoHelper.GetEmailFromContextAccessor(_httpContextAccessor), true);
                            context.CustomerImage.Add(image);
                            int rowsAffected = context.SaveChanges();
                            bool result = rowsAffected > 0 ? true : false;
                            return result;
                        }
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on add image");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public bool UpdateImage(CustomerImages image)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        context.CustomerImage.Update(image);
                        int rowsAffected = context.SaveChanges();
                        bool result = rowsAffected > 0 ? true : false;
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on update image");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return false;
        }

        public List<CustomerReportTemplate> GetCustomerReportList(MxSCustomerReportTemplateType master)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<CustomerReportTemplate> result = context.CustomerReportTemplate.Where(i => master.ToString().Equals(i.TemplateType)).ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetCustomerReportById");
                }
            }
            if (exception != null)
            {
                throw exception;
            }
            return null;
        }

        public List<CustomerImages> GetAllImages(Guid storeId)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        List<CustomerImages> result = context.CustomerImage.Where(obj => obj.WellId == storeId).ToList();
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on getting GetAllImages");
                }
                if (exception != null)
                {
                    throw exception;
                }
            }
            return null;
        }

        public bool DeleteReportTemplateData(CustomerReportTemplateData template)
        {
            Exception exception = null;
            for (int i = 0; i < RETRY_COUNT; i++)
            {
                try
                {
                    using (MxSDBContext context = new MxSDBContext(_mxSDatabaseConnectionInfo))
                    {
                        if (template != null)
                        {
                            context.CustomerReportTemplateData.Remove(template);

                        }
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    exception = ex;
                    _logger.LogCritical(0, ex, "Error on Deleting DeleteReportTemplateData");
                }
                if (exception != null)
                {
                    throw exception;
                }
            }
            return false;

        }

    }
}
