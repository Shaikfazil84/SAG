using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sperry.MxS.Core.Common.Constants.Routes;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.Core.Common.Models.Template;
using Sperry.MxS.WebApp.Common.Helpers;
using Sperry.MxS.WebApp.Common.Interfaces;

namespace Sperry.MxS.WebApp.Server.Controllers
{
    [Authorize]
    [Route(ExportImportTeamplateRouteConstants.BaseRoute)]
    public class ExportImportTeamplateController : ControllerBase
    {
        private readonly ILogger _logger;
        private readonly IMxSExportImportTemplateService _exportImportService;
        public ExportImportTeamplateController(ILoggerFactory loggerFactory, IMxSExportImportTemplateService exportImportService)
        {
            _logger = loggerFactory.CreateLogger<ExportImportTeamplateController>();
            _exportImportService = exportImportService;
        }

        [HttpPost]
        [Route(ExportImportTeamplateRouteConstants.SaveExportImportTemplateFromJson)]
        public IActionResult SaveExportImportTemplateFromJson([FromBody] ExportImportTemplateInformation templateConfiguration)
        {
            ResultObject result;
            try
            {
                result = _exportImportService.SaveExportImportTemplateFromJson(GetAccessToken(Request), templateConfiguration);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on SaveExportImportTemplate");
            }
            return BadRequest(result);
        }

        [HttpPost]
        [Route(ExportImportTeamplateRouteConstants.SaveExportImportTemplate)]
        public IActionResult SaveExportImportTemplate([FromBody] ExportImportTemplateInformation templateConfiguration)
        {
            ResultObject result;
            try
            {
                result = _exportImportService.SaveExportImportTemplate(GetAccessToken(Request),templateConfiguration);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on SaveExportImportTemplate");
            }
            return BadRequest(result);
        }


        [HttpPost]
        [Route(ExportImportTeamplateRouteConstants.SaveExportImportTemplateFromUI)]
        public IActionResult SaveExportImportTemplateFromUI([FromBody] ExportImportTemplateInformation templateConfiguration)
        {
            ResultObject result;
            try
            {
                result = _exportImportService.SaveExportImportTemplate(GetAccessToken(Request), templateConfiguration);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on SaveExportImportTemplate");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ExportImportTeamplateRouteConstants.GetExportImportTemplateDisplayInformation)]
        public IActionResult GetExportImportTemplateDisplayInformation(MxSTemplateType templateType)
        {
            ResultObject<List<TemplateDisplayInformation>> result;
            try
            {
                result = _exportImportService.GetExportImportTemplateDisplayInformation(GetAccessToken(Request), templateType);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<TemplateDisplayInformation>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetExportImportTemplateDisplayInformation");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ExportImportTeamplateRouteConstants.DeleteExportImportTemplate)]
        public IActionResult DeleteExportImportTemplate(Guid id)
        {
            ResultObject result;
            try
            {
                result = _exportImportService.DeleteExportImportTemplate(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on DeleteExportImportTemplate");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ExportImportTeamplateRouteConstants.GetExportImportTemplate)]
        public IActionResult GetExportImportTemplate(Guid id)
        {
            ResultObject<ExportImportTemplateInformation> result;
            try
            {
                result = _exportImportService.GetExportImportTemplate(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<ExportImportTemplateInformation>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetExportImportTemplate");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ExportImportTeamplateRouteConstants.GetExportImportTemplateFromUI)]
        public IActionResult GetExportImportTemplateFromUI(Guid id)
        {
            ResultObject<ExportImportTemplateInformationReponse> result;
            try
            {
                result = _exportImportService.GetExportImportTemplateFromUI(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<ExportImportTemplateInformationReponse>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetExportImportTemplate");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ExportImportTeamplateRouteConstants.GetTemplateWellInformation)]
        public IActionResult GetTemplateWellInformation(MxSTemplateType templateType)
        {
            ResultObject<List<TemplateWellInformation>> result;
            try
            {
                result = _exportImportService.GetTemplateWellInformation(GetAccessToken(Request), templateType);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<List<TemplateWellInformation>>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetTemplateWellInformation");
            }
            return BadRequest(result);
        }

        [HttpGet]
        [Route(ExportImportTeamplateRouteConstants.GetExportImportTemplateInfo)]
        public IActionResult GetExportImportTemplateInfo(Guid id)
        {
            ResultObject<MaxSurvey.Core.Infrastructure.Models.Template.TemplateConfigurationBase> result;
            try
            {
                result = _exportImportService.GetExportImportTemplateInfo(GetAccessToken(Request), id);
                if (result.Success)
                {
                    return Ok(result);
                }
            }
            catch (Exception ex)
            {
                result = new ResultObject<MaxSurvey.Core.Infrastructure.Models.Template.TemplateConfigurationBase>();
                result.AddException(ex);
                _logger.LogCritical(0, ex, "Error on GetExportImportTemplate");
            }
            return BadRequest(result);
        }
    }
}
