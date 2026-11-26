using Sperry.Survey.QC.Common.Constants;
using Sperry.Survey.QC.Common.Enums;
using Sperry.Survey.QC.Common.Interfaces;
using Sperry.Survey.QC.Common.Models;
using Sperry.Survey.QC.Witsml.DataProvider.Interfaces;
using Sperry.Witsml.Service;
using Sperry.Witsml.Service.Enums;
using Sperry.Witsml.Service.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sperry.Survey.QC.Witsml.Services
{
    public class WitsmlConnectionInfoManager : IWitsmlConnectionInfoManager
    {
        bool _isSimulation = false;
        private IServerCommunicator _serverCommunicator;

        public WitsmlConnectionInfoManager(ApplicationConfiguration applicationConfiguration, IServerCommunicator serverCommunicator)
        {
            _isSimulation = applicationConfiguration.IsSimulation;
            _serverCommunicator = serverCommunicator;
        }

        private WitsmlConnectionInfo _witsmlConnectionInfo = new WitsmlConnectionInfo()
        {
            URL = string.Empty,
            Username = string.Empty,
            Password = string.Empty,
            Version = WMLSVersionEnum.WITSML141
        };

        public WitsmlConnectionInfo GetWitsmlConnectionInfo()
        {
            WitsmlConnectionInfo result = _serverCommunicator.GetAsync<WitsmlConnectionInfo>(ServerEnum.Server, $"{SurveyQCConstants.WitsmlControllerRoute}/{SurveyQCConstants.GetWitsmlConfiguration}").Result;
            if (result != null)
            {
                _witsmlConnectionInfo = result;
            }
            return _witsmlConnectionInfo;
        }

        public bool UpdateWitsmlConnectionInfo(WitsmlConnectionInfo witsmlConnectionInfo)
        {
            if (TestWitsmlConnectionInfo(witsmlConnectionInfo))
            {
                bool result = _serverCommunicator.PostAsync<bool>(
                         ServerEnum.Server,
                         $"{SurveyQCConstants.WitsmlControllerRoute}/{SurveyQCConstants.UpdateWitsmlConfiguration}",
                         witsmlConnectionInfo).Result;
                _witsmlConnectionInfo = witsmlConnectionInfo;
                return true;
            }
            return false;
        }

        public bool TestWitsmlConnectionInfo(WitsmlConnectionInfo witsmlConnectionInfo)
        {
            if (_isSimulation)
            {
                return true;
            }
            else
            {
                if (witsmlConnectionInfo.Version == WMLSVersionEnum.WITSML131 ||
                    witsmlConnectionInfo.Version == WMLSVersionEnum.WITSML141)
                {
                    SoapConnectionService soapConnectionService = new SoapConnectionService();
                    soapConnectionService.CreateWITSMLConnection(WMLSVersionEnum.WITSML141, witsmlConnectionInfo);
                    var versions = soapConnectionService.GetVersion();
                    if (!string.IsNullOrEmpty(versions))
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        public bool IsActiveWitsmlConnectionValid()
        {
            return TestWitsmlConnectionInfo(_witsmlConnectionInfo);
        }
    }
}
