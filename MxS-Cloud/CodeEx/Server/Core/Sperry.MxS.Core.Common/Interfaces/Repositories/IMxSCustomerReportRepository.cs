using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSCustomerReportRepository
    {
        CustomerReport GetCustomerReport(Guid wellId);
       
        CustomerReportData DownloadReport(Guid wellId);

        CustomerReportTemplateData DownloadTemplate(Guid templateId);

        CustomerReportTemplate GetReportTemplate(Guid templateId);
        bool DeleteImages(Guid wellId);

        CustomerImages GetImages(Guid wellId,string ImageName);

        bool SaveCustomerReportTemplate(CustomerReportTemplate reportData);

        List<CustomerReportTemplate> GetCustomerReportList(MxSCustomerReportTemplateType master);

        CustomerReportTemplateData GetCustomerReportTemplateDataById(Guid id);

        List<CustomerImages> GetAllImages(Guid storeId);

        bool SaveCustomerReportData(CustomerReportData reportData);

        bool SaveCustomerReport(CustomerReport customerReport);

        bool SaveCustomerReportTemplateData(CustomerReportTemplateData reportData);

        bool DeleteReportTemplate(CustomerReportTemplate template);

        bool DeleteReportTemplateData(CustomerReportTemplateData templateData);

        bool DeleteTemplateData(CustomerReportTemplateData template);

        bool AddImage(CustomerImages image);

        bool UpdateImage(CustomerImages image);
    }
}
