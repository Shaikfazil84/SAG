using Sperry.MxS.Core.Common.Models.Odisseus;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.Core.Common.Interfaces.Repositories
{
    public interface IMxSOdisseusRepository
    {
        public OdisseusToolCodeData DownloadToolCode(Guid fileId);
        
        public OdisseusToolCode GetToolCodeMetaData(Guid fileId);
        
        public List<OdisseusToolCode> GetAllToolCodeFiles();
        
        public List<OdisseusToolCodeParams> GetAllToolCodeParamsById(Guid toolCodeId);
        
        public List<OdisseusToolCodeParams> GetToolCodeParams(List<Guid> toolCodeId);

        public List<Guid> GetMissingToolCodeParamsIds(List<Guid> toolCodeId);
        
        public OdisseusToolCode GetOdisseusToolCode(Guid fileId);
        
        public List<OdisseusToolCodeParams> GetAllOdisseusToolCodeParams(Guid fileId);
        
        public OdisseusToolCodeData GetOdisseusToolCodeData(Guid fileId);
        
        public List<OdisseusToolCodeSection> GetAllOdisseusToolCodeSection();
        
        public bool DeletetoolCodeFile(OdisseusToolCode toolCodeFile);
        
        public bool DeletetoolCodeFileData(OdisseusToolCodeData toolCodeFileData);
        
        public bool AddOdisseusToolCode(OdisseusToolCode OdisseusToolCode,ref string message);
        
        bool SaveOdisseus(OdisseusToolCodeData odisseusToolCodeData);
        
        bool SaveOdisseusToolCodeParams(OdisseusToolCodeParams odisseusToolCodeParams);
    }
}
