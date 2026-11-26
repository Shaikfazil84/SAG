using Microsoft.AspNetCore.Http;
using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.WebApp.Common.Interfaces
{
    public interface IMxSOdisseusToolCodeService
    {
        ResultObject<Guid> AddToolCode(string accessToken,OdisseusToolCode toolCodeFile);

        ResultObject DeleteToolCode(string accessToken,Guid fileId);

        ResultObject<OdisseusToolCodeData> DownloadToolCode(string accessToken, Guid fileId);

        ResultObject<List<OdisseusToolCode>> GetAllToolCodeFiles(string accessToken);

        ResultObject<List<OdisseusToolCodeParams>> GetAllToolCodeParamsById(string accessToken, Guid toolCodeId);

        ResultObject<OdisseusToolCode> GetToolCodeMetaData(string accessToken, Guid fileId);

        ResultObject<Guid> UploadToolCode(string accessToken, OdisseusToolCodeData fileData);

        Tuple<IFormFile, byte[]> GetFilefromRequest(HttpRequest request);
    }
}
