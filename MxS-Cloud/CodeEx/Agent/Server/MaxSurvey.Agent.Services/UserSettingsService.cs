using MaxSurvey.Agent.Common.Constants;
using MaxSurvey.Agent.Common.Enums;
using MaxSurvey.Agent.Common.Interfaces;
using MaxSurvey.Agent.Infrastructure.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Services
{
    public class UserSettingsService : IUserSettings
    {
        private string _audioFilePath = "";
        public string AudioFilePath
        {
            get
            {
                return _audioFilePath;
            }
            set
            {
                _audioFilePath = value;
            }
        }

        private bool _enableAudio = false;
        public bool EnableAudio
        {
            get
            {
                return _enableAudio;
            }
            set
            {
                _enableAudio = value;
            }
        }

        private bool _enableSend = false;
        public bool EnableSend
        {
            get
            {
                return _enableSend;
            }
            set
            {
                _enableSend = value;
            }
        }

        private bool _enableReceive = false;
        public bool EnableReceive
        {
            get
            {
                return _enableReceive;
            }
            set
            {
                _enableReceive = value;
            }
        }

        private bool _enableIfs = false;
        public bool EnableIfs
        {
            get
            {
                return _enableIfs;
            }
            set
            {
                _enableIfs = value;
            }
        }

        private string _ifsRecordName = "";
        public string IfsRecordName
        {
            get { return _ifsRecordName; }
            set { _ifsRecordName = value ?? ""; }
        }

        private string _ifsDescription = "";
        public string IfsDescription
        {
            get { return _ifsDescription; }
            set { _ifsDescription = value ?? ""; }
        }

        private string _ifsDepthVariable = "";
        public string IfsDepthVariable
        {
            get { return _ifsDepthVariable; }
            set { _ifsDepthVariable = value ?? ""; }
        }

        private string _ifsInclinationVariable = "";
        public string IfsInclinationVariable
        {
            get { return _ifsInclinationVariable; }
            set { _ifsInclinationVariable = value ?? ""; }
        }

        private string _ifsAzimuthVariable = "";
        public string IfsAzimuthVariable
        {
            get { return _ifsAzimuthVariable; }
            set { _ifsAzimuthVariable = value ?? ""; }
        }

        private bool _enableSagMonitoring = false;
        public bool EnableSagMonitoring
        {
            get { return _enableSagMonitoring; }
            set { _enableSagMonitoring = value; }
        }

        private string _sagDescription = "";
        public string SagDescription
        {
            get { return _sagDescription; }
            set { _sagDescription = value ?? ""; }
        }

        private NotificationOption _notifyOption = NotificationOption.ShowAll;
        public NotificationOption NotifyOption
        {
            get
            {
                return _notifyOption;
            }
            set
            {
                _notifyOption = value;
            }
        }

        public UserSettingsService()
        {
            //AudioFilePath = RegistryHelper.GetInsitePath() + MxSConstants.AudioFilePath + MxSConstants.DefaultAudioFileName;
            AudioFilePath = "F:\\AgentRefactor\\Sperry.MxS.Agent.Server\\MaxSurvey.Agent.Common\\OtherFilesToInstall\\AudioFiles\\NotifyAgentUser.wav";
        }
    }
}
