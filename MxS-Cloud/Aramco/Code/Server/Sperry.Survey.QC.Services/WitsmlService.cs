using Serilog;
using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models.Witsml;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Services
{
    public class WitsmlService : IWitsmlService
    {
        private readonly IWitsmlRepository _repository;
        public WitsmlService(IWitsmlRepository witsmlRepository)
        {
            _repository = witsmlRepository;
        }

        public WitsmlConnectionInfo GetWitsmlConfiguration()
        {
            return _repository.GetWitsmlConfiguration();
        }

        public bool UpdateWitsmlConfiguration(WitsmlConnectionInfo witsmlConnectionInfo)
        {
            return _repository.UpdateWitsmlConfiguration(witsmlConnectionInfo);
        }
    }
}
