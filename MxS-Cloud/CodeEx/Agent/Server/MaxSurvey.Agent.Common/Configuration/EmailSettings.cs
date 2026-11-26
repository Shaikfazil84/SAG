using MaxSurvey.Agent.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxSurvey.Agent.Common.Configuration
{
    [Serializable]
    public class EmailSettings
    {
        public EmailSettings(Lazy<IApiSettingsService> apiSettings)
        {
            if (apiSettings != null)
            {
                GetMailSettings(apiSettings.Value.EmailSettings);
            }
        }
        public string Smtp { get; set; }
        public string Sender { get; set; }
        public List<string> Receivers { get; set; }

        private void GetMailSettings(EmailSettings valueEmailSetting)
        {
            Smtp = valueEmailSetting.Smtp;
            Sender = valueEmailSetting.Sender;
            Receivers = valueEmailSetting.Receivers;
        }

    }
}
