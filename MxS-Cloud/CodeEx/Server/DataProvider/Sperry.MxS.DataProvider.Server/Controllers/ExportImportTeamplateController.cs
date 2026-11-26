using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Server.Controllers
{
   // [Authorize]
    [Route(DataProviderRouteConstants.BaseUrl)]
    public class ExportImportTeamplateController : Controller
    {
        private readonly ILogger _logger;
        private readonly IMxSExportImportTemplateService _exportImportTemplateService;

        public ExportImportTeamplateController(ILoggerFactory loggerFactory, IMxSExportImportTemplateService exportImportTemplateService)
        {
            _logger = loggerFactory.CreateLogger<ExportImportTeamplateController>();
            _exportImportTemplateService = exportImportTemplateService;
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveExportImportTemplateFromJson)]
        public IActionResult SaveExportImportTemplateFromJson([FromBody] ExportImportTemplateInformation templateConfiguration, [FromQuery] string networkId)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _exportImportTemplateService.SaveExportImportTemplateFromJson(templateConfiguration, networkId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"Error on adding a ExportImportTemplate {templateConfiguration.TemplateName}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveExportImportTemplate)]
        public IActionResult SaveExportImportTemplate([FromBody] ExportImportTemplateInformation templateConfiguration, [FromQuery] string networkId)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _exportImportTemplateService.SaveExportImportTemplate(templateConfiguration, networkId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"Error on adding a ExportImportTemplate {templateConfiguration.TemplateName}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetExportImportTemplateDisplayInformation)]
        public IActionResult GetExportImportTemplateDisplayInformation([FromBody] MxSTemplateType templateType)
        {
            ResultObject<List<TemplateDisplayInformation>> result = new ResultObject<List<TemplateDisplayInformation>>();
            try
            {
                result = _exportImportTemplateService.GetExportImportTemplateDisplayInformation(templateType);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<TemplateDisplayInformation>>();
                var errorMsg = $"Error on GetExportImportTemplateDisplayInformation";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.DeleteExportImportTemplate)]
        public IActionResult DeleteExportImportTemplate([FromBody] Guid id, [FromQuery] string networkId)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _exportImportTemplateService.DeleteExportImportTemplate(id, networkId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"Error on deleting an ExportImportTemplate";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetExportImportTemplate)]
        public IActionResult GetExportImportTemplate([FromBody] Guid id)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _exportImportTemplateService.GetExportImportTemplate(id);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"Error on GetExportImportTemplateDisplayInformation";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetTemplateWellInformation)]
        public IActionResult GetTemplateWellInformation([FromBody]MxSTemplateType templateType)
        {
            ResultObject<List<TemplateWellInformation>> result = new ResultObject<List<TemplateWellInformation>>();
            try
            {
                result = _exportImportTemplateService.GetTemplateWellInformation(templateType);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<TemplateWellInformation>>();
                string errorMsg = $"Error on GetExportImportTemplateDisplayInformation";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.SaveExportImportTemplateFromUI)]
        public IActionResult SaveExportImportTemplateFromUI([FromBody] ExportImportTemplateInformation templateConfiguration, [FromQuery] string networkId)
        {
            ResultObject result = new ResultObject();
            try
            {
                result = _exportImportTemplateService.SaveExportImportTemplateFormUI(templateConfiguration, networkId);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                var errorMsg = $"Error on adding a ExportImportTemplate {templateConfiguration.TemplateName}";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(DataProviderRouteConstants.GetExportImportTemplateFromUI)]
        public IActionResult GetExportImportTemplateFromUI([FromBody] Guid id)
        {
            ResultObject<ExportImportTemplateInformationReponse> result = new ResultObject<ExportImportTemplateInformationReponse>();
            try
            {
                result = _exportImportTemplateService.GetExportImportTemplateFromUI(id);
                if (result != null)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<ExportImportTemplateInformationReponse>();
                var errorMsg = $"Error on GetExportImportTemplateDisplayInformation";
                result.AddMessageWithException(errorMsg, ex);
                _logger.LogCritical(0, ex, errorMsg);
            }
            return BadRequest(result);
        }
    }
}
