using Sperry.MxS.Core.Common.Models.Odisseus;
using Sperry.MxS.Core.Common.Models.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Common.Interfaces
{
    public interface IMxSOdisseusToolCodeService
    {
        ResultObject<OdisseusToolCodeData> DownloadToolCode(Guid fileId);
        
        ResultObject<OdisseusToolCode> GetToolCodeMetaData(Guid fileId);
        
        ResultObject<List<OdisseusToolCode>> GetAllToolCodeFiles();
        
        ResultObject<List<OdisseusToolCodeParams>> GetAllToolCodeParamsById(Guid toolCodeId);

        ResultObject<List<OdisseusToolCodeParams>> GetToolCodeParams(List<Guid> toolCodeIds);

        ResultObject<List<Guid>> GetMissingToolCodeParamsIds(List<Guid> toolCodeIds);
        
        ResultObject DeleteToolCode(Guid fileId);
        
        ResultObject<Guid> AddToolCode(OdisseusToolCode toolCodeFile);
        
        ResultObject<Guid> UploadToolCode(OdisseusToolCodeData fileData);
    }
}
