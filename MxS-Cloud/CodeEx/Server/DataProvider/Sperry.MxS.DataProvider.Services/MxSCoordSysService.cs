using Sperry.MxS.Core.Common.Interfaces.Repositories;
using Sperry.MxS.Core.Common.Models.CoordSys;
using Sperry.MxS.Core.Common.Models.Results;
using Sperry.MxS.DataProvider.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.MxS.DataProvider.Services
{
    public class MxSCoordSysService : IMxSCoordSysService
    {
        private readonly IMxSCoordSysRepository _magneticModelRepository;

        public MxSCoordSysService(IMxSCoordSysRepository magneticModelRepository)
        {
            _magneticModelRepository = magneticModelRepository;
        }

        public ResultObject<bool> AddMagneticModel(MagneticModel magneticModel)
        {
            ResultObject<bool> result = new ResultObject<bool>();
            string message = "";
            result.Data = _magneticModelRepository.AddMagneticModel(magneticModel, ref message);
            if (!result.Data)
            {
                result.AddError(message);
                return result;
            }
            return result;
        }

        public ResultObject<List<MagneticModel>> GetMagneticModels()
        {
            ResultObject<List<MagneticModel>> result = new ResultObject<List<MagneticModel>>();
            result.Data = _magneticModelRepository.GetMagneticModels();
            if (!result.Data.Any())
            {
                string message = "No magnetic models were found";
                result.AddError(message);
            }
            return result;
        }

        public ResultObject<Dictionary<string, string>> GetMagneticModelsInfo()
        {
            ResultObject<Dictionary<string, string>> result = new ResultObject<Dictionary<string, string>>();
            List<MagneticModel> models = GetMagneticModels().Data;
            if(models.Count > 0)
            {
                Dictionary<string, string> magneticModelsInfo = new Dictionary<string, string>();
                foreach(MagneticModel model in models)
                {
                    magneticModelsInfo.Add(model.Name, model.Description);
                }
                result.Data = magneticModelsInfo;
            }
            return result;
        }
    }
}
