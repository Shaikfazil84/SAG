using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSCustomerReportService
    {
        ResultObject<CustomerReport> GetCustomerReport(Guid wellid);

        ResultObject<CustomerReportData> DownloadReport(Guid wellid);

        ResultObject<CustomerReportTemplate> GetReportTemplate(Guid idtemplateId);

        ResultObject<CustomerReportTemplateData> DownloadTemplate(Guid templateId);

        ResultObject<CustomerImages> GetImage(Guid wellId, string ImageName);

        ResultObject<Guid> AddTemplate(CustomerReportTemplate customerReportTemplate,string userName);

        //ResultObject<Guid> UploadTemplate(CustomerReportTemplateData templateData);

        //ResultObject<Guid> UploadCustomerImages(CustomerImages customerImage);

        ResultObject<Guid> Upload(Guid wellId, JobRequest request);

        ResultObject<List<CustomerReportTemplate>> GetSubReportTemplates();

        ResultObject<List<CustomerReportTemplate>> GetMasterTemplates();

        ResultObject<bool> DeleteTemplate(Guid templateId);

        ResultObject<List<CustomerImages>> GetAllCustomerImages(Guid storeId);

        ResultObject<bool> DeleteImages(Guid wellId);

        ResultObject<bool> SaveCustomerReportData(CustomerReportData customerReportData);

        ResultObject<bool> SaveCustomerReport(CustomerReport customerReport);
    }
}
