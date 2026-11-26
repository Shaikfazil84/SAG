using Microsoft.Extensions.Logging;
using Sperry.MxS.Core.Common.Enums;
using Sperry.MxS.Core.Common.Helpers;
using Sperry.MxS.Core.Common.Interfaces;
using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSOdisseusToolCodeService : IMxSOdisseusToolCodeService
    {
        private readonly ILogger<MxSOdisseusToolCodeService> _log;
        private readonly IMxSOdisseusRepository _odisseusRepository;
        private readonly IMxSClientRealtimeservice _clientRealtimeservice;
        string _toolCodeFile = string.Empty;
        public MxSOdisseusToolCodeService(ILogger<MxSOdisseusToolCodeService> log, IMxSClientRealtimeservice clientRealtimeservice, IMxSOdisseusRepository odisseusRepository)
        {
            _log = log;
            _odisseusRepository = odisseusRepository;
            _clientRealtimeservice = clientRealtimeservice;
        }

        public ResultObject<OdisseusToolCodeData> DownloadToolCode(Guid fileId)
        {
            ResultObject<OdisseusToolCodeData> result = new ResultObject<OdisseusToolCodeData>();
            OdisseusToolCodeData fileData = _odisseusRepository.DownloadToolCode(fileId);

            if (fileData != null)
            {
                result.Data = fileData;
            }
            else
            {
                string message = "Id does Not Exist";
                result.AddMessage(message);
            }
            return result;
        }

        public ResultObject<OdisseusToolCode> GetToolCodeMetaData(Guid fileId)
        {
            ResultObject<OdisseusToolCode> result = new ResultObject<OdisseusToolCode>();
            OdisseusToolCode fileData = _odisseusRepository.GetToolCodeMetaData(fileId);
            if (fileData != null)
            {
                result.Data = fileData;
            }
            else
            {
                string message = "ToolCodeMetaData does Not Found";
                result.AddMessage(message);
            }
            return result;
        }

        public ResultObject<List<OdisseusToolCode>> GetAllToolCodeFiles()
        {
            ResultObject<List<OdisseusToolCode>> result = new ResultObject<List<OdisseusToolCode>>();
            List<OdisseusToolCode> toolCodes = _odisseusRepository.GetAllToolCodeFiles().ToList();
            if (toolCodes.Any())
            {
                result.Data = toolCodes;
            }
            else
            {
                string message = "ToolCode files are not found";
                result.AddError(message);
            }

            return result;
        }

        public ResultObject<List<OdisseusToolCodeParams>> GetAllToolCodeParamsById(Guid toolCodeId)
        {
            ResultObject<List<OdisseusToolCodeParams>> result = new ResultObject<List<OdisseusToolCodeParams>>();
            List<OdisseusToolCodeParams> toolCodeParams = _odisseusRepository.GetAllToolCodeParamsById(toolCodeId);
            if (toolCodeParams.Any())
            {
                result.Data = toolCodeParams.OrderBy(x => x.ToolCodeName).ToList();
            }
            else
            {
                string message = "ToolCodeParams does Not Found";
                result.AddMessage(message);
            }
            return result;
        }

        public ResultObject<List<OdisseusToolCodeParams>> GetToolCodeParams(List<Guid> toolCodeIds)
        {
            ResultObject<List<OdisseusToolCodeParams>> result = new ResultObject<List<OdisseusToolCodeParams>>();
            List<OdisseusToolCodeParams> toolCodeParams = _odisseusRepository.GetToolCodeParams(toolCodeIds);
            if (toolCodeParams.Any())
            {
                result.Data = toolCodeParams;
            }
            else
            {
                string message = "ToolCodeParams does Not Found";
                result.AddMessage(message);
            }
            return result;
        }

        public ResultObject<List<Guid>> GetMissingToolCodeParamsIds(List<Guid> toolCodeIds)
        {
            ResultObject<List<Guid>> result = new ResultObject<List<Guid>>();
            List<Guid> toolCodeParams = _odisseusRepository.GetMissingToolCodeParamsIds(toolCodeIds);
            if (toolCodeParams.Any())
            {
                result.Data = toolCodeParams;
            }
            else
            {
                string message = "No Missing Id's Found";
                result.AddMessage(message);
            }
            return result;
        }

        public ResultObject DeleteToolCode(Guid fileId)
        {
            //ResultObject<OdisseusToolCode> result = new ResultObject<OdisseusToolCode>();
            //Modified
            ResultObject result = new ResultObject();
            OdisseusToolCode toolCodeFile = _odisseusRepository.GetOdisseusToolCode(fileId);
            if (toolCodeFile != null)
            {
                OdisseusToolCodeData toolCodeFileData = _odisseusRepository.GetOdisseusToolCodeData(fileId);
                List<OdisseusToolCodeParams> toolCodeFileDataParams = _odisseusRepository.GetAllOdisseusToolCodeParams(fileId);

                if (toolCodeFileData != null && toolCodeFileDataParams != null)
                {
                    bool isExistsAny = _odisseusRepository.GetAllOdisseusToolCodeSection()
                                                   .Any(odsTsec => toolCodeFileDataParams
                                                   .Any(toolCodeFdParams => toolCodeFdParams.Id == odsTsec.OdisseusToolCodeParamsId));
                    if (isExistsAny)
                    {
                        string message = "Unable to delete since there are well(s) assosciated with this ToolCode.";
                        result.AddError(message);
                    }
                    else
                    {
                        _odisseusRepository.DeletetoolCodeFile(toolCodeFile);
                        _odisseusRepository.DeletetoolCodeFileData(toolCodeFileData);
                        _clientRealtimeservice.BroadcastAdminUpdate(fileId, MxSUpdateType.OdisseusToolCode, MxSUpdateActionType.Delete);
                    }
                }
            }
            else
            {
                string message = $"ToolCode File not found {fileId}";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<Guid> AddToolCode(OdisseusToolCode odisseusToolCode)
        {
            string message = string.Empty;
            ResultObject<Guid> result = new ResultObject<Guid>();
            bool flag = _odisseusRepository.AddOdisseusToolCode(odisseusToolCode, ref message);
            if (flag)
            {
                result.Data = odisseusToolCode.Id;
                result.Success = true;
            }
            else
            {
                string errorMessage = "Error on Adding OdisseusToolCode";
                result.AddError(errorMessage + Environment.NewLine + message);
            }
            return result;
        }

        public ResultObject<Guid> UploadToolCode(OdisseusToolCodeData odisseusToolCodeData)
        {
            var result = new ResultObject<Guid>();
            try
            {
                _toolCodeFile = Path.GetTempFileName();
                File.WriteAllBytes(_toolCodeFile, odisseusToolCodeData.Data);
                List<OdisseusToolCodeParams> odisseusToolCodesList = ToolCodeFileParser.Parse(_toolCodeFile);

                _odisseusRepository.SaveOdisseus(odisseusToolCodeData);
                result.Data = odisseusToolCodeData.Id;

                #region Add ToolCode Params
                foreach (OdisseusToolCodeParams item in odisseusToolCodesList)
                {
                    item.FileId = odisseusToolCodeData.Id;
                    AddToolCodeParams(item);
                }
                if (odisseusToolCodesList.Any())
                {
                    result.AddMessage($"{odisseusToolCodesList.Count} Tool Codes.");
                }
                #endregion

                _clientRealtimeservice.BroadcastAdminUpdate(odisseusToolCodeData.Id, MxSUpdateType.OdisseusToolCode, MxSUpdateActionType.Save);
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error in uploading toolCode file";
                result.AddMessageWithException(errorMsg, ex);
                _log.LogCritical(0, ex, errorMsg);
            }
            finally
            {
                try
                {
                    if (File.Exists(_toolCodeFile))
                        File.Delete(_toolCodeFile);
                }
                catch { }
            }
            return result;
        }

        public ResultObject<Guid> AddToolCodeParams(OdisseusToolCodeParams odisseusToolCodeParams)
        {
            var result = new ResultObject<Guid>();
            _odisseusRepository.SaveOdisseusToolCodeParams(odisseusToolCodeParams);
            if (odisseusToolCodeParams != null)
            {
                result.Data = odisseusToolCodeParams.Id;
                result.Success = true;

            }
            else
            {
                string message = "OdisseusToolCodeParams are not found";
                result.AddMessage(message);
            }
            return result;
        }
    }
}
