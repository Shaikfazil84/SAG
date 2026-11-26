using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.DataProvider.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSCustomerReportService : IMxSCustomerReportService
    {
        private readonly IMxSCustomerReportRepository _customerReportRepository;
        private readonly IMxSClientRealtimeservice _clientRealtimeservice;

        public MxSCustomerReportService(IMxSCustomerReportRepository customerReportRepository, IMxSClientRealtimeservice clientRealtimeservice)
        {
            _customerReportRepository = customerReportRepository;
            _clientRealtimeservice = clientRealtimeservice;
        }

        public ResultObject<CustomerReport> GetCustomerReport(Guid wellid)
        {
            ResultObject<CustomerReport> result = new ResultObject<CustomerReport>();
            CustomerReport report = _customerReportRepository.GetCustomerReport(wellid);
            if (report != null)
            {
                if (report.TemplateId.HasValue)
                {
                    var templateResponse = GetReportTemplate(report.TemplateId.Value);
                    report.TemplateName = templateResponse.Success ? templateResponse.Data.TemplateName : null;
                }
                result.Data = report;
            }
            else
            {
                result.AddError($"Report Not found for well id {wellid}");
            }
            return result;
        }

        public ResultObject<CustomerReportData> DownloadReport(Guid wellId)
        {
            ResultObject<CustomerReportData> result = new ResultObject<CustomerReportData>();
            CustomerReportData report = _customerReportRepository.DownloadReport(wellId);
            if (report != null)
            {
                result.Data = report;
            }
            else
            {
                result.AddError($"Report Not found for well id {wellId}");
            }
            return result;
        }

        public ResultObject<CustomerReportTemplateData> DownloadTemplate(Guid templateId)
        {
            ResultObject<CustomerReportTemplateData> result = new ResultObject<CustomerReportTemplateData>();
            CustomerReportTemplateData templateData = _customerReportRepository.DownloadTemplate(templateId);
            if (templateData != null)
            {
                result.Data = templateData;
            }
            else
            {
                result.AddMessage($"Download Template is not found");
            }
            return result;
        }

        public ResultObject<CustomerReportTemplate> GetReportTemplate(Guid templateId)
        {
            ResultObject<CustomerReportTemplate> result = new ResultObject<CustomerReportTemplate>();
            CustomerReportTemplate template = _customerReportRepository.GetReportTemplate(templateId);
            if (template != null)
            {
                result.Data = template;
            }
            else
            {
                result.AddError($"Template Not found for id {templateId}");
            }
            return result;
        }

        public ResultObject<bool> DeleteImages(Guid wellId)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            bool images = _customerReportRepository.DeleteImages(wellId);
            if (!images)
            {
                result.AddMessage($"Images are not found for well {wellId}");
            }
            else
            {
                result.AddMessage("Images are deleted Successfully");
            }
            return result;
        }

        public ResultObject<CustomerImages> GetImage(Guid wellId, string ImageName)
        {
            ResultObject<CustomerImages> result = new ResultObject<CustomerImages>();
            CustomerImages customerImages = _customerReportRepository.GetImages(wellId, ImageName);
            if (customerImages != null)
            {
                result.Data = customerImages;
            }
            else
            {
                result.AddError($"{customerImages} Image not found for well {wellId} ");
            }
            return result;
        }

        public ResultObject<Guid> AddTemplate(CustomerReportTemplate customerReportTemplate, string userName)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            bool template = _customerReportRepository.SaveCustomerReportTemplate(customerReportTemplate);
            if (template != null)
            {
                result.Data = customerReportTemplate.Id;
            }
            else
            {
                result.AddError($"Error on adding a report template {customerReportTemplate.TemplateName}");
            }
            _clientRealtimeservice.BroadcastAdminUpdate(customerReportTemplate.Id, MxSUpdateType.CustomerReportTemplate, MxSUpdateActionType.Save);
            return result;
        }

        public ResultObject<Guid> UploadTemplate(CustomerReportTemplateData templateData)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            bool template = _customerReportRepository.SaveCustomerReportTemplateData(templateData);
            if (template != null)
            {
                result.Data = templateData.Id;
            }
            else
            {
                result.AddError($"Error in uploading template file");
            }
            return result;
        }

        public ResultObject<Guid> UploadCustomerImages(CustomerImages customerImage)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            ResultObject<CustomerImages> getImageResult = GetImage(customerImage.WellId, customerImage.FileName);
            if (getImageResult.Success)
            {
                getImageResult.Data.UpdateFrom(customerImage);
                _customerReportRepository.UpdateImage(getImageResult.Data);
            }
            else
            {
                _customerReportRepository.AddImage(customerImage);
            }
            result.Data = customerImage.Id;
            return result;
        }

        public ResultObject<List<CustomerReportTemplate>> GetMasterTemplates()
        {
            ResultObject<List<CustomerReportTemplate>> result = new ResultObject<List<CustomerReportTemplate>>();
            List<CustomerReportTemplate> templates = _customerReportRepository.GetCustomerReportList(MxSCustomerReportTemplateType.Master).ToList();
            if (templates != null)
            {
                result.Data = templates;
            }
            else
            {
                result.AddError("Error on getting the master template");
            }
            return result;
        }

        public ResultObject<List<CustomerReportTemplate>> GetSubReportTemplates()
        {
            ResultObject<List<CustomerReportTemplate>> result = new ResultObject<List<CustomerReportTemplate>>();
            List<CustomerReportTemplate> templates = _customerReportRepository.GetCustomerReportList(MxSCustomerReportTemplateType.SubReport).ToList();
            if (templates != null)
            {
                result.Data = templates;
            }
            else
            {
                result.AddError("Error on getting the SubReport template");
            }

            return result;
        }

        public ResultObject<bool> DeleteTemplate(Guid templateId)
        {
            var result = new ResultObject<bool>();

            var template = _customerReportRepository.GetReportTemplate(templateId);
            if (template != null)
            {
                _customerReportRepository.DeleteReportTemplate(template);

                var templateData = _customerReportRepository.GetCustomerReportTemplateDataById(templateId);
                if (templateData != null)
                {
                    _customerReportRepository.DeleteTemplateData(templateData);
                }
            }
            else
            {
                result.AddError($"Template not found  {templateId}");
            }
          //  _clientRealtimeservice.BroadcastAdminUpdate(templateId, MxSUpdateType.CustomerReportTemplate, MxSUpdateActionType.Delete);
            return result;
        }

        public ResultObject<List<CustomerImages>> GetAllCustomerImages(Guid storeId)
        {
            ResultObject<List<CustomerImages>> result = new ResultObject<List<CustomerImages>>();
            List<CustomerImages> images = _customerReportRepository.GetAllImages(storeId);
            if (images.Count > 0)
            {
                result.Data = images;
            }
            else
            {
                result.AddError($"Download Template is not found");
            }
            return result;
        }

        public ResultObject<Guid> Upload(Guid wellId, JobRequest request)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            string type = request.Value;
            byte[] file = request.Files.FirstOrDefault().Value;
            string fileName = request.Files.FirstOrDefault().Key;
            if (file != null)
            {
                switch (type)
                {
                    case MxSTemplateConstant.ContentTypeTemplate:
                    case MxSTemplateConstant.ContentTypeMasterTemplate:
                    case MxSTemplateConstant.ContentTypeSubReportTemplate:
                        {
                            var uploadedResponse = UploadTemplate(new CustomerReportTemplateData() { Data = file });
                            result.Data = uploadedResponse.Data;
                            break;
                        }
                    case MxSTemplateConstant.ContentTypeImageTemplate:
                        {
                            var fileToUpload = new CustomerImages() { Data = file, WellId = wellId, FileName = System.IO.Path.GetFileNameWithoutExtension(fileName), ContentType = Path.GetExtension(fileName) };
                            var uploadedResponse = UploadCustomerImages(fileToUpload);
                            result.Data = uploadedResponse.Data;
                            break;
                        }
                }
            }
            else
            {
                result.AddMessage("No file to upload");
            }
            return result;
        }

        public ResultObject<bool> SaveCustomerReportData(CustomerReportData customerReportData)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            if(customerReportData != null) 
            {
               result.Success = _customerReportRepository.SaveCustomerReportData(customerReportData);
            } 
            return result;
        }

        public ResultObject<bool> SaveCustomerReport(CustomerReport customerReport)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            if( customerReport != null )
            {
                result.Success = _customerReportRepository.SaveCustomerReport(customerReport);
            }
            return result;
        }
    }
}
