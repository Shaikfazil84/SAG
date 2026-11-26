using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Sperry.MxS.Core.Common.Constants;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.CustomerReport;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Requests;
using Sperry.MxS.DataProvider.Common.Interfaces;
using System.Collections.Generic;
using System.Data;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
    //[Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class AdminController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSAdminUserRepository _adminUserRepository;
        private readonly IMxSObservatoryService _observatoryService;
        private readonly IMxSWellService _wellService;
        private readonly IMxSCustomerReportService _customerReportService;
        private readonly ILogger _logCustReport;

        public AdminController(ILoggerFactory loggerFactory, IMxSAdminUserRepository adminUserRepository, IMxSWellService wellService, IMxSObservatoryService observatoryService, IMxSCustomerReportService customerReportService, ILoggerFactory logCustReport)
        {
            _logger = loggerFactory.CreateLogger<AdminController>();
            _adminUserRepository = adminUserRepository;
            _observatoryService = observatoryService;
            _wellService = wellService;
            _customerReportService = customerReportService;
            _logCustReport = logCustReport.CreateLogger<CustomerReportController>();
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.ExecuteSQLQuery)]
        public IActionResult ExecuteQuery([FromBody] QueryExecutionRequest request)
        {
            ResultObject<DataTable> result = new ResultObject<DataTable>();
            try
            {
                result.Data = _adminUserRepository.ExecuteSQLQuery(request.SqlQuery, request.DatabaseSource, ref result);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<DataTable>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on getting ExecuteQuery");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveWellInfo)]
        public IActionResult SaveWellInfo([FromBody] Well wellToSave)
        {
            var result = _wellService.SaveWell(wellToSave, isOnlyWellUpdate: true, isBroadcast: true);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest();
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.UpdateObservatoryGap)]
        public IActionResult UpdateObservatoryGap([FromBody] ObservatoryUpdateInformation updateInformation)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _observatoryService.UpdateObservatoryGap(updateInformation);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                string errorMsg = $"exception updating gap" + ex.ToString();
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, "Error on getting UpdateObservatoryGap");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.AddTemplate)]
        public IActionResult AddTemplate([FromBody] CustomerReportTemplate customerReportTemplate)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            try
            {
                result = _customerReportService.AddTemplate(customerReportTemplate, User.Identity.Name);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                string errorMsg = $"Error on adding a report template {customerReportTemplate.TemplateName}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.UploadData)]
        public IActionResult Upload(Guid wellId)
        {
            ResultObject<Guid> result = new ResultObject<Guid>();
            try
            {
                string requestBody = new StreamReader(Request.Body).ReadToEndAsync().Result;
                JobRequest request = JsonConvert.DeserializeObject<JobRequest>(requestBody);
                result = _customerReportService.Upload(wellId, request);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<Guid>();
                result.AddException(ex);
                _logCustReport.LogCritical(0, ex, "Error on uploading template");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetMasterTemplates)]
        public IActionResult GetMasterTemplates()
        {
            ResultObject<List<CustomerReportTemplate>> result = new ResultObject<List<CustomerReportTemplate>>();
            try
            {
                result = _customerReportService.GetMasterTemplates();
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<CustomerReportTemplate>>();
                string errorMsg = "Error on getting template";
                result.AddMessageWithException(errorMsg, ex);
                _logCustReport.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.GetSubReportTemplates)]
        public IActionResult GetSubReportTemplates()
        {
            ResultObject<List<CustomerReportTemplate>> result = new ResultObject<List<CustomerReportTemplate>>();
            try
            {
                result = _customerReportService.GetSubReportTemplates();
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<CustomerReportTemplate>>();
                var errorMsg = "Error on getting template";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(DataProviderRouteConstants.DeleteTemplate)]
        public IActionResult DeleteTemplate(Guid id)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            try
            {
                result = _customerReportService.DeleteTemplate(id);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result.AddException(ex);
                _logCustReport.LogCritical(0, ex, "Error on deleting template");
            }
            return BadRequest(result);
        }

        private Tuple<IFormFile, byte[]> GetFilefromRequest(HttpRequest request)
        {
            if (request != null && request.Form != null && request.Form.Files != null)
            {
                var file = request.Form.Files.FirstOrDefault();
                if (file != null && file.Length > 0)
                {
                    using (var stream = file.OpenReadStream())
                    {
                        using (var reader = new BinaryReader(stream))
                        {
                            return Tuple.Create(file, reader.ReadBytes((int)file.Length));
                        }
                    }
                }
            }
            return null;
        }
    }
}
