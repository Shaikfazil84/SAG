using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Constants.Routes.DataProvider;
using Sperry.MxS.Core.Common.Interfaces.IServiceManager;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.WebApp.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Services
{
    public class MxSOdisseusToolCodeService : IMxSOdisseusToolCodeService
    {
        private readonly IMxSDataProviderCommunicator _dataProviderCommunicator;
       
        public MxSOdisseusToolCodeService(IMxSDataProviderCommunicator mxSDataProviderServiceBase)
        {
            _dataProviderCommunicator = mxSDataProviderServiceBase;
        }
        
        public ResultObject<Guid> AddToolCode(string accessToken, OdisseusToolCode toolCodeFile)
        {
            return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.AddToolCode}", toolCodeFile, accessToken);
        }
        
        public ResultObject DeleteToolCode(string accessToken, Guid fileId)
        {
            return _dataProviderCommunicator.PostToServer<bool>($"{DataProviderRouteConstants.DeleteToolCode}", fileId, accessToken);
        }
        
        public ResultObject<OdisseusToolCodeData> DownloadToolCode(string accessToken, Guid fileId)
        {
            return _dataProviderCommunicator.PostToServer<OdisseusToolCodeData>($"{DataProviderRouteConstants.DownloadToolCode}", fileId, accessToken);
        }
        
        public ResultObject<List<OdisseusToolCode>> GetAllToolCodeFiles(string accessToken)
        {
            return _dataProviderCommunicator.GetServerResponse<List<OdisseusToolCode>>($"{DataProviderRouteConstants.GetAllToolCodeFiles}", accessToken);
        }
        
        public ResultObject<List<OdisseusToolCodeParams>> GetAllToolCodeParamsById(string accessToken,Guid toolCodeId)
        {
            return _dataProviderCommunicator.PostToServer<List<OdisseusToolCodeParams>>($"{DataProviderRouteConstants.GetAllToolCodeParamsById}", toolCodeId, accessToken);
        }
        
        public ResultObject<OdisseusToolCode> GetToolCodeMetaData(string accessToken,Guid fileId)
        {
            return _dataProviderCommunicator.PostToServer<OdisseusToolCode>($"{DataProviderRouteConstants.GetToolCodeMetaData}", fileId, accessToken);
        }
        
        public ResultObject<Guid> UploadToolCode(string accessToken,OdisseusToolCodeData fileData)
        {
            return _dataProviderCommunicator.PostToServer<Guid>($"{DataProviderRouteConstants.UploadToolCode}", fileData, accessToken);
        }
        
        public Tuple<IFormFile, byte[]> GetFilefromRequest(HttpRequest request)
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
